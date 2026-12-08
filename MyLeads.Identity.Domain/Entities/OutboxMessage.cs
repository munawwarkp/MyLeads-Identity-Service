using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Entities
{
    public class OutboxMessage
    {
        public Guid Id { get; set; }

        public string EventType { get; set; } = string.Empty;

        public string Payload { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        //when RabbitMQ publishing succeeded
        public DateTime? ProcessedAtUtc { get; set; }

        //store the last publishing error message, if any
        public string? Error { get; set; }
        public int RetryCount { get; set; }
        public DateTime? NextAttemptAtUtc { get; set; }
        public DateTime? FailedAtUtc { get; set; }

    }
}
