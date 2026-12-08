using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Events;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Domain.Enums;
using System;
using System.Security.Cryptography;
using System.Text;

namespace MyLeads.Identity.Application.Features.Invitation.Commands
{
    public class CreateInvitation(
        IInvitationRepository invitationRepository,
        ICurrentUserContext currentUserContext,
        IRoleRepository roleRepository,
        IEventPublisher eventPublisher,
        IMembershipRepository membershipRepository,
        IOutboxRepository outboxRepository)
    {
        public async Task<CreateInvitationResponse> ExecuteAsync(
            CreateInvitationRequest request,
            CancellationToken cancellationToken = default)
        {

            var companyId = currentUserContext.CompanyId;
            var invitedByUserId = currentUserContext.UserId;
            var membership = await membershipRepository.GetMembershipWithPermissionsAsync(
                companyId,
                invitedByUserId,
                cancellationToken);

            //test

            //Console.WriteLine($"Membership RoleId: {membership?.RoleId}");

            //Console.WriteLine(
            //    $"Loaded permissions count: {membership?.Role?.RolePermissions.Count}");

            //foreach (var rp in membership?.Role?.RolePermissions ?? [])
            //{
            //    Console.WriteLine($"Permission: {rp.Permission?.Name}");
            //}


            //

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
                    "You do not have permission to invite users.");
            }

            var role = await roleRepository.GetByIdAsync(
                companyId,
                request.RoleId,
                cancellationToken);

            //Console.WriteLine("Company ID: {0}", companyId);
            //Console.WriteLine("Role ID: {0}", request.RoleId);

            if (role == null)
            {
                throw new InvalidOperationException(
                    "The selected role does not exist in this company.");
            }

            var existingInvitation =
                await invitationRepository.GetPendingByCompanyAndEmailAsync(
                    companyId,
                    request.Email,
                    cancellationToken);

            if (existingInvitation != null)
            {
                throw new InvalidOperationException(
                    "A pending invitation already exists for this email.");
            }

            var tokenBytes = RandomNumberGenerator.GetBytes(32);

            var invitationToken = Convert.ToBase64String(tokenBytes);

            //Console.WriteLine($"Invitation token: {invitationToken}");

            var tokenHash = Convert.ToHexString(
                SHA256.HashData(tokenBytes));

            var invitation = new MyLeads.Identity.Domain.Entities.Invitation
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Email = request.Email,
                RoleId = request.RoleId,
                InvitedByUserId = invitedByUserId,
                TokenHash = tokenHash,
                Status = InvitationStatus.Pending,
                CreatedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7)
            };

            await invitationRepository.AddAsync(
                invitation,
                cancellationToken);

            //If the database save succeeds but RabbitMQ publishing fails,
            //the invitation remains saved without an event


            //later with the Outbox pattern.

            var invitationEvent = new EmployeeInvitedEvent
            {
                InvitationId = invitation.Id,
                CompanyId = invitation.CompanyId,
                Email = invitation.Email,
                InvitationToken = invitationToken,
                ExpiresAtUtc = invitation.ExpiresAtUtc
            };

            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = nameof(EmployeeInvitedEvent),
                Payload = System.Text.Json.JsonSerializer.Serialize(invitationEvent),
                CreatedAtUtc = DateTime.UtcNow
            };

            await outboxRepository.AddAsync(
                outboxMessage,
                cancellationToken);

            await invitationRepository.SaveChangesAsync(
                cancellationToken);

            //remove immediat for now, we will process the outbox messages in a background service

            //await eventPublisher.PublishAsync(
            //    invitationEvent,
            //    cancellationToken);

            return new CreateInvitationResponse
            {
                InvitationId = invitation.Id,
                Email = invitation.Email,
                ExpiresAtUtc = invitation.ExpiresAtUtc
            };
        }
    }
}
