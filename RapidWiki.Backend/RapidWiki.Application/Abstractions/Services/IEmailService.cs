namespace RapidWiki.Application.Interfaces;

public sealed record EmailInlineImage(string Name, string ContentId, byte[] Content);

public sealed record EmailMessage(string Recipient, string Subject, string Text, string Html,
    EmailInlineImage? InlineImage = null);

public interface IEmailService
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
