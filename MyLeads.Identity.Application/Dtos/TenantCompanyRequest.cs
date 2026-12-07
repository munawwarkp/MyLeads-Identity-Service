using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Dtos
{
    public class TenantCompanyRequest
    {
        public string IdempotencyKey { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string Currency { get; set; } = "INR";
    }
}
