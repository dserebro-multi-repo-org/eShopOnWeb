using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Microsoft.eShopWeb.Infrastructure;

/// <summary>
/// Applies EF Core migrations and then seeds the catalog and identity databases. Used by
/// eShopWeb.MigrationService and by tests that need a migrated, seeded database.
/// Safe to run repeatedly or from several instances: migrations are idempotent and the seeds check before inserting.
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>Applies pending migrations for relational providers; a no-op for the in-memory provider.</summary>
    public static async Task MigrateAsync(DbContext context, CancellationToken cancellationToken = default)
    {
        if (!context.Database.IsRelational())
        {
            return;
        }

        // SQL Server may still be starting; retry like the seed's former Migrate() call did.
        const int maxAttempts = 10;
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await context.Database.MigrateAsync(cancellationToken);
                return;
            }
            catch (Exception) when (attempt < maxAttempts && !cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Min(attempt * 2, 10)), cancellationToken);
            }
        }
    }

    public static async Task MigrateAndSeedAsync(IServiceProvider services, ILogger logger, bool seedDemoUsers,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var catalogContext = provider.GetRequiredService<CatalogContext>();
        logger.LogInformation("Migrating catalog database...");
        await MigrateAsync(catalogContext, cancellationToken);
        logger.LogInformation("Seeding catalog database...");
        await CatalogContextSeed.SeedAsync(catalogContext, logger);

        var identityContext = provider.GetRequiredService<AppIdentityDbContext>();
        logger.LogInformation("Migrating identity database...");
        await MigrateAsync(identityContext, cancellationToken);
        logger.LogInformation("Seeding identity database...");
        await AppIdentityDbContextSeed.SeedAsync(
            provider.GetRequiredService<UserManager<ApplicationUser>>(),
            provider.GetRequiredService<RoleManager<IdentityRole>>(),
            seedDemoUsers);
    }

    /// <summary>
    /// Seeds the in-memory database for the web apps. With SQL Server, eShopWeb.MigrationService owns migrations and
    /// seeding, so this is a no-op unless UseOnlyInMemoryDatabase is set or CatalogContext uses the in-memory provider.
    /// </summary>
    public static async Task SeedInMemoryIfNeededAsync(IServiceProvider services, IConfiguration configuration,
        IHostEnvironment environment, ILogger logger)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        if (!configuration.GetValue<bool>("UseOnlyInMemoryDatabase")
            && !provider.GetRequiredService<CatalogContext>().Database.IsInMemory())
        {
            return;
        }

        logger.LogInformation("Seeding in-memory database...");

        try
        {
            await CatalogContextSeed.SeedAsync(provider.GetRequiredService<CatalogContext>(), logger);
            await AppIdentityDbContextSeed.SeedAsync(
                provider.GetRequiredService<UserManager<ApplicationUser>>(),
                provider.GetRequiredService<RoleManager<IdentityRole>>(),
                environment.ShouldSeedDemoUsers(configuration));
        }
        // A missing connection string is a setup problem, not a seeding hiccup: let it stop startup.
        catch (Exception ex) when (ex is not DatabaseNotConfiguredException)
        {
            logger.LogError(ex, "An error occurred seeding the DB.");
        }
    }
}
