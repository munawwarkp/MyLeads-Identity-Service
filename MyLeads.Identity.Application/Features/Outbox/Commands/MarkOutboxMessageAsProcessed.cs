using MyLeads.Identity.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Features.Outbox.Commands
{
    public class MarkOutboxMessageAsProcessed(
        IOutboxRepository outboxRepository)
    {
        public async Task ExecuteAsync(
           Guid messageId,
           CancellationToken cancellationToken = default)
        {
            var message = await outboxRepository.GetByIdAsync(
             messageId,
             cancellationToken);

            if (message == null)
            {
                throw new KeyNotFoundException(
                    "Outbox message not found.");
            }

            message.ProcessedAtUtc = DateTime.UtcNow;
            message.Error = null;

            await outboxRepository.SaveChangesAsync(cancellationToken);

        }
    }
}
