using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Microsoft.eShopWeb.IntegrationTests.Data;

public class DatabaseInitializerTests
{
    [Fact]
    public async Task MigrateAndSeedAsyncSeedsBothDatabasesAndIsSafeToRepeat()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var catalogName = Guid.NewGuid().ToString();
        var identityName = Guid.NewGuid().ToString();
        services.AddDbContext<CatalogContext>(o => o.UseInMemoryDatabase(catalogName));
        services.AddDbContext<AppIdentityDbContext>(o => o.UseInMemoryDatabase(identityName));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<Microsoft.AspNetCore.Identity.IdentityRole>()
            .AddEntityFrameworkStores<AppIdentityDbContext>();
        await using var provider = services.BuildServiceProvider();

        await DatabaseInitializer.MigrateAndSeedAsync(provider, NullLogger.Instance, seedDemoUsers: true,
            TestContext.Current.CancellationToken);
        await DatabaseInitializer.MigrateAndSeedAsync(provider, NullLogger.Instance, seedDemoUsers: true,
            TestContext.Current.CancellationToken);

        using var scope = provider.CreateScope();
        Assert.Equal(12, await scope.ServiceProvider.GetRequiredService<CatalogContext>().CatalogItems
            .CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(3, await scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>().Users
            .CountAsync(TestContext.Current.CancellationToken));
    }
}
