using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Used for case-insensitive email lookup.
        //public string NormalizedEmail { get; set; } = string.Empty;

        // Store only the password hash, never the plain password.
        public string PasswordHash { get; set; } = string.Empty;

        // Represents the global account status.
        public bool IsActive { get; set; } = true;

        public bool IsEmailVerified { get; set; } = false;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAtUtc { get; set; }
    }
}
