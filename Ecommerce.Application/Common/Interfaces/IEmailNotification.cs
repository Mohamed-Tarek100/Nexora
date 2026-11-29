using Ecommerce.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface IEmailNotification
    {

        public Task EmailNotificationAsync(string email, string subject, string htmlMessage);

        public Task SendEmailWithAttachmentsAsync(string email, string subject,
            string htmlMessage, IReadOnlyList<EmailAttachment> attachments, CancellationToken cancellationToken = default);

    }
}
