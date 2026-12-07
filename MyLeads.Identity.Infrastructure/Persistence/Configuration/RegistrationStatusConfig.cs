using Microsoft.EntityFrameworkCore;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Persistence.Configuration
{
    public class RegistrationStatusConfig : IEntityTypeConfiguration<RegistrationAttempt>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<RegistrationAttempt> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.IdempotencyKey)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(x => x.IdempotencyKey)
                .IsUnique();

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(x => x.Type)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();
        }
    }
}
