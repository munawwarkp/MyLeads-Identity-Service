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
    public class InvitationRepository(
        AppDbContext context) : IInvitationRepository
    {
        public async Task AddAsync(Invitation invitation, CancellationToken cancellationToken = default)
        {
            await context.Invitations.AddAsync(invitation, cancellationToken);
        }

        public async Task<Invitation?> GetByIdAsync(Guid invitationId, CancellationToken cancellationToken = default)
        {
           return await context.Invitations
                .FirstOrDefaultAsync(
                    x => x.Id == invitationId,
                    cancellationToken);
        }

        public async Task<Invitation?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        {
           return await context.Invitations.
                FirstOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                    cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<Invitation?> GetPendingByCompanyAndEmailAsync(
     Guid companyId,
     string email,
     CancellationToken cancellationToken = default)
        {
            return await context.Invitations
                .FirstOrDefaultAsync(
                    x => x.CompanyId == companyId
                         && x.Email == email
                         && x.Status == InvitationStatus.Pending,
                    cancellationToken);
        }
    }
}
