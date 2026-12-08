using Xunit;

namespace Microsoft.eShopWeb.TestSupport;

public class SqlServerConnectionProviderTests
{
    [Fact]
    public async Task EnvironmentVariable_IsUsed_WithoutStartingContainer()
    {
        const string expected = "Server=example;Database=x;User Id=sa;Password=p;";
        string? previous = Environment.GetEnvironmentVariable(SqlServerConnectionProvider.DedicatedVariable);
        Environment.SetEnvironmentVariable(SqlServerConnectionProvider.DedicatedVariable, expected);
        try
        {
            await using var provider = new SqlServerConnectionProvider();
            Assert.Equal(expected, await provider.GetConnectionStringAsync());
            Assert.False(provider.UsesContainer);
        }
        finally
        {
            Environment.SetEnvironmentVariable(SqlServerConnectionProvider.DedicatedVariable, previous);
        }
    }

    [Fact]
    public void NoEnvironmentVariable_ResolvesToNull_SoContainerPathIsUsed()
    {
        string?[] previous =
        [
            Environment.GetEnvironmentVariable(SqlServerConnectionProvider.DedicatedVariable),
            Environment.GetEnvironmentVariable(SqlServerConnectionProvider.CatalogVariable),
        ];
        Environment.SetEnvironmentVariable(SqlServerConnectionProvider.DedicatedVariable, null);
        Environment.SetEnvironmentVariable(SqlServerConnectionProvider.CatalogVariable, null);
        try
        {
            Assert.Null(SqlServerConnectionProvider.ResolveFromEnvironment());
        }
        finally
        {
            Environment.SetEnvironmentVariable(SqlServerConnectionProvider.DedicatedVariable, previous[0]);
            Environment.SetEnvironmentVariable(SqlServerConnectionProvider.CatalogVariable, previous[1]);
        }
    }
}
