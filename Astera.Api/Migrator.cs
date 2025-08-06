using Astera.Api.Data;
using Astera.Api.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Astera.Api;

public sealed class Migrator
{
    private static readonly Action<ILogger, Exception?> LogMigrationStarted =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(1, "MigrationStarted"),
            "Migrating DatabaseContext ...");

    private static readonly Action<ILogger, Exception?> LogMigrationCompleted =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(2, "MigrationCompleted"),
            "Migration complete!");

    private static readonly Action<ILogger, Exception?> LogSeedingRolesStarted =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(3, "SeedingRolesStarted"),
            "Seeding Roles ...");

    private static readonly Action<ILogger, AppRole, Exception?> LogAddingRole =
        LoggerMessage.Define<AppRole>(
            LogLevel.Information,
            new EventId(4, "AddingRole"),
            "Adding role {Role}");

    private static readonly Action<ILogger, Exception?> LogSeedingUsersStarted =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(5, "SeedingUsersStarted"),
            "Seeding Users ...");

    private static readonly Action<ILogger, string?, Exception?> LogAddingUser =
        LoggerMessage.Define<string?>(
            LogLevel.Information,
            new EventId(6, "AddingUser"),
            "Adding user {User}");

    public static async Task MigrateAsync(WebApplication app)
    {
        var scope = app.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Migrator>>();

        LogMigrationStarted(logger, null);
        await dbContext.Database.MigrateAsync();

        LogMigrationCompleted(logger, null);
        await scope.DisposeAsync();
    }

    public static async Task SeedAsync(WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Migrator>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

        LogSeedingRolesStarted(logger, null);
        var allExistingRoles = await dbContext.Roles.AsNoTracking().ToListAsync();

        foreach (var role in SeedData.Roles.Where(role => allExistingRoles.All(x => x.Name != role.Name)))
        {
            LogAddingRole(logger, role, null);

            var result = await roleManager.CreateAsync(role);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(x => $"{x.Code}: {x.Description}")));
        }

        await dbContext.SaveChangesAsync();

        LogSeedingUsersStarted(logger, null);

        if (!await dbContext.Users.AnyAsync(u => u.NormalizedUserName == SeedData.SeedUser.NormalizedUserName))
        {
            LogAddingUser(logger, SeedData.SeedUser.UserName, null);

            var allRoles = await dbContext.Roles.AsNoTracking().ToListAsync();
            foreach (var role in allRoles)
                SeedData.SeedUser.Roles!.Add(new AppUserRole { RoleId = role.Id });

            var result = await userManager.CreateAsync(SeedData.SeedUser);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(x => $"{x.Code}: {x.Description}")));
        }
    }
}

public static class SeedData
{
    public static readonly AppRole[] Roles =
    [
        new()
        {
            Name = "admin",
            NormalizedName = "ADMIN",
            Description = "Administrator",
            Reserved = true,
        }
    ];

    public static readonly AppUser SeedUser = new()
    {
        UserName = "beatrix",
        NormalizedUserName = "BEATRIX",
        Email = "Aliceinthewonderland1@protonmail.com",
        NormalizedEmail = "ALICEINTHEWONDERLAND1@PROTONMAIL.COM",
        EmailConfirmed = true,
        Roles = [],
        CreatedBy = "seed",
    };
}
