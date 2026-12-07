using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Enums
{
    public enum RegistrationStatus
    {
        Pending = 0,
        UserCreated = 1,
        CompanyCreated = 2,
        RolesInitialized = 3,
        MembershipCreated = 4,
        Completed = 5,
        Failed = 6
    }
}
