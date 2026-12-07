using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MyLeads.Identity.Infrastructure.Persistence.Configuration
{
    public class EmployeeSeatConfig : IEntityTypeConfiguration<EmployeeSeat>
    {
        public void Configure(EntityTypeBuilder<EmployeeSeat> builder)
        {
            //one employee cannot occupy multiple seats.
            //A seat can only be assigned to a user who has a membership in the same company.

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status)
                .HasMaxLength(30)
                .IsRequired();

            // A user can occupy only one seat.
            // Multiple available seats can have AssignedUserId = null.
            builder.HasIndex(x => x.AssignedUserId)
                .IsUnique()
                .HasFilter("[AssignedUserId] IS NOT NULL");

            // Assigned user must exist.
            builder.HasOne(x => x.AssignedUser)
                .WithMany()
                .HasForeignKey(x => x.AssignedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Assigned user must also be a member of this company.
            builder.HasOne<CompanyMembership>()
                .WithMany()
                .HasForeignKey(x => new
                {
                    x.CompanyId,
                    x.AssignedUserId
                })
                .HasPrincipalKey(x => new
                {
                    x.CompanyId,
                    x.UserId
                })
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30);
        }
    }
}
