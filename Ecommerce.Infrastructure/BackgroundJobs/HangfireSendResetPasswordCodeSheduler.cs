using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Identity.Dtos;
using Ecommerce.Application.Features.Identity.Jobs;
using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.BackgroundJobs
{
    public class HangfireSendResetPasswordCodeSheduler (IBackgroundJobClient jobClient): ISendResetPasswordCodeScheduler
    {
        private readonly IBackgroundJobClient _jobClient = jobClient;

        public void Enqueue(AppUserConfirmationEmailDto user, string code, string origin)
        {
            var job = Job.FromExpression<SendResetPasswordCodeJob>(
                j => j.ExecuteAsync(user,code,origin, CancellationToken.None));

            _jobClient.Create(job, new EnqueuedState(HangfireQueues.Emails));
        }
    }
}
