using MyLeads.Identity.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Persistence.Seeders
{
    public class DefaultRoleInitializer(AppDbContext context) : IDefaultRoleInitializer
    {
        public async Task InitializeAsync(
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            //throw new Exception("Simulated failure during role initialization.");

            await DefaultRoleSeeder.SeedAsync(
                context,
                companyId,
                cancellationToken);
        }
    }
}
