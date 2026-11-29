using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Options
{
    public class EmailOptions
    {
        public string Mail { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
    }
}
