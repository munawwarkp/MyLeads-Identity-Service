using MyLeads.Identity.Application.Interfaces;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MyLeads.Identity.Infrastructure.Messaging
{
    public class RabbitMQEventPublisher(
        RabbitMQConnectionFactory rabbitMQConnectionFactory) : IEventPublisher
    {
        public async Task PublishAsync<T>(
            T message, 
            CancellationToken cancellationToken = default)
        {
            await using var connection = 
                await rabbitMQConnectionFactory.CreateConnectionAsync(cancellationToken);

            await using var channel = 
                await connection.CreateChannelAsync(cancellationToken: cancellationToken);

            await channel.ExchangeDeclareAsync(
                exchange: "identity_events",
                type: ExchangeType.Direct,
                durable: true,
                cancellationToken: cancellationToken);

            var eventName = typeof(T).Name;

            var body = Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(message));

            await channel.BasicPublishAsync(
                exchange: "identity_events",
                routingKey: eventName,
                body: body,
                cancellationToken: cancellationToken);
        }
    }
}
