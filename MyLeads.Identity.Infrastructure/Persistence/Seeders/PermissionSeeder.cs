using Microsoft.EntityFrameworkCore;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Persistence.Seeders
{
    public static class PermissionSeeder
    {
        public static async Task SeedAsync(
            AppDbContext context,
            CancellationToken cancellationToken = default)
        {
            var permissions = new List<Permission>
            {
                 // Leads
                new Permission { Name = "Leads.View", Module = "Leads", Action= "View", Description = "Allow viewing leads" },
                new Permission { Name = "Leads.Create", Module = "Leads", Action= "Create", Description = "Allow creating leads" },
                new Permission { Name = "Leads.Update", Module = "Leads", Action= "Update", Description = "Allow updating leads" },
                new Permission { Name = "Leads.Delete", Module = "Leads", Action= "Delete", Description = "Allow deleting leads" },

                // Deals
                new Permission { Name = "Deals.View", Module = "Deals", Action= "View", Description = "Allow viewing deals" },
                new Permission { Name = "Deals.Create", Module = "Deals", Action= "Create", Description = "Allow creating deals" },
                new Permission { Name = "Deals.Update", Module = "Deals", Action= "Update", Description = "Allow updating deals" },
                new Permission { Name = "Deals.Delete", Module = "Deals", Action= "Delete", Description = "Allow deleting deals" },

                // Activities
                new Permission { Name = "Activities.View", Module = "Activities", Action= "View", Description = "Allow viewing activities" },
                new Permission { Name = "Activities.Create", Module = "Activities", Action= "Create", Description = "Allow creating activities" },
                new Permission { Name = "Activities.Update", Module = "Activities", Action= "Update", Description = "Allow updating activities" },
                new Permission { Name = "Activities.Delete", Module = "Activities", Action= "Delete", Description = "Allow deleting activities" },

                // Contacts
                new Permission { Name = "Contacts.View", Module = "Contacts", Action= "View", Description = "Allow viewing contacts" },
                new Permission { Name = "Contacts.Create", Module = "Contacts", Action= "Create", Description = "Allow creating contacts" },
                new Permission { Name = "Contacts.Update", Module = "Contacts", Action= "Update", Description = "Allow updating contacts" },
                new Permission { Name = "Contacts.Delete", Module = "Contacts", Action= "Delete", Description = "Allow deleting contacts" },

                // Roles
                new Permission { Name = "Roles.View", Module = "Roles", Action= "View", Description = "Allow viewing roles" },
                new Permission { Name = "Roles.Create", Module = "Roles", Action= "Create", Description = "Allow creating roles" },
                new Permission { Name = "Roles.Update", Module = "Roles", Action= "Update", Description = "Allow updating roles" },
                new Permission { Name = "Roles.Delete", Module = "Roles", Action= "Delete", Description = "Allow deleting roles" },

                // Users
                new Permission { Name = "Users.View", Module = "Users", Action= "View", Description = "Allow viewing users" },
                new Permission { Name = "Users.Invite", Module = "Users", Action= "Invite", Description = "Allow inviting users" },
                new Permission { Name = "Users.Update", Module = "Users", Action= "Update", Description = "Allow updating users" },
                new Permission { Name = "Users.Deactivate", Module = "Users", Action= "Deactivate", Description = "Allow deactivating users" },

                // Companies
                new Permission { Name = "Companies.View", Module = "Companies", Action= "View", Description = "Allow viewing companies" },
                new Permission { Name = "Companies.Update", Module = "Companies", Action= "Update", Description = "Allow updating companies" },

                // Dashboards
                new Permission { Name = "Dashboards.View", Module = "Dashboards", Action= "View", Description = "Allow viewing dashboards" },

                // Reports
                new Permission { Name = "Reports.View", Module = "Reports", Action= "View", Description = "Allow viewing reports" },
                new Permission { Name = "Reports.Export", Module = "Reports", Action= "Export", Description = "Allow exporting reports" }
            };

            // Get existing permission names
            var existingNames = await context.Permissions
                .Select(x => x.Name)
                .ToListAsync(cancellationToken);

            var existingSet = new HashSet<string>(
                existingNames,
                StringComparer.OrdinalIgnoreCase);

            // Only select permissions that don't exist
            var newPermissions = permissions
                .Where(x => !existingSet.Contains(x.Name))
                .Select(x => new Permission
                {
                    Id = Guid.NewGuid(),
                    Name = x.Name,
                    Module = x.Module,
                    Action = x.Action
                })
                .ToList();

            if (newPermissions.Count == 0)
                return;

            await context.Permissions.AddRangeAsync(
                newPermissions,
                cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
        }

    }
}
