using Microsoft.AspNetCore.Identity;
using Microsoft.eShopWeb.Infrastructure;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NimblePros.Metronome;

// Config-only console app: reads ConnectionStrings__CatalogConnection / ConnectionStrings__IdentityConnection
// (or UseOnlyInMemoryDatabase), migrates and seeds both databases, and exits 0 on success, 1 on failure.
// No Aspire-specific code: AppHost, docker-compose and the lifecycle all just pass configuration.
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMetronome();
builder.Services.ConfigureLocalDatabaseContexts(builder.Configuration);
builder.Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();

using IHost host = builder.Build();

ILogger logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("MigrationService");
IConfiguration configuration = host.Services.GetRequiredService<IConfiguration>();

// Demo users share a publicly known password, so only seed them in local development or when explicitly enabled.
bool seedDemoUsers = builder.Environment.IsLocalDevelopment()
    || configuration.GetValue<bool>(AppIdentityDbContextSeed.SEED_DEMO_USERS_CONFIG_NAME);

try
{
    await DatabaseInitializer.MigrateAndSeedAsync(host.Services, logger, seedDemoUsers);
    logger.LogInformation("Migration and seeding completed.");
    return 0;
}
catch (Exception ex)
{
    logger.LogError(ex, "Migration service failed.");
    return 1;
}
