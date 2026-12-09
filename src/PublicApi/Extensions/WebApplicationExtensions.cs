using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Microsoft.eShopWeb.PublicApi.Extensions;

public static class WebApplicationExtensions
{
    public static async Task SeedDatabaseAsync(this WebApplication app)
    {
        // With SQL Server, eShopWeb.MigrationService owns migrations and seeding; the apps never touch the schema.
        // Only the in-memory database (no migration service to run) is seeded here.
        using var scope = app.Services.CreateScope();
        var scopedProvider = scope.ServiceProvider;
        if (!app.Configuration.GetValue<bool>("UseOnlyInMemoryDatabase")
            && !scopedProvider.GetRequiredService<CatalogContext>().Database.IsInMemory())
        {
            return;
        }

        app.Logger.LogInformation("Seeding in-memory database...");

        try
        {
            var catalogContext = scopedProvider.GetRequiredService<CatalogContext>();
            await CatalogContextSeed.SeedAsync(catalogContext, app.Logger);

            var userManager = scopedProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scopedProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var identityContext = scopedProvider.GetRequiredService<AppIdentityDbContext>();
            var seedDemoUsers = app.Environment.IsLocalDevelopment()
                || app.Configuration.GetValue<bool>(AppIdentityDbContextSeed.SEED_DEMO_USERS_CONFIG_NAME);
            await AppIdentityDbContextSeed.SeedAsync(identityContext, userManager, roleManager, seedDemoUsers);
        }
        // A missing connection string is a setup problem, not a seeding hiccup: let it stop startup.
        catch (Exception ex) when (ex is not DatabaseNotConfiguredException)
        {
            app.Logger.LogError(ex, "An error occurred seeding the DB.");
        }
    }
}
