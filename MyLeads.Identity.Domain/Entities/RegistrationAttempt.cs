using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Entities
{
    public class RegistrationAttempt
    {
        public Guid Id { get; set; }

        public string IdempotencyKey { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public Guid? UserId { get; set; }

        // Reference to Tenant Service
        public Guid? CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;

        public RegistrationStatus Status { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? CompletedAtUtc { get; set; }

        public string? LastError { get; set; }

        public DateTime? LastFailedAtUtc { get; set; }
        public RegistrationType Type { get; set; }
    }
}
