using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Entities
{
    public class Permission
    {
        public Guid Id { get; set; }

        // Unique permission code.
        public string Name { get; set; } = string.Empty;

        public string Module { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Navigation property
        public ICollection<RolePermission> RolePermissions { get; set; }
            = new List<RolePermission>();
    }
}
