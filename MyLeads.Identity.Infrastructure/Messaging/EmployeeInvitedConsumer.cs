using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyLeads.Identity.Application.Events;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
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

                using var scope = serviceScopeFactory.CreateScope();

                var emailSender = scope.ServiceProvider
                        .GetRequiredService<IEmailSender>();

                var inboxRepository = scope.ServiceProvider
                        .GetRequiredService<IInboxRepository>();


                var alreadyProcessed = await inboxRepository
                    .ExistsAsync(invitationEvent.EventId);

                if (alreadyProcessed)
                {
                    //Console.WriteLine(
                    //    $"Duplicate event detected: {invitationEvent.EventId}");

                    logger.LogWarning(
                        "Duplicate event detected: {EventId}",
                        invitationEvent.EventId);

                    await _channel.BasicAckAsync(
                        eventArgs.DeliveryTag,
                        multiple: false,
                        cancellationToken: stoppingToken);

                    return;
                }

                logger.LogInformation(
                    "Invitation received for: {Email}",
                    invitationEvent.Email);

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

                await emailSender.SendEmailAsync(
                    invitationEvent.Email,
                    subject,
                    body,
                    stoppingToken);

                //temp failure simulation
                //Console.WriteLine("SIMULATED FAILURE: Before RabbitMQ ACK.");

                //throw new Exception("Simulated failure before RabbitMQ ACK.");


                await inboxRepository.AddAsync(new InboxMessage
                {
                    Id = Guid.NewGuid(),
                    EventId = invitationEvent.EventId,
                    EventType = nameof(EmployeeInvitedEvent),
                    ProcessedAtUtc = DateTime.UtcNow
                });

                await inboxRepository.SaveChangesAsync();

                // TEMPORARY FAILURE SIMULATION
                //throw new Exception("Simulated failure after Inbox save");

                await _channel.BasicAckAsync(
                   eventArgs.DeliveryTag,
                   multiple: false,
                   cancellationToken: stoppingToken);
            };

            

            await _channel.BasicConsumeAsync(
                queue: "employee_invited_queue",
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);

        }
    }
}
