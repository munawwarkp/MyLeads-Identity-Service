using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IRoleRepository
    {
        public Task<Role?> GetRoleAsync(
           Guid companyId,
           string roleName,
           CancellationToken cancellationToken = default);

        //When an owner invites an employee, they select a RoleId.
        Task<Role?> GetByIdAsync(
           Guid companyId,
           Guid roleId,
           CancellationToken cancellationToken = default);
    }

}
