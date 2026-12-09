using Microsoft.Data.SqlClient;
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
    public class InboxRepository(
        AppDbContext context): IInboxRepository
    {

        public async Task<bool> TryClaimAsync(InboxMessage message)
        {
            await using var transaction =
               await context.Database.BeginTransactionAsync(
                   System.Data.IsolationLevel.Serializable);

            var now = DateTime.UtcNow;
            var leaseExpiry = now.AddMinutes(2);

            var existingMessage = await context.InboxMessages
                .SingleOrDefaultAsync(x => x.EventId == message.EventId);

            // Case 1: Event does not exist.
            if (existingMessage is null)
            {
                message.Status = InboxProcessingStatus.Processing;
                message.LockedUntilUtc = leaseExpiry;
                message.ProcessedAtUtc = null;

                await context.InboxMessages.AddAsync(message);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }

            // Case 2: Event has already been processed.
            if (existingMessage.Status == InboxProcessingStatus.Processed ||
                    existingMessage.Status == InboxProcessingStatus.Failed)
            {
                await transaction.CommitAsync();
                return false;
            }


            // Case 3: Another consumer still owns a valid lease.
            if (existingMessage.LockedUntilUtc > now)
            {
                await transaction.CommitAsync();
                return false;
            }

            // Case 4: Previous lease expired. Reclaim the event.
            existingMessage.Status = InboxProcessingStatus.Processing;
            existingMessage.LockedUntilUtc = leaseExpiry;
            existingMessage.ProcessedAtUtc = null;

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }


        public async Task MarkAsProcessedAsync(Guid eventId)
        {
            var inboxMessage = await context.InboxMessages
                .SingleOrDefaultAsync(x => x.EventId == eventId);

            if (inboxMessage is null)
            {
                throw new InvalidOperationException(
                    $"Inbox message not found for EventId: {eventId}");
            }

            inboxMessage.Status =
                MyLeads.Identity.Domain.Enums.InboxProcessingStatus.Processed;

            inboxMessage.ProcessedAtUtc = DateTime.UtcNow;
            inboxMessage.LockedUntilUtc = null;


            await context.SaveChangesAsync();
        }

        public async Task<InboxMessage?> GetByEventIdAsync(Guid eventId)
        {
            return await context.InboxMessages
                .FirstOrDefaultAsync(x => x.EventId == eventId);
        }


        public async Task IncrementRetryCountAsync(Guid eventId)
        {
            var inboxMessage = await context.InboxMessages
                .SingleOrDefaultAsync(x => x.EventId == eventId);

            if (inboxMessage is null)
            {
                throw new InvalidOperationException(
                    $"Inbox message not found: {eventId}");
            }

            inboxMessage.RetryCount++;

            await context.SaveChangesAsync();
        }

        public async Task MarkAsFailedAsync(Guid eventId)
        {
            var inboxMessage = await context.InboxMessages
                .SingleOrDefaultAsync(x => x.EventId == eventId);

            if (inboxMessage is null)
            {
                throw new InvalidOperationException(
                    $"Inbox message not found: {eventId}");
            }

            inboxMessage.Status = InboxProcessingStatus.Failed;
            inboxMessage.LockedUntilUtc = null;

            await context.SaveChangesAsync();
        }


        //public async Task<bool> ExistsAsync(Guid eventId)
        //{
        //    return await context.InboxMessages
        //        .AnyAsync(x => x.EventId == eventId);
        //}

        //public async Task AddAsync(InboxMessage message)
        //{
        //    await context.InboxMessages.AddAsync(message);
        //}

        //public async Task SaveChangesAsync()
        //{
        //    await context.SaveChangesAsync();
        //}
    }
}
