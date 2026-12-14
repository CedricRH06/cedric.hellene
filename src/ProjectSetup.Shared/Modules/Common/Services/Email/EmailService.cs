using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectSetup.Shared.Modules.Common.Domain.Inputs;

namespace ProjectSetup.Shared.Modules.Common.Services.Email;

public interface IEmailService
{
    Task SendAsync(SendEmailInput input, CancellationToken ct = default);
}

public class GoogleSmtpEmailService(
    IOptions<SmtpSettings> options,
    ILogger<GoogleSmtpEmailService> logger) : IEmailService
{
    private readonly SmtpSettings settings = options.Value;

    public async Task SendAsync(SendEmailInput input, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(settings.Host) || settings.Port <= 0)
            throw new InvalidOperationException("SMTP host and port are not configured.");

        if (string.IsNullOrWhiteSpace(settings.Username) || string.IsNullOrWhiteSpace(settings.Password))
            throw new InvalidOperationException("Google SMTP credentials (Smtp:Username and Smtp:Password) are not configured.");

        var fromEmail = string.IsNullOrWhiteSpace(settings.FromEmail)
            ? settings.Username.Trim()
            : settings.FromEmail.Trim();

        var fromAddress = string.IsNullOrWhiteSpace(settings.FromName)
            ? new MailAddress(fromEmail)
            : new MailAddress(fromEmail, settings.FromName.Trim());

        using var message = new MailMessage
        {
            From = fromAddress,
            Subject = input.Subject.Trim(),
            Body = input.Body,
            IsBodyHtml = input.IsHtml
        };
        message.To.Add(input.To.Trim());

        using var client = new SmtpClient(settings.Host.Trim(), settings.Port)
        {
            EnableSsl = settings.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(settings.Username.Trim(), settings.Password)
        };

        await client.SendMailAsync(message, ct);
        logger.LogInformation("Email sent to {Recipient} via {Host}:{Port}", input.To.Trim(), settings.Host, settings.Port);
    }
}

