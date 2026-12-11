using System.ComponentModel.DataAnnotations;
using MediatR;

namespace RapidWiki.Application.PasswordRecovery;

public sealed record ForgotPasswordRequest([StringLength(254)] string Email) : IRequest<bool>;

public sealed record ResetPasswordRequest(
    [StringLength(254)] string Email,
    [StringLength(2048)] string Token,
    [StringLength(256)] string Password) : IRequest<PasswordResetStatus>;

public enum PasswordResetStatus { Success, InvalidLink, PasswordPolicy }

public sealed record PasswordRecoveryContact(Guid Id, string Email, string Name);
public sealed record PasswordResetResult(PasswordResetStatus Status, PasswordRecoveryContact? Contact = null);

public interface IPasswordRecoveryIdentity
{
    Task<(PasswordRecoveryContact Contact, string Token)?> IssueAsync(string email, CancellationToken ct);
    Task<PasswordResetResult> ResetAsync(string email, string encodedToken, string password, CancellationToken ct);
}

public interface IPasswordRecoveryQueue
{
    void RequestLink(string normalizedEmail);
    void NotifyChanged(PasswordRecoveryContact contact);
}

public sealed class PasswordRecoveryHandler(IPasswordRecoveryQueue queue, IPasswordRecoveryIdentity identity)
    : IRequestHandler<ForgotPasswordRequest, bool>, IRequestHandler<ResetPasswordRequest, PasswordResetStatus>
{
    private static string? NormalizeEmail(string? value)
    {
        var email = value?.Trim();
        return email is { Length: > 0 and <= 254 } && new EmailAddressAttribute().IsValid(email)
            ? email.Normalize().ToUpperInvariant() : null;
    }

    public Task<bool> Handle(ForgotPasswordRequest request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var email = NormalizeEmail(request.Email);
        if (email is null) return Task.FromResult(false);
        queue.RequestLink(email);
        return Task.FromResult(true);
    }

    public async Task<PasswordResetStatus> Handle(ResetPasswordRequest request, CancellationToken ct)
    {
        var email = NormalizeEmail(request.Email);
        if (email is null || request.Token is not { Length: > 0 and <= 2048 } ||
            request.Password is not { Length: > 0 and <= 256 })
            return PasswordResetStatus.InvalidLink;

        var result = await identity.ResetAsync(email, request.Token, request.Password, ct);
        if (result.Contact is { } contact) queue.NotifyChanged(contact);
        return result.Status;
    }
}
