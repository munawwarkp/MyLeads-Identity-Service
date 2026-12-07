using MyLeads.Identity.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface ITenantServiceClient
    {
        Task<TenantCompanyResponse> CreateCompanyAsync(
            TenantCompanyRequest request,
            CancellationToken cancellationToken = default
            );

        Task<TenantCompanyResponse?> GetCompanyByIdAsync(
       Guid companyId,
       CancellationToken cancellationToken = default
   );
    }
}
