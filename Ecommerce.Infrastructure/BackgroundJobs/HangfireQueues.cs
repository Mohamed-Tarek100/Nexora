using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.BackgroundJobs
{
    public static class HangfireQueues
    {
      
        public const string Emails = "emails";
        public const string Default = "default";

        
        public static readonly string[] All = [ Emails, Default];
    }
}
