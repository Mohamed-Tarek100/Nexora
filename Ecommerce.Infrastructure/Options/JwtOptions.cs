using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ecommerce.Infrastructure.Options
{
    public class JwtOptions
    {
        [Required]
        public string Secret { get; init; } = string.Empty;
        [Required]
        public string Issuer { get; init; } = string.Empty;
        [Required]
        public string Audience { get; init; } = string.Empty;
        [Required, Range(1, int.MaxValue)]
        public int TokenExpirationInMinutes { get; init; }
    }
}
