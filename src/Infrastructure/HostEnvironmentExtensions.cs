using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Microsoft.eShopWeb.Infrastructure;

public static class HostEnvironmentExtensions
{
    /// <summary>
    /// Environments where sample conveniences (demo users, default passwords, development JWT key) are allowed.
    /// </summary>
    public static bool IsLocalDevelopment(this IHostEnvironment environment)
        => environment.IsDevelopment()
        || environment.IsEnvironment("Docker")
        || environment.IsEnvironment("Testing");

    /// <summary>
    /// Demo users share a publicly known password: seed them only in local development or when explicitly enabled.
    /// </summary>
    public static bool ShouldSeedDemoUsers(this IHostEnvironment environment, IConfiguration configuration)
        => environment.IsLocalDevelopment()
        || configuration.GetValue<bool>(AppIdentityDbContextSeed.SEED_DEMO_USERS_CONFIG_NAME);
}
