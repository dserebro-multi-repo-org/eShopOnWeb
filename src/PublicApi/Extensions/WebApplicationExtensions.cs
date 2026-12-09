using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.eShopWeb.Infrastructure;

namespace Microsoft.eShopWeb.PublicApi.Extensions;

public static class WebApplicationExtensions
{
    public static Task SeedDatabaseAsync(this WebApplication app)
        => DatabaseInitializer.SeedInMemoryIfNeededAsync(app.Services, app.Configuration, app.Environment, app.Logger);
}
