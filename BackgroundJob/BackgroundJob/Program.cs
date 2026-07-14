using System.Net;
using System.Net.Mail;
using BackgroundJob.Options;
using BackgroundJob.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services
    .AddOptions<EmailOptions>()
    .BindConfiguration(EmailOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

var emailOptions = builder.Configuration
    .GetRequiredSection(EmailOptions.SectionName)
    .Get<EmailOptions>()
    ?? throw new InvalidOperationException("Email configuration is missing.");

builder.Services
    .AddFluentEmail(emailOptions.FromAddress, emailOptions.FromName)
    .AddSmtpSender(() => new SmtpClient(emailOptions.SmtpHost, emailOptions.SmtpPort)
    {
        EnableSsl = emailOptions.EnableSsl,
        Credentials = string.IsNullOrWhiteSpace(emailOptions.Username)
            ? CredentialCache.DefaultNetworkCredentials
            : new NetworkCredential(emailOptions.Username, emailOptions.Password)
    });

builder.Services.AddTransient<IEmailService, EmailService>();

var app = builder.Build();

app.MapOpenApi();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
