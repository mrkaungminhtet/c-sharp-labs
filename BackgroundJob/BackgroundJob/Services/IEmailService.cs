namespace BackgroundJob.Services;

public interface IEmailService
{
    Task SendEmailAsync(
        string recipient,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default);
}
