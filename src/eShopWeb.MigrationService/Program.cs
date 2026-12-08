using Microsoft.eShopWeb.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Skeleton: reads the same connection string names Web and PublicApi read
// (ConnectionStrings__CatalogConnection / ConnectionStrings__IdentityConnection), logs, and exits 0.
// It does not migrate or seed yet.
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

using IHost host = builder.Build();

ILogger logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("MigrationService");
IConfiguration configuration = host.Services.GetRequiredService<IConfiguration>();

logger.LogInformation(
    "Migration service starting. {Catalog} configured: {CatalogConfigured}; {Identity} configured: {IdentityConfigured}",
    Dependencies.CATALOG_CONNECTION_NAME,
    !string.IsNullOrEmpty(configuration.GetConnectionString(Dependencies.CATALOG_CONNECTION_NAME)),
    Dependencies.IDENTITY_CONNECTION_NAME,
    !string.IsNullOrEmpty(configuration.GetConnectionString(Dependencies.IDENTITY_CONNECTION_NAME)));
logger.LogInformation("Migration service skeleton: nothing to migrate yet. Exiting.");

return 0;
