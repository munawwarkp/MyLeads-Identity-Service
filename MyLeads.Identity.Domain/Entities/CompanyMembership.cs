using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Entities
{
    public class CompanyMembership
    {
        public Guid Id { get; set; }

        // Reference to Tenant Service
        public Guid CompanyId { get; set; }

        // Reference to User in Identity Service
        public Guid UserId { get; set; }

        // Reference to Role in Identity Service
        public Guid RoleId { get; set; }

        public MembershipStatus Status { get; set; } = MembershipStatus.Inactive;

        public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? DeactivatedAtUtc { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;

        public Role Role { get; set; } = null!;
    }
}
