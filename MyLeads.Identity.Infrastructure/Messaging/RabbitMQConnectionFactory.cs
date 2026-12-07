using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Messaging
{
    public class RabbitMQConnectionFactory
    {
        private readonly RabbitMQOption _options;

        public RabbitMQConnectionFactory(IOptions<RabbitMQOption> options)
        {
            _options = options.Value;
        }

        public async Task<IConnection> CreateConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            var factory = new ConnectionFactory
            {
                HostName = _options.Host,
                Port = _options.Port,
                UserName = _options.UserName,
                Password = _options.Password
            };

            return await factory.CreateConnectionAsync(cancellationToken);

        }
    }
}
