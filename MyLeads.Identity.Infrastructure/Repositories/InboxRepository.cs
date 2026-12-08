using Microsoft.EntityFrameworkCore;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Repositories
{
    public class InboxRepository(
        AppDbContext context): IInboxRepository
    {
        public async Task<bool> ExistsAsync(Guid eventId)
        {
            return await context.InboxMessages
                .AnyAsync(x => x.EventId == eventId);
        }

        public async Task AddAsync(InboxMessage message)
        {
            await context.InboxMessages.AddAsync(message);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
