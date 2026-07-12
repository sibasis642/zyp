using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using Zyp.Infrastructure.Secrets;

namespace Zyp.Tests.Unit;

public class AzureKeyVaultCredentialsTests
{
    [Test]
    public void Create_ReturnsManagedIdentityCredential_InProduction()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Production");

        var configuration = new ConfigurationBuilder().Build();

        var credential = AzureKeyVaultCredentials.Create(environment, configuration);

        Assert.That(credential, Is.InstanceOf<ManagedIdentityCredential>());
    }

    [Test]
    public void Create_ReturnsManagedIdentityCredential_WithUserAssignedClientId_InProduction()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Staging");

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [AzureKeyVaultCredentials.ManagedIdentityClientIdKey] = "managed-identity-client-id"
            })
            .Build();

        var credential = AzureKeyVaultCredentials.Create(environment, configuration);

        Assert.That(credential, Is.InstanceOf<ManagedIdentityCredential>());
    }

    [Test]
    public void Create_ReturnsClientSecretCredential_InDevelopment_WhenServicePrincipalConfigured()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Development");

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [AzureKeyVaultCredentials.TenantIdKey] = "tenant-id",
                [AzureKeyVaultCredentials.ClientIdKey] = "client-id",
                [AzureKeyVaultCredentials.ClientSecretKey] = "client-secret"
            })
            .Build();

        var credential = AzureKeyVaultCredentials.Create(environment, configuration);

        Assert.That(credential, Is.InstanceOf<ClientSecretCredential>());
    }

    [Test]
    public void Create_ReturnsAzureCliCredential_InDevelopment_WhenServicePrincipalNotConfigured()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Development");

        var configuration = new ConfigurationBuilder().Build();

        var credential = AzureKeyVaultCredentials.Create(environment, configuration);

        Assert.That(credential, Is.InstanceOf<AzureCliCredential>());
    }
}
