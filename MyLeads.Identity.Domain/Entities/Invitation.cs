using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Entities
{
    public class Invitation
    {
        public Guid Id { get; set; }

        // External reference to Tenant Service- not foreign key
        public Guid CompanyId { get; set; }

        // Email of the invited employee
        public string Email { get; set; } = string.Empty;

        // Role assigned when invitation is accepted
        public Guid RoleId { get; set; }

        // User who sent the invitation
        public Guid InvitedByUserId { get; set; }

        // Store token hash, never the original token
        public string TokenHash { get; set; } = string.Empty;

        public InvitationStatus Status { get; set; }

        public DateTime ExpiresAtUtc { get; set; }

        public DateTime? AcceptedAtUtc { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
