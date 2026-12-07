using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Dtos
{
    public class RegisterCompanyResponse
    {
        public Guid UserId { get; set; }
        public Guid CompanyId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
