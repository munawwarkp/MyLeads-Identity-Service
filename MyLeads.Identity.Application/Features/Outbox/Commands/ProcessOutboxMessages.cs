using MyLeads.Identity.Application.Events;
using MyLeads.Identity.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MyLeads.Identity.Application.Features.Outbox.Commands
{
    public class ProcessOutboxMessages(
        IOutboxRepository outboxRepository,
        IEventPublisher eventPublisher,
        MarkOutboxMessageAsProcessed markOutboxMessageAsProcessed)
    {
        private const int MaxRetryCount = 5;
        public async Task ExecuteAsync(
            CancellationToken cancellationToken = default)
        {
            var messages = await outboxRepository.GetPendingMessagesAsync(
               20,
               cancellationToken);

            foreach(var message in messages)
            {
                try
                {
                    if (message.EventType != nameof(EmployeeInvitedEvent))
                    {
                        throw new InvalidOperationException(
                            $"Unsupported event type: {message.EventType}");
                    }

                    var invitationEvent =
                    JsonSerializer.Deserialize<EmployeeInvitedEvent>(
                        message.Payload);

                    if (invitationEvent == null)
                    {
                        throw new InvalidOperationException(
                            "Could not deserialize EmployeeInvitedEvent.");
                    }

                    await eventPublisher.PublishAsync(
                       invitationEvent,
                       cancellationToken);

                    await markOutboxMessageAsProcessed.ExecuteAsync(
                       message.Id,
                       cancellationToken);

                }
                catch (Exception ex)
                {
                    message.RetryCount++;
                    message.Error = ex.Message;

                    if(message.RetryCount >= MaxRetryCount)
                    {
                        message.FailedAtUtc = DateTime.UtcNow;
                        message.NextAttemptAtUtc = null;
                    }
                    else
                    {
                        var delaySeconds = 5 * Math.Pow(
                             2,
                             message.RetryCount - 1);

                        message.NextAttemptAtUtc = DateTime.UtcNow.AddSeconds(
                            delaySeconds);
                    }

                    await outboxRepository.SaveChangesAsync(
                        cancellationToken);
                }
            }
        }
    }
}
