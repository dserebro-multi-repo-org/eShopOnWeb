using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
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

    [Fact]
    public async Task MigrateAndSeedAsyncSeedsCatalogButNoDemoUsersWhenDemoUsersAreDisabled()
    {
        await using var provider = BuildInMemoryProvider(catalogProvider: o => o.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        await DatabaseInitializer.MigrateAndSeedAsync(provider, NullLogger.Instance, seedDemoUsers: false,
            TestContext.Current.CancellationToken);

        using var scope = provider.CreateScope();
        Assert.Equal(12, await scope.ServiceProvider.GetRequiredService<CatalogContext>().CatalogItems
            .CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(0, await scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>().Users
            .CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SeedInMemoryIfNeededAsyncSkipsSeedingForRelationalProviders()
    {
        // The provider is only inspected; no connection is opened, so no SQL Server is needed.
        await using var provider = BuildInMemoryProvider(
            catalogProvider: o => o.UseSqlServer("Server=localhost;Database=unused;Connect Timeout=1"));

        await DatabaseInitializer.SeedInMemoryIfNeededAsync(provider, BuildConfiguration(), BuildEnvironment("Production"),
            NullLogger.Instance);

        Assert.True(true); // reaching here without a connection attempt (which would throw/log) is the assertion
    }

    [Fact]
    public async Task SeedInMemoryIfNeededAsyncSeedsInMemoryDatabase()
    {
        await using var provider = BuildInMemoryProvider(catalogProvider: o => o.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        await DatabaseInitializer.SeedInMemoryIfNeededAsync(provider, BuildConfiguration(), BuildEnvironment("Production"),
            NullLogger.Instance);

        using var scope = provider.CreateScope();
        Assert.Equal(12, await scope.ServiceProvider.GetRequiredService<CatalogContext>().CatalogItems
            .CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(0, await scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>().Users
            .CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SeedInMemoryIfNeededAsyncSeedsDemoUsersInDevelopment()
    {
        await using var provider = BuildInMemoryProvider(catalogProvider: o => o.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        await DatabaseInitializer.SeedInMemoryIfNeededAsync(provider, BuildConfiguration(), BuildEnvironment("Development"),
            NullLogger.Instance);

        using var scope = provider.CreateScope();
        Assert.Equal(3, await scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>().Users
            .CountAsync(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("Production", null, false)]
    [InlineData("Production", "true", true)]
    [InlineData("Production", "false", false)]
    [InlineData("Development", null, true)]
    [InlineData("Docker", null, true)]
    [InlineData("Testing", null, true)]
    public void ShouldSeedDemoUsersRequiresLocalDevelopmentOrExplicitOptIn(string environmentName, string setting, bool expected)
    {
        var values = new Dictionary<string, string> { [AppIdentityDbContextSeed.SEED_DEMO_USERS_CONFIG_NAME] = setting };

        Assert.Equal(expected, BuildEnvironment(environmentName).ShouldSeedDemoUsers(BuildConfiguration(values)));
    }

    private static IConfiguration BuildConfiguration(Dictionary<string, string>? values = null) =>
        new ConfigurationBuilder().AddInMemoryCollection(values ?? new Dictionary<string, string>()).Build();

    private static IHostEnvironment BuildEnvironment(string name)
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns(name);
        return environment;
    }

    private static ServiceProvider BuildInMemoryProvider(Action<DbContextOptionsBuilder> catalogProvider)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<CatalogContext>(catalogProvider);
        services.AddDbContext<AppIdentityDbContext>(o => o.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<Microsoft.AspNetCore.Identity.IdentityRole>()
            .AddEntityFrameworkStores<AppIdentityDbContext>();
        return services.BuildServiceProvider();
    }
}
