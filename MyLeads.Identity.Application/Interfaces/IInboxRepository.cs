using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IInboxRepository
    {
        Task<bool> ExistsAsync(Guid eventId);

        Task AddAsync(InboxMessage message);

        Task SaveChangesAsync();
    }
}
