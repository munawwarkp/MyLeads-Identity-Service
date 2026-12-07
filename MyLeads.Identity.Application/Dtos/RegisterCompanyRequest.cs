using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Dtos
{
    public class RegisterCompanyRequest
    {
        //idempotency
        public string IdempotencyKey { get; set; } = string.Empty;


        // User details
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // Company details
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyEmail { get; set; }
        public string? CompanyPhoneNumber { get; set; }
        public string? CompanyAddress { get; set; }
        public string Currency { get; set; } = "INR";
    }
}
