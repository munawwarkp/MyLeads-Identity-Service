using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Features.MembershipsCompany.Commands
{
    public class CreateOwnerMembership
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMembershipRepository _membershipRepository;
        public CreateOwnerMembership(
            IRoleRepository roleRepository,
            IMembershipRepository membershipRepository)
        {
            _roleRepository = roleRepository;
            _membershipRepository = membershipRepository;
        }
        public  async Task CreateOwnerMembershipAsync(
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            //throw new Exception("Simulated failure during owner membership creation.");

            var ownerRole = await _roleRepository.GetRoleAsync(
                companyId,
                "Owner",
                cancellationToken); 

            if(ownerRole == null)
                throw new InvalidOperationException("Owner role not found.");

            var existingMembership = await _membershipRepository.GetMembershipAsync(
                companyId,
                userId,
                cancellationToken);

            //If the user already has an Owner membership for this company,
            //there is no need to create another one.
            if (existingMembership != null)
            {
                return;
            }

            //if (existingMembership != null)
            //    throw new InvalidOperationException("Membership already exists.");

            var membership = new CompanyMembership
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                UserId = userId,
                RoleId = ownerRole.Id,
                Status = MembershipStatus.Active,
                JoinedAtUtc = DateTime.UtcNow
            };

            await _membershipRepository.AddMembershipAsync(
                membership,
                cancellationToken);

            await _membershipRepository.SaveChangesAsync(cancellationToken);

        }
    }
}
