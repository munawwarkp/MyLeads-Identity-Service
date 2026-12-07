using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Entities
{
    public class EmployeeSeat
    {
        public Guid Id { get; set; }

        // Tenant ID belongs to Tenant Service.
        public Guid CompanyId { get; set; }

        // User ID belongs to Identity Service.
        // Null means the seat is available.
        public Guid? AssignedUserId { get; set; }

        public EmployeeSeatStatus Status { get; set; } = EmployeeSeatStatus.Available;

        public DateTime? AssignedAtUtc { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation property
        public User? AssignedUser { get; set; }
    }
}
