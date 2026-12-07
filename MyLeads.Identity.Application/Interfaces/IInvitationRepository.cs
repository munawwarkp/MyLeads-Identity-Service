using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IInvitationRepository
    {
        Task AddAsync(
            Invitation invitation,
            CancellationToken cancellationToken = default);

        Task<Invitation?> GetByIdAsync(
            Guid invitationId,
            CancellationToken cancellationToken = default);

        //When an employee clicks the invitation link,
        //the API receives the original token.It hashes that token and searches the database using TokenHash
        Task<Invitation?> GetByTokenHashAsync(
            string tokenHash,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task<Invitation?> GetPendingByCompanyAndEmailAsync(
            Guid companyId,
            string email,
            CancellationToken cancellationToken = default);
    }
}
