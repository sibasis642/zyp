using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using Zyp.Infrastructure.Secrets;

namespace Zyp.Tests.Unit;

public class SecretConfigurationExtensionsTests
{
    [Test]
    public void ShouldUseKeyVault_ReturnsFalse_ForTestingEnvironment()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Testing");

        var shouldUseKeyVault = SecretConfigurationExtensions.ShouldUseKeyVault(
            environment,
            "https://zyp-kv-dev.vault.azure.net/");

        Assert.That(shouldUseKeyVault, Is.False);
    }

    [Test]
    public void ShouldUseKeyVault_ReturnsFalse_WhenUriIsMissing()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Production");

        var shouldUseKeyVault = SecretConfigurationExtensions.ShouldUseKeyVault(environment, null);

        Assert.That(shouldUseKeyVault, Is.False);
    }

    [Test]
    public void ShouldUseKeyVault_ReturnsTrue_WhenUriIsConfiguredAndNotTesting()
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns("Production");

        var shouldUseKeyVault = SecretConfigurationExtensions.ShouldUseKeyVault(
            environment,
            "https://zyp-kv-dev.vault.azure.net/");

        Assert.That(shouldUseKeyVault, Is.True);
    }
}
