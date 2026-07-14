using FluentEmail.Core;

namespace BackgroundJob.Services;

public sealed class EmailService(IFluentEmail fluentEmail) : IEmailService
{
    public async Task SendEmailAsync(
        string recipient,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipient);
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        ArgumentException.ThrowIfNullOrWhiteSpace(body);

        try
        {
            var response = await fluentEmail
                .To(recipient)
                .Subject(subject)
                .Body(body, isHtml)
                .SendAsync(cancellationToken);

            if (!response.Successful)
            {
                throw new EmailDeliveryException(
                    $"Email delivery failed: {string.Join("; ", response.ErrorMessages)}");
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (EmailDeliveryException)
        {
            throw;
        }
        catch (Exception exception)
        {
            throw new EmailDeliveryException("Email delivery failed.", exception);
        }
    }
}
