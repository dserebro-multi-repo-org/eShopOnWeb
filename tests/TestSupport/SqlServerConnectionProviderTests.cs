using Xunit;

namespace Microsoft.eShopWeb.TestSupport;

public class SqlServerConnectionProviderTests
{
    private sealed class EnvScope : IDisposable
    {
        private readonly Dictionary<string, string?> _previous = new();

        public EnvScope Set(string name, string? value)
        {
            if (!_previous.ContainsKey(name))
            {
                _previous[name] = Environment.GetEnvironmentVariable(name);
            }

            Environment.SetEnvironmentVariable(name, value);
            return this;
        }

        public void Dispose()
        {
            foreach (var (name, value) in _previous)
            {
                Environment.SetEnvironmentVariable(name, value);
            }
        }
    }

    [Fact]
    public async Task EnvironmentVariable_IsUsed_WithoutStartingContainer()
    {
        const string expected = "Server=example;Database=x;User Id=sa;Password=p;";
        using var env = new EnvScope().Set(SqlServerConnectionProvider.DedicatedVariable, expected);
        await using var provider = new SqlServerConnectionProvider();
        Assert.Equal(expected, await provider.GetConnectionStringAsync());
        Assert.False(provider.UsesContainer);
    }

    [Fact]
    public void NoEnvironmentVariable_ResolvesToNull_SoContainerPathIsUsed()
    {
        using var env = new EnvScope()
            .Set(SqlServerConnectionProvider.DedicatedVariable, null)
            .Set(SqlServerConnectionProvider.CatalogVariable, null);
        Assert.Null(SqlServerConnectionProvider.ResolveFromEnvironment());
    }

    [Fact]
    public async Task CatalogVariable_IsUsed_WhenDedicatedVariableIsUnset()
    {
        const string expected = "Server=catalog;Database=x;User Id=sa;Password=p;";
        using var env = new EnvScope()
            .Set(SqlServerConnectionProvider.DedicatedVariable, null)
            .Set(SqlServerConnectionProvider.CatalogVariable, expected);
        await using var provider = new SqlServerConnectionProvider();
        Assert.Equal(expected, await provider.GetConnectionStringAsync());
        Assert.False(provider.UsesContainer);
    }

    [Fact]
    public void DedicatedVariable_TakesPrecedence_OverCatalogVariable()
    {
        const string dedicated = "Server=dedicated;Database=x;";
        using var env = new EnvScope()
            .Set(SqlServerConnectionProvider.DedicatedVariable, dedicated)
            .Set(SqlServerConnectionProvider.CatalogVariable, "Server=catalog;Database=x;");
        Assert.Equal(dedicated, SqlServerConnectionProvider.ResolveFromEnvironment());
    }

    [Fact]
    public void WhitespaceVariable_IsTreatedAsUnset()
    {
        using var env = new EnvScope()
            .Set(SqlServerConnectionProvider.DedicatedVariable, "   ")
            .Set(SqlServerConnectionProvider.CatalogVariable, null);
        Assert.Null(SqlServerConnectionProvider.ResolveFromEnvironment());
    }

    [Fact]
    public async Task DisposeAsync_WithoutContainer_DoesNotThrow()
    {
        var provider = new SqlServerConnectionProvider();
        await provider.DisposeAsync();
        Assert.False(provider.UsesContainer);
    }
}
