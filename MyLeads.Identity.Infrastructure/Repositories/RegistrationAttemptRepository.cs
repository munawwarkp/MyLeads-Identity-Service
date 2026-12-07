using Microsoft.EntityFrameworkCore;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Repositories
{
    public class RegistrationAttemptRepository(AppDbContext context) : IRegistrationAttemptRepository
    {
        public async Task AddAsync(RegistrationAttempt attempt, CancellationToken cancellationToken = default)
        {
            await context.RegistrationAttempts.AddAsync(
               attempt,
               cancellationToken);
        }

        public async Task<RegistrationAttempt?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
        {
            return await context.RegistrationAttempts
                .FirstOrDefaultAsync(
                    x => x.IdempotencyKey == idempotencyKey,
                    cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
