using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Events
{
    public class EmployeeInvitedEvent
    {
        public Guid InvitationId { get; set; }
        public Guid EventId { get; set; } = Guid.NewGuid();

        public Guid CompanyId { get; set; }

        public string Email { get; set; } = string.Empty;

        public string InvitationToken { get; set; } = string.Empty;

        public DateTime ExpiresAtUtc { get; set; }
    }
}
