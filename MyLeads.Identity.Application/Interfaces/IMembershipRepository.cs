using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IMembershipRepository
    {
        Task<CompanyMembership?> GetMembershipAsync(
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<CompanyMembership?> GetMembershipWithPermissionsAsync(
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task AddMembershipAsync(
            CompanyMembership membership,
            CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(
         CancellationToken cancellationToken = default);

        Task<List<CompanyMembership>> GetActiveByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
