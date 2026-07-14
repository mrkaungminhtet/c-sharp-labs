using System.ComponentModel.DataAnnotations;

namespace BackgroundJob.Options;

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    [Required, EmailAddress]
    public string FromAddress { get; init; } = string.Empty;

    [Required]
    public string FromName { get; init; } = string.Empty;

    [Required]
    public string SmtpHost { get; init; } = string.Empty;

    [Range(1, 65535)]
    public int SmtpPort { get; init; } = 25;

    public bool EnableSsl { get; init; } = true;

    public string? Username { get; init; }

    public string? Password { get; init; }
}
