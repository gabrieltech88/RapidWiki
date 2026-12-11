using System.Net;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using RapidWiki.Infrastructure.Services.PasswordRecovery;

namespace RapidWiki.Api.Authentication;

internal static class PasswordRecoveryConfiguration
{
    public const string RequestPolicy = "password-recovery-request";
    public const string ResetPolicy = "password-recovery-reset";

    public static bool AddPasswordRecoveryConfiguration(this WebApplicationBuilder builder)
    {
        var section = builder.Configuration.GetSection(PasswordRecoveryOptions.Section);
        builder.Services.AddOptions<PasswordRecoveryOptions>().Bind(section)
            .PostConfigure(options =>
            {
                if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(options.FrontendUrl))
                    options.FrontendUrl = "http://localhost:5173";
            })
            .Validate(options => options.FrontendUrl is null ||
                PasswordRecoveryOptions.ValidFrontend(options.FrontendUrl, builder.Environment.IsDevelopment()),
                "Configure PasswordRecovery:FrontendUrl com uma origem pública HTTPS.")
            .Validate(options => options.RequestsPerAccountPerMinute > 0 && options.RequestsPerAccountPerHour > 0 &&
                options.RequestsPerIp > 0 && options.ResetsPerIp > 0, "Os limites da recuperação devem ser positivos.")
            .ValidateOnStart();

        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(RequestPolicy, context => Partition(context, false));
            options.AddPolicy(ResetPolicy, context => Partition(context, true));
            options.OnRejected = async (context, ct) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry))
                    context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(retry.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                await Results.Problem(statusCode: 429, title: "Muitas solicitações. Aguarde e tente novamente.")
                    .ExecuteAsync(context.HttpContext);
            };
        });

        ConfigureDataProtection(builder);

        var trustProxy = section.GetValue<bool>(nameof(PasswordRecoveryOptions.TrustLoopbackProxy));
        if (trustProxy)
            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                options.ForwardLimit = 1;
                options.KnownIPNetworks.Clear();
                options.KnownProxies.Clear();
                options.KnownProxies.Add(IPAddress.Loopback);
                options.KnownProxies.Add(IPAddress.IPv6Loopback);
            });

        return trustProxy;
    }

    private static RateLimitPartition<string> Partition(HttpContext context, bool reset)
    {
        var settings = context.RequestServices.GetRequiredService<IOptions<PasswordRecoveryOptions>>().Value;
        var address = context.Connection.RemoteIpAddress;
        if (address?.IsIPv4MappedToIPv6 == true) address = address.MapToIPv4();
        return RateLimitPartition.GetSlidingWindowLimiter(address?.ToString() ?? "unknown", _ =>
            new SlidingWindowRateLimiterOptions
            {
                Window = TimeSpan.FromMinutes(15), SegmentsPerWindow = 15, QueueLimit = 0,
                PermitLimit = reset ? settings.ResetsPerIp : settings.RequestsPerIp
            });
    }

    private static void ConfigureDataProtection(WebApplicationBuilder builder)
    {
        var config = builder.Configuration.GetSection("DataProtection");
        var protection = builder.Services.AddDataProtection();
        if (!string.IsNullOrWhiteSpace(config["ApplicationName"]))
            protection.SetApplicationName(config["ApplicationName"]!);

        if (config["KeysPath"] is { Length: > 0 } path)
        {
            if (!Path.IsPathFullyQualified(path))
                throw new InvalidOperationException("DataProtection:KeysPath deve ser um caminho absoluto.");

            protection.PersistKeysToFileSystem(new DirectoryInfo(path));
            if (OperatingSystem.IsWindows()) protection.ProtectKeysWithDpapi();
        }

        if (config["CertificatePath"] is { Length: > 0 } certificate)
            protection.ProtectKeysWithCertificate(X509CertificateLoader.LoadPkcs12FromFile(
                certificate, config["CertificatePassword"]));
    }
}
