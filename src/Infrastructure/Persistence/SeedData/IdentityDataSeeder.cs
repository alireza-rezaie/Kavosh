using Domain.Entities.Identity;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.SeedData;

/// <summary>
/// Creates the roles required by registration and, when configured, a local
/// administrator account. It is safe to call every time the application starts.
/// </summary>
public static class IdentityDataSeeder
{
    public static async Task SeedAsync(
        RoleManager<Role> roleManager,
        UserManager<User> userManager,
        IConfiguration configuration,
        ILogger logger)
    {
        foreach (var role in Enum.GetNames<RoleType>())
        {
            if (await roleManager.RoleExistsAsync(role)) continue;

            var result = await roleManager.CreateAsync(new Role
            {
                Id = Guid.NewGuid().ToString(),
                Name = role,
            });
            if (!result.Succeeded)
                throw new InvalidOperationException($"Could not create role '{role}': {string.Join(", ", result.Errors.Select(error => error.Description))}");
        }

        var adminPhoneNumber = configuration["SeedData:AdminPhoneNumber"];
        var adminPassword = configuration["SeedData:AdminPassword"];
        if (string.IsNullOrWhiteSpace(adminPhoneNumber) || string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogInformation("Identity roles were seeded. Admin user seeding was skipped because SeedData credentials are not configured.");
            return;
        }

        var admin = await userManager.FindByNameAsync(adminPhoneNumber);
        if (admin is null)
        {
            admin = new User
            {
                UserName = adminPhoneNumber,
                PhoneNumber = adminPhoneNumber,
                DisplayName = configuration["SeedData:AdminDisplayName"] ?? "مدیر سامانه",
                NationalCode = configuration["SeedData:AdminNationalCode"] ?? "0012345678",
            };

            var createResult = await userManager.CreateAsync(admin, adminPassword);
            if (!createResult.Succeeded)
                throw new InvalidOperationException($"Could not create seed administrator: {string.Join(", ", createResult.Errors.Select(error => error.Description))}");
        }

        if (!await userManager.IsInRoleAsync(admin, RoleType.Admin.ToString()))
        {
            var addRoleResult = await userManager.AddToRoleAsync(admin, RoleType.Admin.ToString());
            if (!addRoleResult.Succeeded)
                throw new InvalidOperationException($"Could not assign the administrator role: {string.Join(", ", addRoleResult.Errors.Select(error => error.Description))}");
        }

        logger.LogInformation("Identity seed data is ready.");
    }
}
