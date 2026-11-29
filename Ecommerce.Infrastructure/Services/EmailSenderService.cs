
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Common.Models;
using Ecommerce.Infrastructure.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Ecommerce.Infrastructure.Services
{
    public class EmailSenderService(IOptions<EmailOptions> options, ILogger<EmailSenderService> logger)
        : IEmailNotification, IEmailSender
    {
        private readonly EmailOptions _emailOptions = options.Value;

        public Task EmailNotificationAsync(
            string email, string subject, string htmlMessage)
        {
            return SendEmailAsync(email, subject, htmlMessage);
        }

        public Task SendEmailAsync(
            string email, string subject, string htmlMessage)
        {
            return SendCore(
                email, subject, htmlMessage, null, CancellationToken.None);
        }

        public Task SendEmailWithAttachmentsAsync(
            string email,
            string subject,
            string htmlMessage,
            IReadOnlyList<EmailAttachment> attachments,
            CancellationToken cancellationToken = default)
        {
            return SendCore(
                email, subject, htmlMessage, attachments, cancellationToken);
        }

        private async Task SendCore(
            string email,
            string subject,
            string htmlMessage,
            IReadOnlyList<EmailAttachment>? attachments,
            CancellationToken cancellationToken = default)
        {
            var message = new MimeMessage
            {
                Subject = subject
            };

            message.From.Add(new MailboxAddress(
                _emailOptions.DisplayName,
                _emailOptions.Mail));

            message.To.Add(MailboxAddress.Parse(email));

            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };

            if (attachments is { Count: > 0 })
            {
                foreach (var attachment in attachments)
                {
                    builder.Attachments.Add(
                        attachment.FileName,
                        attachment.Content,
                        ContentType.Parse(attachment.ContentType));
                }
            }

            message.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            try
            {
                await smtp.ConnectAsync(
                    _emailOptions.Host,
                    _emailOptions.Port,
                    SecureSocketOptions.StartTls,
                    cancellationToken);

                logger.LogInformation("Connected to SMTP server.");

                await smtp.AuthenticateAsync(
                    _emailOptions.Username,
                    _emailOptions.Password,
                    cancellationToken);

                logger.LogInformation("SMTP authentication successful.");

                var response = await smtp.SendAsync(
                    message, cancellationToken);

                logger.LogInformation(
                    "SMTP Send Response: {Response}", response);

                await smtp.DisconnectAsync(true, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Email sending failed.");
                throw;
            }
        }
    }
}
