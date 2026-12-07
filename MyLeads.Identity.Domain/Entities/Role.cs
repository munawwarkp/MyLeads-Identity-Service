using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; set; }

        // Tenant ID is owned by Tenant Service.
        public Guid CompanyId { get; set; }

        public string Name { get; set; } = string.Empty;

        // Identifies application-provided roles.
        public bool IsSystemRole { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<RolePermission> RolePermissions { get; set; }
            = new List<RolePermission>();

        public ICollection<CompanyMembership> Memberships { get; set; }
            = new List<CompanyMembership>();
    }
}
