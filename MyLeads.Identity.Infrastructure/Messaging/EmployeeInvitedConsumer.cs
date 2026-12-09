using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyLeads.Identity.Application.Events;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Domain.Enums;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MyLeads.Identity.Infrastructure.Messaging
{
    public class EmployeeInvitedConsumer(
        RabbitMQConnectionFactory connectionFactory,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<EmployeeInvitedConsumer> logger) : BackgroundService
    {
        private IConnection? _connection;
        private IChannel? _channel;
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _connection = await connectionFactory.CreateConnectionAsync(stoppingToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

            await _channel.ExchangeDeclareAsync(
                exchange: "identity_events",
                type: ExchangeType.Direct,
                durable: true,
                cancellationToken: stoppingToken);

            await _channel.QueueDeclareAsync(
                queue: "employee_invited_queue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: stoppingToken);

            var eventName = typeof(EmployeeInvitedEvent).Name;

            await _channel.QueueBindAsync(
                queue: "employee_invited_queue",
                exchange: "identity_events",
                routingKey: eventName,
                cancellationToken: stoppingToken);


            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (_, eventArgs) =>
            {
                try
                {
                    //deserialize message
                    var messageBody = eventArgs.Body.ToArray();
                    var message = Encoding.UTF8.GetString(messageBody);

                    //Console.WriteLine($"Received message: {message}");

                    var invitationEvent =
                        JsonSerializer.Deserialize<EmployeeInvitedEvent>(message);

                    if (invitationEvent == null)
                    {
                        throw new InvalidOperationException(
                            "Invalid EmployeeInvited event.");
                    }

                    //create dependancy scope
                    using var scope = serviceScopeFactory.CreateScope();

                    var emailSender = scope.ServiceProvider
                       .GetRequiredService<IEmailSender>();

                    var inboxRepository = scope.ServiceProvider
                       .GetRequiredService<IInboxRepository>();

                    //claim inbox record
                    var inboxMessage = new InboxMessage
                    {
                        Id = Guid.NewGuid(),
                        EventId = invitationEvent.EventId,
                        EventType = nameof(EmployeeInvitedEvent),
                        Status = InboxProcessingStatus.Processing,
                        ProcessedAtUtc = null
                    };

                    var claimed = await inboxRepository.TryClaimAsync(inboxMessage);

                    if (!claimed)
                    {
                        while (!claimed)
                        {
                            var existingMessage = await inboxRepository
                                .GetByEventIdAsync(invitationEvent.EventId);

                            if (existingMessage is null)
                            {
                                throw new InvalidOperationException(
                                    $"Inbox record not found: {invitationEvent.EventId}");
                            }

                            if (existingMessage.Status == InboxProcessingStatus.Processed ||
                                    existingMessage.Status == InboxProcessingStatus.Failed)
                            {

                                logger.LogWarning(
                                     "Event is already in a terminal state: {EventId}, Status: {Status}",
                                     invitationEvent.EventId,
                                     existingMessage.Status);

                                await _channel.BasicAckAsync(
                                    eventArgs.DeliveryTag,
                                    multiple: false,
                                    cancellationToken: stoppingToken);

                                return;
                            }

                            // Another consumer currently owns the claim.
                            // Another consumer currently owns the claim.
                            if (existingMessage.LockedUntilUtc is DateTime lockedUntil
                                && lockedUntil > DateTime.UtcNow)
                            {
                                await Task.Delay(
                                    TimeSpan.FromSeconds(2),
                                    stoppingToken);
                            }

                            // Try to claim again.
                            claimed = await inboxRepository.TryClaimAsync(inboxMessage);
                        }
                    }

                    logger.LogInformation(
                       "Invitation received for: {Email}",
                       invitationEvent.Email);


                    //premaper invitation eamil
                    var subject = "You're invited to join MyLeads CRM";

                    var invitationLink =
                        $"https://localhost:5173/accept-invitation?token={invitationEvent.InvitationToken}";

                    var body = $"""
                    <h2>You've been invited!</h2>

                    <p>You have been invited to join a company on MyLeads CRM.</p>

                    <p>Click the link below to accept your invitation:</p>

                    <a href="{invitationLink}">Accept Invitation</a>

                    <p>This invitation expires on:
                       {invitationEvent.ExpiresAtUtc:dd MMM yyyy HH:mm} UTC</p>
                    """;


                    //inner try catch
                    try
                    {
                        //throw new Exception("Simulated failure before RabbitMQ ACK.");

                        await emailSender.SendEmailAsync(
                           invitationEvent.Email,
                           subject,
                           body,
                           stoppingToken);


                        await inboxRepository.MarkAsProcessedAsync(
                            invitationEvent.EventId);

                    }
                    catch (Exception ex)
                    {
                        logger.LogError(
                             ex,
                             "Failed to process invitation event: {EventId}",
                             invitationEvent.EventId);


                        await inboxRepository.IncrementRetryCountAsync(
                            invitationEvent.EventId);

                        var existingMessage = await inboxRepository
                            .GetByEventIdAsync(invitationEvent.EventId);

                        if (existingMessage is null)
                        {
                            throw new InvalidOperationException(
                                $"Inbox record not found: {invitationEvent.EventId}");
                        }

                        const int maxRetries = 3;

                        if (existingMessage!.RetryCount >= maxRetries)
                        {
                            await inboxRepository.MarkAsFailedAsync(
                                 invitationEvent.EventId);

                            logger.LogError(
                                "Event reached maximum retry count and marked as Failed: {EventId}",
                                invitationEvent.EventId);


                            await _channel.BasicAckAsync(
                               eventArgs.DeliveryTag,
                               multiple: false,
                               cancellationToken: stoppingToken);

                            return;
                        }

                        await _channel.BasicNackAsync(
                            eventArgs.DeliveryTag,
                            multiple: false,
                            requeue: true,
                            cancellationToken: stoppingToken);

                        return;
                    }

                    //success ack
                    await _channel.BasicAckAsync(
                       eventArgs.DeliveryTag,
                       multiple: false,
                       cancellationToken: stoppingToken);

                }
                catch (Exception ex)
                {

                    logger.LogError(
                        ex,
                        "Unexpected error while handling EmployeeInvited event.");

                    try
                    {
                        if (_channel?.IsOpen == true)
                        {
                            await _channel.BasicNackAsync(
                                eventArgs.DeliveryTag,
                                multiple: false,
                                requeue: true,
                                cancellationToken: stoppingToken);
                        }
                    }
                    catch (Exception nackException)
                    {
                        logger.LogError(
                            nackException,
                            "Failed to NACK EmployeeInvitedEvent.");
                    }
                }

            };

            // Register the consumer with RabbitMQ
            await _channel.BasicConsumeAsync(
                queue: "employee_invited_queue",
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            // Keep the BackgroundService running
            await Task.Delay(Timeout.Infinite, stoppingToken);

        }

        public override async Task StopAsync(
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Stopping EmployeeInvitedConsumer...");

            await base.StopAsync(cancellationToken);

            if (_channel is not null)
            {
                await _channel.DisposeAsync();
                logger.LogInformation("RabbitMQ channel disposed.");
            }

            if (_connection is not null)
            {
                await _connection.DisposeAsync();
                logger.LogInformation("RabbitMQ connection disposed.");
            }
        }
    }
}
