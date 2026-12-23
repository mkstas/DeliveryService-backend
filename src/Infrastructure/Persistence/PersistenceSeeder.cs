using Application.Abstractions.Cache;
using Application.Common;
using Domain.Abstractions.Permissions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Persistence
{
    /// <summary>
    /// Seeds persistence data.
    /// </summary>
    internal static class PersistenceSeeder
    {
        /// <summary>
        /// Seeds async.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public static async Task SeedAsync(PersistenceDbContext context, IConfiguration configuration)
        {
            var existingPermissions = await context.Permissions.ToListAsync();
            var existingNames = existingPermissions.Select(p => p.SystemName).ToHashSet();

            var missingPermissions = Permissions.All
                .Where(d => !existingNames.Contains(d.SystemName))
                .Select(d => Permission.Create(d.SystemName, d.DisplayName))
                .ToList();

            if (missingPermissions.Count > 0)
            {
                await context.Permissions.AddRangeAsync(missingPermissions);
                await context.SaveChangesAsync();
            }

            var allPermissions = await context.Permissions.ToListAsync();

            var administrator = await SeedRoleAsync(context, RoleNames.Administrator);
            var client = await SeedRoleAsync(context, RoleNames.Client);
            var manager = await SeedRoleAsync(context, RoleNames.Manager);

            SeedRolePermissions(administrator, Permissions.DefaultSets.Administrator, allPermissions);
            SeedRolePermissions(client, Permissions.DefaultSets.Client, allPermissions);
            SeedRolePermissions(manager, Permissions.DefaultSets.Manager, allPermissions);

            await SeedAdministratorUserAsync(context, configuration, administrator);

            await context.SaveChangesAsync();

            await IngredientSeeder.SeedAsync(context);
            await DemoDataSeeder.SeedAsync(context);
        }

        /// <summary>
        /// Seeds administrator user async.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="administratorRole">The administrator role.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private static async Task SeedAdministratorUserAsync(
            PersistenceDbContext context,
            IConfiguration configuration,
            Role administratorRole)
        {
            var section = configuration.GetSection("AdministratorOptions");
            var emailAddress = section["EmailAddress"];
            var password = section["Password"];

            if (string.IsNullOrWhiteSpace(emailAddress) || string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var existingUser = await context.Users
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.EmailAddress == emailAddress);

            if (existingUser is null)
            {
                var adminUser = User.Create(emailAddress, PasswordHasher.Generate(password), "Администратор");
                adminUser.AddRole(administratorRole);
                context.Users.Add(adminUser);
                return;
            }

            if (existingUser.Roles.All(r => r.Id != administratorRole.Id))
            {
                existingUser.AddRole(administratorRole);
            }
        }

        /// <summary>
        /// Seeds role async.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="roleName">The role name.</param>
        /// <returns>A task containing the role.</returns>
        private static async Task<Role> SeedRoleAsync(PersistenceDbContext context, string roleName)
        {
            var role = await context.Roles
                .Include(r => r.Permissions)
                .FirstOrDefaultAsync(r => r.Name == roleName);

            if (role is null)
            {
                role = Role.Create(roleName, true);
                context.Roles.Add(role);
            }

            return role;
        }

        /// <summary>
        /// Seeds role permissions.
        /// </summary>
        /// <param name="role">The role.</param>
        /// <param name="systemNames">The system names.</param>
        /// <param name="permissions">The permissions.</param>
        private static void SeedRolePermissions(Role role, IEnumerable<string> systemNames, IReadOnlyList<Permission> permissions)
        {
            var desiredNames = systemNames.ToHashSet();
            var permissionsByName = permissions.ToDictionary(p => p.SystemName);

            foreach (var permission in role.Permissions.ToList())
            {
                if (!desiredNames.Contains(permission.SystemName))
                    role.RemovePermission(permission);
            }

            foreach (var systemName in desiredNames)
            {
                if (permissionsByName.TryGetValue(systemName, out var permission)
                    && role.Permissions.All(p => p.Id != permission.Id))
                {
                    role.AddPermission(permission);
                }
            }
        }
    }
}
