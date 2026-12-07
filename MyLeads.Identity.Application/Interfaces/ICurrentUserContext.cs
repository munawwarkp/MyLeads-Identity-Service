using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface ICurrentUserContext
    {
        Guid UserId { get; }

        Guid CompanyId { get; }
    }
}
