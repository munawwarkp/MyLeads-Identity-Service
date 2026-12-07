using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Jwt
{
    public class JwtOption
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public string SecretKey { get; set; } = string.Empty;

        public int ExpirationInMinutes { get; set; } = 15;
    }
}
