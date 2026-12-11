using System.Net;
using System.Threading.Channels;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RapidWiki.Application.Interfaces;
using RapidWiki.Application.PasswordRecovery;

namespace RapidWiki.Infrastructure.Services.PasswordRecovery;

internal sealed record RecoveryWork(string Email, PasswordRecoveryContact? ChangedAccount, DateTimeOffset QueuedAt);

internal sealed class PasswordRecoveryQueue(IOptions<PasswordRecoveryOptions> options) : IPasswordRecoveryQueue, IDisposable
{
    private readonly Channel<RecoveryWork> _pending = Channel.CreateBounded<RecoveryWork>(new BoundedChannelOptions(128)
    {
        SingleReader = true,
        FullMode = BoundedChannelFullMode.Wait
    });
    private readonly PartitionedRateLimiter<string> _accounts = PartitionedRateLimiter.CreateChained(
        Accounts(TimeSpan.FromMinutes(1), options.Value.RequestsPerAccountPerMinute),
        Accounts(TimeSpan.FromHours(1), options.Value.RequestsPerAccountPerHour));

    public ChannelReader<RecoveryWork> Pending => _pending.Reader;

    public void RequestLink(string normalizedEmail)
    {
        using var permit = _accounts.AttemptAcquire(normalizedEmail);
        if (permit.IsAcquired) _pending.Writer.TryWrite(new(normalizedEmail, null, DateTimeOffset.UtcNow));
    }

    public void NotifyChanged(PasswordRecoveryContact contact) =>
        _pending.Writer.TryWrite(new(contact.Email, contact, DateTimeOffset.UtcNow));

    private static PartitionedRateLimiter<string> Accounts(TimeSpan window, int count) =>
        PartitionedRateLimiter.Create<string, string>(email => RateLimitPartition.GetSlidingWindowLimiter(
            email, _ => new SlidingWindowRateLimiterOptions
            {
                Window = window, PermitLimit = count, SegmentsPerWindow = 60, QueueLimit = 0
            }));

    public void Dispose() => _accounts.Dispose();
}

internal sealed class PasswordRecoveryWorker(PasswordRecoveryQueue queue, IServiceScopeFactory scopes,
    IOptions<PasswordRecoveryOptions> options, ILogger<PasswordRecoveryWorker> logger) : BackgroundService
{
    private static readonly Lazy<EmailInlineImage> Brand = new(() =>
    {
        using var stream = typeof(PasswordRecoveryWorker).Assembly.GetManifestResourceStream(
            "RapidWiki.Infrastructure.Services.ProcedurePdf.logo_rapid.png")
            ?? throw new InvalidOperationException("Logo institucional ausente.");
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return new("rapid-fibra.png", "rapidwiki-brand", buffer.ToArray());
    });

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var work in queue.Pending.ReadAllAsync(stoppingToken))
        {
            if (DateTimeOffset.UtcNow - work.QueuedAt > TimeSpan.FromMinutes(5)) continue;
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var email = scope.ServiceProvider.GetRequiredService<IEmailService>();
                if (work.ChangedAccount is { } changed)
                {
                    await email.SendAsync(PasswordChanged(changed), stoppingToken);
                }
                else if (options.Value.FrontendUrl is { } frontend)
                {
                    var identity = scope.ServiceProvider.GetRequiredService<IPasswordRecoveryIdentity>();
                    if (await identity.IssueAsync(work.Email, stoppingToken) is { } reset)
                    {
                        var link = new Uri(new Uri(frontend), "/reset-password").AbsoluteUri;
                        var fragment = QueryHelpers.AddQueryString("", new Dictionary<string, string?>
                        {
                            ["email"] = reset.Contact.Email, ["token"] = reset.Token
                        })[1..];
                        await email.SendAsync(RecoveryLink(reset.Contact, $"{link}#{fragment}"), stoppingToken);
                    }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception error)
            {
                // SMTP exceptions can include recipient addresses or server replies.
                logger.LogWarning("Falha ao processar um e-mail de recuperação ({Tipo}).", error.GetType().Name);
            }
        }
    }

    private static EmailMessage RecoveryLink(PasswordRecoveryContact account, string url)
    {
        var link = WebUtility.HtmlEncode(url);
        var text = $"""
            Olá, {account.Name}.

            Recebemos uma solicitação para redefinir sua senha na RapidWiki.
            Use o link abaixo em até 30 minutos:
            {url}

            Se você não fez a solicitação, ignore esta mensagem.

            RapidWiki · Rapid Fibra
            Mensagem automática.
            """;

        return new(account.Email, "RapidWiki | Redefinição de senha", text, Layout($"""
            <p>Olá, {WebUtility.HtmlEncode(account.Name)}.</p>
            <p>Recebemos uma solicitação para redefinir sua senha na RapidWiki. O link é válido por 30 minutos.</p>
            <p style="margin:28px 0"><a href="{link}" style="background:#1d4ed8;color:#fff;text-decoration:none;padding:12px 18px;border-radius:6px;display:inline-block">Redefinir minha senha</a></p>
            <p>Se o botão não funcionar, copie e cole este endereço no navegador:</p>
            <p style="overflow-wrap:anywhere;word-break:break-all"><a href="{link}">{link}</a></p>
            <p>Se você não fez a solicitação, ignore esta mensagem.</p>
            """), Brand.Value);
    }

    private static EmailMessage PasswordChanged(PasswordRecoveryContact account) =>
        new(account.Email, "RapidWiki | Senha alterada",
            $"Olá, {account.Name}.\n\nSua senha da RapidWiki foi alterada. Se você não reconhece essa alteração, contate a administração.\n\nRapidWiki · Rapid Fibra\nMensagem automática.",
            Layout($"""
                <p>Olá, {WebUtility.HtmlEncode(account.Name)}.</p>
                <p>Sua senha da RapidWiki foi alterada. Se você não reconhece essa alteração, contate a administração.</p>
                """), Brand.Value);

    private static string Layout(string content) => $"""
        <!doctype html>
        <html lang="pt-BR"><body style="margin:0;background:#f7f8fa;color:#18181b;font:16px Arial,sans-serif">
        <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="background:#f7f8fa">
        <tr><td align="center" style="padding:24px 12px">
          <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="max-width:580px;background:#fff;border:1px solid #e4e4e7">
            <tr><td style="padding:22px 24px;border-bottom:2px solid #e5a928">
              <img src="cid:rapidwiki-brand" width="108" alt="Rapid Fibra" style="display:block">
              <div style="margin-top:12px;font-weight:bold">RapidWiki</div>
            </td></tr>
            <tr><td style="padding:12px 24px 20px;line-height:1.5">{content}</td></tr>
            <tr><td style="padding:16px 24px;border-top:1px solid #e4e4e7;color:#454952;font-size:13px">RapidWiki · Rapid Fibra<br>Mensagem automática.</td></tr>
          </table>
        </td></tr></table></body></html>
        """;
}
