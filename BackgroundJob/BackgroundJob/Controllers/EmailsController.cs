using BackgroundJob.Contracts;
using BackgroundJob.Services;
using Microsoft.AspNetCore.Mvc;

namespace BackgroundJob.Controllers;

[ApiController]
[Route("api/emails")]
public sealed class EmailsController(
    IEmailService emailService,
    ILogger<EmailsController> logger) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> SendAsync(
        [FromBody] SendEmailRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await emailService.SendEmailAsync(
                request.Recipient,
                request.Subject,
                request.Body,
                request.IsHtml,
                cancellationToken);

            return NoContent();
        }
        catch (EmailDeliveryException exception)
        {
            logger.LogWarning(exception, "The configured mail server rejected email delivery.");

            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Email delivery failed",
                detail: "The email could not be delivered by the configured mail server.");
        }
    }
}
