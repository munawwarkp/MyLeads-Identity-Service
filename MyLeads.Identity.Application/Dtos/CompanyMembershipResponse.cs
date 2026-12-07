using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Dtos
{
    public class CompanyMembershipResponse
    {
        public Guid CompanyId { get; set; }
        public Guid RoleId { get; set; }
    }
}
