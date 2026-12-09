using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Microsoft.eShopWeb.AppHostTests;

// These tests inspect the AppHost's application model only. They don't start the app or any
// containers, so they run without Docker.
public class SqlServerResourceTests
{
    [Fact]
    public async Task AddsSqlServerContainerWithCatalogAndIdentityDatabases()
    {
        await using var builder = await CreateAppHostBuilderAsync();

        var sqlServer = Assert.Single(builder.Resources.OfType<SqlServerServerResource>());
        Assert.Equal("sqlserver", sqlServer.Name);

        var databases = sqlServer.Databases.OrderBy(d => d.Key).ToList();
        Assert.Equal(
            [
                new KeyValuePair<string, string>("catalogdb", "Microsoft.eShopOnWeb.CatalogDb"),
                new KeyValuePair<string, string>("identitydb", "Microsoft.eShopOnWeb.Identity"),
            ],
            databases);
    }

    [Fact]
    public async Task SqlServerContainerPersistsDataBetweenRuns()
    {
        await using var builder = await CreateAppHostBuilderAsync();

        var sqlServer = Assert.Single(builder.Resources.OfType<SqlServerServerResource>());

        var lifetime = Assert.Single(sqlServer.Annotations.OfType<ContainerLifetimeAnnotation>());
        Assert.Equal(ContainerLifetime.Persistent, lifetime.Lifetime);
        Assert.Contains(sqlServer.Annotations.OfType<ContainerMountAnnotation>(),
            mount => mount.Type == ContainerMountType.Volume && mount.Target == "/var/opt/mssql");
    }

    [Theory]
    [InlineData("web")]
    [InlineData("publicapi")]
    public async Task ProjectGetsConnectionStringsForBothDatabases(string projectName)
    {
        await using var builder = await CreateAppHostBuilderAsync();
        var project = GetProject(builder, projectName);

        // Publish mode renders references as expressions instead of resolving live endpoints.
        var configuration = await ExecutionConfigurationBuilder.Create(project)
            .WithEnvironmentVariablesConfig()
            .BuildAsync(new DistributedApplicationExecutionContext(DistributedApplicationOperation.Publish),
                NullLogger.Instance,
                TestContext.Current.CancellationToken);
        var environment = configuration.EnvironmentVariables.ToDictionary();

        Assert.Equal("{catalogdb.connectionString}", environment["ConnectionStrings__CatalogConnection"]);
        Assert.Equal("{identitydb.connectionString}", environment["ConnectionStrings__IdentityConnection"]);
    }

    [Fact]
    public async Task MigrationServiceGetsConnectionStringsAndWaitsForBothDatabases()
    {
        await using var builder = await CreateAppHostBuilderAsync();
        var migrations = GetProject(builder, "migrationservice");

        var configuration = await ExecutionConfigurationBuilder.Create(migrations)
            .WithEnvironmentVariablesConfig()
            .BuildAsync(new DistributedApplicationExecutionContext(DistributedApplicationOperation.Publish),
                NullLogger.Instance,
                TestContext.Current.CancellationToken);
        var environment = configuration.EnvironmentVariables.ToDictionary();

        Assert.Equal("{catalogdb.connectionString}", environment["ConnectionStrings__CatalogConnection"]);
        Assert.Equal("{identitydb.connectionString}", environment["ConnectionStrings__IdentityConnection"]);
        var waitsFor = GetWaitDependencies(migrations);
        Assert.Contains("catalogdb", waitsFor);
        Assert.Contains("identitydb", waitsFor);
    }

    [Theory]
    [InlineData("web")]
    [InlineData("publicapi")]
    public async Task AppsWaitForMigrationServiceToComplete(string projectName)
    {
        await using var builder = await CreateAppHostBuilderAsync();

        var wait = Assert.Single(GetProject(builder, projectName).Annotations.OfType<WaitAnnotation>(),
            a => a.Resource.Name == "migrationservice");
        Assert.Equal(WaitType.WaitUntilCompleted, wait.WaitType);
    }

    [Fact]
    public async Task PublicApiDoesNotWaitForWeb()
    {
        await using var builder = await CreateAppHostBuilderAsync();

        Assert.DoesNotContain("web", GetWaitDependencies(GetProject(builder, "publicapi")));
    }

    private static List<string> GetWaitDependencies(ProjectResource project) =>
        project.Annotations.OfType<WaitAnnotation>().Select(a => a.Resource.Name).ToList();

    private static Task<IDistributedApplicationTestingBuilder> CreateAppHostBuilderAsync() =>
        DistributedApplicationTestingBuilder.CreateAsync<Projects.eShopWeb_AppHost>(TestContext.Current.CancellationToken);

    private static ProjectResource GetProject(IDistributedApplicationTestingBuilder builder, string name) =>
        Assert.Single(builder.Resources.OfType<ProjectResource>(), p => p.Name == name);
}
