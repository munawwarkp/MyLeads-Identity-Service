using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Persistence.Configuration
{
    public class CompanyMembershipConfig : IEntityTypeConfiguration<CompanyMembership>
    {
        public void Configure(EntityTypeBuilder<CompanyMembership> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status).IsRequired();

            // One user can belong to only one company.
            //builder.HasIndex(x => x.UserId)
            //    .IsUnique();

            // Required as the principal key for EmployeeSeat's
            // composite foreign key.
            builder.HasAlternateKey(x => new
            {
                x.CompanyId,
                x.UserId
            });

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // A membership can only use a role from the same company.
            builder.HasOne(x => x.Role)
                .WithMany(x => x.Memberships)
                .HasForeignKey(x => new
                {
                    x.CompanyId,
                    x.RoleId
                })
                .HasPrincipalKey(x => new
                {
                    x.CompanyId,
                    x.Id
                })
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30);


        }
    }
}
