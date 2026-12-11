using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RapidWiki.Application.PasswordRecovery;
using RapidWiki.Infrastructure.Persistence;

namespace RapidWiki.Infrastructure.Services.PasswordRecovery;

internal sealed class RecoveryTokenOptions : DataProtectionTokenProviderOptions
{
    public RecoveryTokenOptions()
    {
        Name = "RapidWiki.PasswordRecovery";
        TokenLifespan = TimeSpan.FromMinutes(30);
    }
}

internal sealed class RecoveryTokenProvider(IDataProtectionProvider protection,
    IOptions<RecoveryTokenOptions> options, ILogger<DataProtectorTokenProvider<IdentityUser<Guid>>> logger)
    : DataProtectorTokenProvider<IdentityUser<Guid>>(protection, options, logger)
{
    public const string ProviderName = "PasswordRecovery";
}

internal sealed class PasswordRecoveryIdentity(UserManager<IdentityUser<Guid>> users, RapidWikiDbContext database)
    : IPasswordRecoveryIdentity
{
    public async Task<(PasswordRecoveryContact Contact, string Token)?> IssueAsync(string email, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var user = await users.FindByEmailAsync(email);
        // RapidWiki uses EmailConfirmed as the active-account flag.
        if (user is not { EmailConfirmed: true, Email: not null }) return null;

        var profile = await database.Usuarios.AsNoTracking().SingleOrDefaultAsync(item => item.Id == user.Id, ct);
        if (profile is null) return null;
        var token = await users.GeneratePasswordResetTokenAsync(user);
        return (new(user.Id, user.Email, profile.Nome), WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token)));
    }

    public async Task<PasswordResetResult> ResetAsync(string email, string encodedToken, string password, CancellationToken ct)
    {
        string token;
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encodedToken));
        }
        catch (FormatException)
        {
            return new(PasswordResetStatus.InvalidLink);
        }

        ct.ThrowIfCancellationRequested();
        var user = await users.FindByEmailAsync(email);
        if (user is not { EmailConfirmed: true, Email: not null }) return new(PasswordResetStatus.InvalidLink);

        var profile = await database.Usuarios.SingleOrDefaultAsync(item => item.Id == user.Id, ct);
        if (profile is null) return new(PasswordResetStatus.InvalidLink);

        await using var transaction = await database.Database.BeginTransactionAsync(ct);
        var result = await users.ResetPasswordAsync(user, token, password);
        if (!result.Succeeded)
            return new(result.Errors.All(error => error.Code.StartsWith("Password", StringComparison.Ordinal))
                ? PasswordResetStatus.PasswordPolicy : PasswordResetStatus.InvalidLink);

        profile.ConfirmarTrocaDeSenha();
        await database.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return new(PasswordResetStatus.Success, new(user.Id, user.Email, profile.Nome));
    }
}
