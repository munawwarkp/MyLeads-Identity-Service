using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IEventPublisher
    {
        Task PublishAsync<T>(
            T message,
            CancellationToken cancellationToken = default);
    }
}
