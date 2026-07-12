using Microsoft.Extensions.Configuration;
using Zyp.Infrastructure.Secrets;

namespace Zyp.Tests.Unit;

public class ConfigurationSecretManagerTests
{
    [Test]
    public async Task GetSecretAsync_ReturnsConfiguredValue()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=secret-db;"
            })
            .Build();

        var secretManager = new ConfigurationSecretManager(configuration);

        var secret = await secretManager.GetSecretAsync("ConnectionStrings:DefaultConnection");

        Assert.That(secret, Is.EqualTo("Server=secret-db;"));
    }

    [Test]
    public async Task GetSecretAsync_ReturnsNull_WhenSecretIsMissing()
    {
        var configuration = new ConfigurationBuilder().Build();
        var secretManager = new ConfigurationSecretManager(configuration);

        var secret = await secretManager.GetSecretAsync("Missing:Secret");

        Assert.That(secret, Is.Null);
    }
}
