using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Identity.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Jobs
{
    public class EmailConfirmationJob(
        IEmailNotification emailNotification,
        IEmailBodyBuilder emailBodyBuilder
        )
    {
        private readonly IEmailNotification _emailNotification = emailNotification;
        private readonly IEmailBodyBuilder _emailBodyBuilder = emailBodyBuilder;

        public  Task ExecuteAsync(AppUserConfirmationEmailDto user,string code,string origin, CancellationToken cancellationToken)
        {

            var result =  EmailConfirmation(user, code, origin);

            return  result;
        }

        private async Task EmailConfirmation(AppUserConfirmationEmailDto user, string code,string origin)
        {
           
            var emailBody = _emailBodyBuilder.GenerateEmailBody("EmailConfirmation",

                new Dictionary<string, string>
                {
                    {"{{name}}",user.FirstName },
                    {"{{action_url}}",$"{origin}#/auth/emailConformation?userId={user.Userid}&code={code}" }
                }

                );

            await _emailNotification.EmailNotificationAsync(user.Email!, "🔗Nexora : Email Confirmation", emailBody);
        }

    }
}
