using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Dtos
{
    //contains company owner must provide when inviting a new employee.
    public class CreateInvitationRequest
    {
        public string Email { get; set; } = string.Empty;

        public Guid RoleId { get; set; }
    }
}
