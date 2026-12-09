using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Entities
{
    public class InboxMessage
    {
        public Guid Id { get; set; }

        public Guid EventId { get; set; }

        public string EventType { get; set; } = string.Empty;
        public InboxProcessingStatus Status { get; set; } 
            = InboxProcessingStatus.Processing;
        //When the consumer completed processing
        public DateTime ? ProcessedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime?  LockedUntilUtc { get; set; }
        public int RetryCount { get; set; } = 0;
    }
}
