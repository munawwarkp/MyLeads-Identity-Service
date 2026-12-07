using Microsoft.EntityFrameworkCore;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Domain.Enums;
using MyLeads.Identity.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Repositories
{
    public class MembershipRepository(
        AppDbContext _context) : IMembershipRepository
    {
        public async Task AddMembershipAsync(CompanyMembership membership, CancellationToken cancellationToken = default)
        {
            await _context.CompanyMemberships.AddAsync(
              membership,
              cancellationToken);
        }

        public async Task<CompanyMembership?> GetMembershipAsync(Guid companyId, Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.CompanyMemberships
               .FirstOrDefaultAsync(
                   x => x.CompanyId == companyId &&
                        x.UserId == userId,
                   cancellationToken);
        }

        public async Task<CompanyMembership?> GetMembershipWithPermissionsAsync(
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await _context.CompanyMemberships
                .Include(x => x.Role)
                    .ThenInclude(x => x.RolePermissions)
                        .ThenInclude(x => x.Permission)
                .FirstOrDefaultAsync(
                    x => x.CompanyId == companyId &&
                         x.UserId == userId,
                    cancellationToken);
        }

        public async Task<int> SaveChangesAsync(
          CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<CompanyMembership>> GetActiveByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await _context.CompanyMemberships
                .Where(m => m.UserId == userId &&
                            m.Status == MembershipStatus.Active)
                .ToListAsync(cancellationToken);
        }
    }
}
