namespace RapidWiki.Infrastructure.Services.PasswordRecovery;

public sealed class PasswordRecoveryOptions
{
    public const string Section = "PasswordRecovery";
    public string? FrontendUrl { get; set; }
    public int RequestsPerAccountPerMinute { get; set; } = 1;
    public int RequestsPerAccountPerHour { get; set; } = 5;
    public int RequestsPerIp { get; set; } = 40;
    public int ResetsPerIp { get; set; } = 60;
    public bool TrustLoopbackProxy { get; set; }

    public static bool ValidFrontend(string? value, bool development) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttps || development && uri.IsLoopback && uri.Scheme == Uri.UriSchemeHttp) &&
        uri.AbsolutePath == "/" && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0;
}
