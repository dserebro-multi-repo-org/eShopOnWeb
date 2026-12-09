using Testcontainers.MsSql;

namespace Microsoft.eShopWeb.TestSupport;

/// <summary>
/// Skeleton of the shared SQL Server fixture. Resolves a connection string from the environment
/// (<c>ConnectionStrings__CatalogConnection</c> or the dedicated <c>TESTSUPPORT_SQLSERVER_CONNECTION</c>)
/// and only starts a Testcontainers <see cref="MsSqlContainer"/> when none is set.
/// </summary>
public sealed class SqlServerConnectionProvider : IAsyncDisposable
{
    public const string DedicatedVariable = "TESTSUPPORT_SQLSERVER_CONNECTION";
    public const string CatalogVariable = "ConnectionStrings__CatalogConnection";

    // Matches the image in docker-compose.yml.
    private const string Image = "mcr.microsoft.com/mssql/server:2022-latest";

    private MsSqlContainer? _container;

    /// <summary>True when the last <see cref="GetConnectionStringAsync"/> call started a container.</summary>
    public bool UsesContainer => _container is not null;

    /// <summary>Returns the connection string from the environment, or null when none is set.</summary>
    public static string? ResolveFromEnvironment()
    {
        foreach (string name in new[] { DedicatedVariable, CatalogVariable })
        {
            string? value = Environment.GetEnvironmentVariable(name);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return null;
    }

    public async Task<string> GetConnectionStringAsync()
    {
        string? fromEnvironment = ResolveFromEnvironment();
        if (fromEnvironment is not null)
        {
            return fromEnvironment;
        }

        _container ??= new MsSqlBuilder(Image).Build();
        await _container.StartAsync();
        return _container.GetConnectionString();
    }

    public async ValueTask DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
            _container = null;
        }
    }
}
