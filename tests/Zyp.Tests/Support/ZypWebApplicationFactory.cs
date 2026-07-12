using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Zyp.Api;

namespace Zyp.Tests.Support;

public class ZypWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"ZypTestDb-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TestDatabaseName"] = _databaseName
            });
        });
    }
}
