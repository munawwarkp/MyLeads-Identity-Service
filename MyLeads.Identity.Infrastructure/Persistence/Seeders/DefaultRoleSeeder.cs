using Microsoft.EntityFrameworkCore;
using MyLeads.Identity.Domain.Entities;


namespace MyLeads.Identity.Infrastructure.Persistence.Seeders
{
    public static class DefaultRoleSeeder
    {
        public static async Task SeedAsync(
            AppDbContext context,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Company ID cannot be empty.",
                    nameof(companyId));
            }

            await using var transaction = 
                await context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
               
                // 1. Get all available permissions
                var permissions = await context.Permissions
                    .ToListAsync(cancellationToken);

                if (permissions.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Permissions have not been seeded.");
                }

                // 2. Get or create Owner role
                var ownerRole = await context.Roles
                    .FirstOrDefaultAsync(
                        x => x.CompanyId == companyId &&
                             x.Name == "Owner",
                        cancellationToken);

                if (ownerRole == null)
                {
                    ownerRole = new Role
                    {
                        Id = Guid.NewGuid(),
                        CompanyId = companyId,
                        Name = "Owner",
                        IsSystemRole = true
                    };

                    context.Roles.Add(ownerRole);
                }

                // 3. Get or create User role
                var userRole = await context.Roles
                    .FirstOrDefaultAsync(
                        x => x.CompanyId == companyId &&
                             x.Name == "User",
                        cancellationToken);

                if (userRole == null)
                {
                    userRole = new Role
                    {
                        Id = Guid.NewGuid(),
                        CompanyId = companyId,
                        Name = "User",
                        IsSystemRole = true
                    };

                    context.Roles.Add(userRole);
                }

                // 4. Save roles first
                await context.SaveChangesAsync(cancellationToken);

                // 5. Owner gets all permissions
                var ownerPermissionIds = permissions
                    .Select(x => x.Id)
                    .ToList();

                // 6. User gets limited permissions
                var userPermissionNames = new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase)
            {
                "Leads.View",
                "Leads.Create",
                "Leads.Update",

                "Deals.View",
                "Deals.Create",
                "Deals.Update",

                "Activities.View",
                "Activities.Create",
                "Activities.Update",

                "Contacts.View",
                "Contacts.Create",
                "Contacts.Update",

                "Dashboards.View",
                "Reports.View"
            };

                var userPermissionIds = permissions
                 .Where(x => userPermissionNames.Contains(x.Name))
                 .Select(x => x.Id)
                 .ToList();

                // 7. Assign permissions to both roles
                await AddPermissionsAsync(
                    context,
                    ownerRole.Id,
                    ownerPermissionIds,
                    cancellationToken);

                await AddPermissionsAsync(
                    context,
                    userRole.Id,
                    userPermissionIds,
                    cancellationToken);

                await context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            
        }

        private static async Task AddPermissionsAsync(
         AppDbContext context,
         Guid roleId,
         List<Guid> permissionIds,
         CancellationToken cancellationToken)
        {
            var existingPermissionIds = await context.RolePermissions
                .Where(x => x.RoleId == roleId)
                .Select(x => x.PermissionId)
                .ToListAsync(cancellationToken);

            var newRolePermissions = permissionIds
                .Except(existingPermissionIds)
                .Select(permissionId => new RolePermission
                {
                    RoleId = roleId,
                    PermissionId = permissionId
                })
                .ToList();

            if (newRolePermissions.Count == 0)
                return;

            await context.RolePermissions.AddRangeAsync(
                newRolePermissions,
                cancellationToken);
        }
    }
}
