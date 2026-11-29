using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Common.Interfaces
{
    public class UtilityService
    {
        public static string MaskEmail(string email)
        {
            int atindex = email.IndexOf('@');
            if (atindex <= 1)
            {
                return $"****{email.AsSpan(atindex)}";
            }

            return email[0] + "****" + email[atindex - 1] + email[atindex..];

        }
    }
}
