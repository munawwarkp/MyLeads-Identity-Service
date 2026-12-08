using Microsoft.EntityFrameworkCore;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Repositories
{
    public class OutboxRepository(AppDbContext context):IOutboxRepository
    {
        public async Task AddAsync(
          OutboxMessage message,
          CancellationToken cancellationToken = default)
        {
            await context.OutboxMessages.AddAsync(
                message,
                cancellationToken);
        }


        public async Task<List<OutboxMessage>> GetPendingMessagesAsync(
            int batchSize,
            CancellationToken cancellationToken = default)
        {
            return await context.OutboxMessages
                .Where(x => x.ProcessedAtUtc == null &&
                    x.FailedAtUtc == null &&
                    (x.NextAttemptAtUtc == null ||
                    x.NextAttemptAtUtc <= DateTime.UtcNow))
                .OrderBy(x => x.CreatedAtUtc)
                .Take(batchSize)
                .ToListAsync(cancellationToken);
        }

        public async Task<OutboxMessage?> GetByIdAsync(
            Guid messageId,
            CancellationToken cancellationToken = default)
        {
            return await context.OutboxMessages
                .FirstOrDefaultAsync(
                    x => x.Id == messageId,
                    cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
