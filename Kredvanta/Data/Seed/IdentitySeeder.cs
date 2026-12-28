using Kredvanta.Authorization;
using Kredvanta.Data;
using Kredvanta.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kredvanta.Data.Seed;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var db = services.GetRequiredService<ApplicationDbContext>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");

        await EnsureRolesAsync(roleManager);
        await MigrateLegacyRolesAsync(roleManager, userManager, logger);
        await ValidateAuditorExclusivityAsync(userManager, logger);
        await EnsureAdministratorAsync(userManager, configuration, logger);
        await LogUnassignedAccountsAsync(db, logger);

        logger.LogInformation("Identity seeding complete.");
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in AppRoles.All)
        {
            if (await roleManager.RoleExistsAsync(role)) continue;
            ThrowIfFailed(await roleManager.CreateAsync(new IdentityRole(role)),
                $"Failed to create role '{role}'");
        }
    }

    private static async Task MigrateLegacyRolesAsync(
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        ILogger logger)
    {
        var replacements = new Dictionary<string, string>
        {
            ["VerificationOfficer"] = AppRoles.KycOfficer,
            ["CreditAnalyst"] = AppRoles.LoanOfficer
        };

        foreach (var (legacyRole, replacementRole) in replacements)
        {
            if (!await roleManager.RoleExistsAsync(legacyRole)) continue;

            var users = await userManager.GetUsersInRoleAsync(legacyRole);
            foreach (var user in users)
            {
                if (replacementRole != AppRoles.Auditor &&
                    await userManager.IsInRoleAsync(user, AppRoles.Auditor))
                {
                    throw new InvalidOperationException(
                        $"Cannot assign '{replacementRole}' to Auditor account '{user.Id}' during legacy role migration.");
                }

                if (!await userManager.IsInRoleAsync(user, replacementRole))
                {
                    ThrowIfFailed(await userManager.AddToRoleAsync(user, replacementRole),
                        $"Failed to migrate '{legacyRole}' membership to '{replacementRole}' for user '{user.Id}'");
                }

                ThrowIfFailed(await userManager.RemoveFromRoleAsync(user, legacyRole),
                    $"Failed to remove '{legacyRole}' membership for user '{user.Id}'");
                ThrowIfFailed(await userManager.UpdateSecurityStampAsync(user),
                    $"Failed to refresh the security stamp for user '{user.Id}' after role migration");
            }

            var role = await roleManager.FindByNameAsync(legacyRole);
            if (role is not null)
            {
                ThrowIfFailed(await roleManager.DeleteAsync(role), $"Failed to delete legacy role '{legacyRole}'");
            }

            logger.LogInformation("Migrated legacy role {LegacyRole} to {ReplacementRole}.",
                legacyRole, replacementRole);
        }
    }

    private static async Task ValidateAuditorExclusivityAsync(
        UserManager<ApplicationUser> userManager,
        ILogger logger)
    {
        var violations = new List<string>();
        var auditors = await userManager.GetUsersInRoleAsync(AppRoles.Auditor);
        foreach (var auditor in auditors)
        {
            var roles = await userManager.GetRolesAsync(auditor);
            var additionalRoles = roles.Where(role => role != AppRoles.Auditor).ToArray();
            if (additionalRoles.Length > 0)
                violations.Add($"{auditor.Id} ({string.Join(", ", additionalRoles)})");
        }

        if (violations.Count == 0) return;

        var message = $"Auditor exclusivity violations found: {string.Join("; ", violations)}. " +
                      "Remove every other role from these accounts before restarting.";
        logger.LogCritical("{AuditorRoleValidationError}", message);
        throw new InvalidOperationException(message);
    }

    private static async Task LogUnassignedAccountsAsync(ApplicationDbContext db, ILogger logger)
    {
        var userIds = await db.Users.AsNoTracking()
            .Where(user => !db.UserRoles.Any(role => role.UserId == user.Id))
            .Select(user => user.Id)
            .ToArrayAsync();

        if (userIds.Length > 0)
        {
            logger.LogWarning(
                "Accounts have no assigned application role: {UserIds}. Review them in Admin Staff and assign their intended role.",
                string.Join(", ", userIds));
        }
    }

    private static async Task EnsureAdministratorAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger logger)
    {
        var email = configuration["SeedAdmin:Email"];
        if (string.IsNullOrWhiteSpace(email))
        {
            logger.LogWarning(
                "Administrator seeding was skipped because SeedAdmin:Email is not configured.");
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            var password = configuration["SeedAdmin:Password"];
            if (string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "Administrator seeding was skipped because SeedAdmin:Password is not configured and the administrator account does not exist.");
                return;
            }

            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                IsActive = true
            };

            ThrowIfFailed(await userManager.CreateAsync(admin, password),
                "Failed to create the initial administrator");
        }

        if (!await userManager.IsInRoleAsync(admin, AppRoles.Administrator) &&
            await userManager.IsInRoleAsync(admin, AppRoles.Auditor))
        {
            throw new InvalidOperationException(
                $"Seed administrator account '{admin.Id}' is an Auditor and cannot be assigned Administrator.");
        }

        if (!await userManager.IsInRoleAsync(admin, AppRoles.Administrator))
        {
            ThrowIfFailed(await userManager.AddToRoleAsync(admin, AppRoles.Administrator),
                "Failed to assign Administrator role");
        }
    }

    private static void ThrowIfFailed(IdentityResult result, string message)
    {
        if (result.Succeeded) return;
        throw new InvalidOperationException(
            $"{message}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
    }
}