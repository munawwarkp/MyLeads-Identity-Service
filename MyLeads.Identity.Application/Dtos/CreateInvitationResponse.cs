using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Dtos
{
    public class CreateInvitationResponse
    {
        public Guid InvitationId { get; set; }

        public string Email { get; set; } = string.Empty;

        public DateTime ExpiresAtUtc { get; set; }
    }
}
