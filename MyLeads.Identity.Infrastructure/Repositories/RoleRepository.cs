using Microsoft.EntityFrameworkCore;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Repositories
{
    public class RoleRepository(AppDbContext context) : IRoleRepository
    {
        public async Task<Role?> GetRoleAsync(
           Guid companyId,
           string roleName,
           CancellationToken cancellationToken = default)
        {
            return await context.Roles
                .FirstOrDefaultAsync(
                    x => x.CompanyId == companyId &&
                         x.Name == roleName,
                    cancellationToken);
        }

        public async Task<Role?> GetByIdAsync(
            Guid companyId,
            Guid roleId,
            CancellationToken cancellationToken = default)
        {
            return await context.Roles
                .FirstOrDefaultAsync(
                    x => x.CompanyId == companyId && x.Id == roleId,
                    cancellationToken);
        }
    }
}
