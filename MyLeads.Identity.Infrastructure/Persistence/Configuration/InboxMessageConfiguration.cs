using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Persistence.Configuration
{
    public class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
    {
        public void Configure(EntityTypeBuilder<InboxMessage> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.EventId)
                .IsUnique();

            builder.Property(x => x.EventType)
                .IsRequired();

            builder.Property(x => x.ProcessedAtUtc)
              .IsRequired(false);

            builder.Property(x => x.Status)
            .HasConversion<string>()
            .IsRequired();
        }
    }
}
