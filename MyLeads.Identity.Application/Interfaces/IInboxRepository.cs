using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IInboxRepository
    {
       
        Task<bool> TryClaimAsync(InboxMessage message);
        Task MarkAsProcessedAsync(Guid eventId);
        Task<InboxMessage?> GetByEventIdAsync(Guid eventId);
        Task IncrementRetryCountAsync(Guid eventId);
        Task MarkAsFailedAsync(Guid eventId);

        //Task<bool> ExistsAsync(Guid eventId);

        //Task AddAsync(InboxMessage message);

        //Task SaveChangesAsync();
    }
}
