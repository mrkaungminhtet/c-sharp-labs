using System.ComponentModel.DataAnnotations;

namespace BackgroundJob.Contracts;

public sealed class SendEmailRequest
{
    [Required, EmailAddress]
    public string Recipient { get; init; } = string.Empty;

    [Required]
    public string Subject { get; init; } = string.Empty;

    [Required]
    public string Body { get; init; } = string.Empty;

    public bool IsHtml { get; init; } = true;
}
