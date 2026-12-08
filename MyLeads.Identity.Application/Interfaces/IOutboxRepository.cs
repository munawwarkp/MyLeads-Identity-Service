using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IOutboxRepository
    {
        Task AddAsync(
           OutboxMessage message,
           CancellationToken cancellationToken = default);

        Task<List<OutboxMessage>> GetPendingMessagesAsync(
           int batchSize,
           CancellationToken cancellationToken = default);

        Task<OutboxMessage?> GetByIdAsync(
            Guid messageId,
            CancellationToken cancellationToken = default);

        public Task SaveChangesAsync(
           CancellationToken cancellationToken = default);

    }
}
