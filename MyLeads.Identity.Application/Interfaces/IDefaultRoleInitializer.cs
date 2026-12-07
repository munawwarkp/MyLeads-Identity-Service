using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IDefaultRoleInitializer
    {
        Task InitializeAsync(
            Guid companyId,
            CancellationToken cancellationToken = default);
    }
}
