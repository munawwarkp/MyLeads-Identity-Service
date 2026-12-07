using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Persistence.Configuration
{
    public class RoleConfig : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            //unique index prevent 2 same role creation in the same company
            //A company cannot have two roles with the same name.
            builder.HasIndex(x => new
            {
                x.CompanyId,
                x.Name
            }).IsUnique();

            // Supports the composite FK from CompanyMembership.
            builder.HasAlternateKey(x => new
            {
                x.CompanyId,
                x.Id
            });
        }
    }
}
