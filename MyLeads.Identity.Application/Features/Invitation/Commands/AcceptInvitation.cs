using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Text;

namespace MyLeads.Identity.Application.Features.Invitation.Commands
{
    public class AcceptInvitation(
        IInvitationRepository invitationRepository,
        ICurrentUserContext currentUserContext,
        IMembershipRepository membershipRepository,
        IUserRepository userRepository)
    {

        public async Task<AcceptInvitationResponse> ExecuteAsync(
            AcceptInvitationRequest request,
            CancellationToken cancellationToken = default)
        {
            //hash token 
            if (string.IsNullOrWhiteSpace(request.Token))
            {
                throw new InvalidOperationException(
                    "Invitation token is required.");
            }

            var tokenBytes = Convert.FromBase64String(request.Token);
            var tokenHash = Convert.ToHexString(
                SHA256.HashData(tokenBytes));

            //retrieve invitation by token hash
            var invitation = await invitationRepository.GetByTokenHashAsync(
                tokenHash,
                cancellationToken);

            if (invitation == null)
            {
                throw new InvalidOperationException(
                    "Invalid invitation token.");
            }

            if (invitation.Status != InvitationStatus.Pending)
            {
                throw new InvalidOperationException(
                    "This invitation is no longer pending.");
            }

            //
            if (invitation.ExpiresAtUtc <= DateTime.UtcNow)
            {
                invitation.Status = InvitationStatus.Expired;

                await invitationRepository.SaveChangesAsync(cancellationToken);

                throw new InvalidOperationException(
                    "This invitation has expired.");
            }

            //hardcoded user context change later to get the user id from the token

            var userId = currentUserContext.UserId;
            var user = await userRepository.GetByIdAsync(
                userId,
                cancellationToken);


            if (user == null)
            {
                throw new InvalidOperationException(
                    "User account not found.");
            }

            //signed -in user's email matches the invitation email.
            if (!string.Equals(
                user.Email,
                invitation.Email,
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Signed-in user's email: {0}", user.Email);
                Console.WriteLine("Invitation email: {0}", invitation.Email);

                throw new UnauthorizedAccessException(
                    "This invitation belongs to a different email address.");
            }

            //check whether the emp is already a member

            //A user might receive another invitation or
            //try to accept the same invitation more than once.
            //This check prevents creating a duplicate membership.
            var existingMembership =
                await membershipRepository.GetMembershipAsync(
                    invitation.CompanyId,
                    userId,
                    cancellationToken);

            if (existingMembership != null)
            {
                throw new InvalidOperationException(
                    "You are already a member of this company.");
            }


            var membership = new CompanyMembership
            {
                Id = Guid.NewGuid(),
                CompanyId = invitation.CompanyId,
                UserId = userId,
                RoleId = invitation.RoleId,
                Status  = MembershipStatus.Active,
                JoinedAtUtc = DateTime.UtcNow
            };
            await membershipRepository.AddMembershipAsync(
                membership,
                cancellationToken);

            invitation.Status = InvitationStatus.Accepted;
            invitation.AcceptedAtUtc = DateTime.UtcNow;

            //save both changes together
            //Both repositories use the same scoped AppDbContext.
            await invitationRepository.SaveChangesAsync(cancellationToken);

            return new AcceptInvitationResponse
            {
                InvitationId = invitation.Id,
                CompanyId = invitation.CompanyId,
                UserId = userId,
                RoleId = invitation.RoleId,
                AcceptedAtUtc = invitation.AcceptedAtUtc.Value
            };

        }
    }
}
