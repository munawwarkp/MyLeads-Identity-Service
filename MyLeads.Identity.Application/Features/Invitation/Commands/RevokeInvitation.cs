using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Features.Invitation.Commands
{
    public class RevokeInvitation(
        IInvitationRepository invitationRepository,
        ICurrentUserContext currentUserContext,
        IMembershipRepository membershipRepository)
    {
        public async Task ExecuteAsync(
          Guid invitationId,
          CancellationToken cancellationToken = default)
        {
            var companyId = currentUserContext.CompanyId;
            var userId = currentUserContext.UserId;


            var membership = await membershipRepository.GetMembershipWithPermissionsAsync(
                companyId,
                userId,
                cancellationToken);

            if (membership == null ||
                membership.Status != MembershipStatus.Active)
            {
                throw new UnauthorizedAccessException(
                    "You do not have an active membership in this company.");
            }

            var hasInvitePermission = membership.Role.RolePermissions
                .Any(rp => rp.Permission.Name == "Users.Invite");

            if (!hasInvitePermission)
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to revoke invitations.");
            }

            var invitation = await invitationRepository.GetByIdAsync(
                invitationId,
                cancellationToken);

            if (invitation == null || invitation.CompanyId != companyId)
            {
                throw new KeyNotFoundException("Invitation not found.");
            }

            if (invitation.Status != InvitationStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Only pending invitations can be revoked.");
            }

            invitation.Status = InvitationStatus.Revoked;

            await invitationRepository.SaveChangesAsync(cancellationToken);


        }
    }
}
