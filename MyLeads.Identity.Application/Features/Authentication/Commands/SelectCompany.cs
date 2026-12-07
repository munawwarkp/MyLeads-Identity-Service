using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Features.Authentication.Commands
{
    public class SelectCompany(
        IMembershipRepository membershipRepository,
        IUserRepository userRepository,
        ICurrentUserContext currentUserContext,
        ITokenService tokenService)
    {
        public async Task<SigninResponse> ExecuteAsync(
            SelectCompanyRequest request,
            CancellationToken cancellationToken = default)
        {
            var userId = currentUserContext.UserId;

            //validate the selected commpany membership
            var membership = await membershipRepository.GetMembershipAsync(
                request.CompanyId,
                userId,
                cancellationToken);

            if(membership == null || membership.Status != MembershipStatus.Active)
            {
                throw new UnauthorizedAccessException(
                    "You do not have access to the selected company.");
            }

            var user = await userRepository.GetByIdAsync(
                userId,
                cancellationToken);

            if(user == null)
            {
                throw new UnauthorizedAccessException(
                    "User account is inactive or does not exist.");
            }

            var accessToken = tokenService.GenerateCompanyAccessToken(
                user,
                membership.CompanyId,
                membership.RoleId);

            return new SigninResponse
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                AccessToken = accessToken,
                Companies = new List<CompanyMembershipResponse>
                {
                    new CompanyMembershipResponse
                    {
                        CompanyId = membership.CompanyId,
                        RoleId = membership.RoleId
                    }
                }
            };
        }
    }
}
