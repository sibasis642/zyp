using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Zyp.Infrastructure.Secrets;

public static class SecretConfigurationExtensions
{
    public const string KeyVaultUriSetting = "KeyVault:Uri";

    public static IConfigurationBuilder AddZypKeyVault(
        this IConfigurationBuilder configurationBuilder,
        IHostEnvironment environment,
        IConfiguration bootstrapConfiguration)
    {
        var keyVaultUri = bootstrapConfiguration[KeyVaultUriSetting];
        if (ShouldUseKeyVault(environment, keyVaultUri))
        {
            var credential = AzureKeyVaultCredentials.Create(environment, bootstrapConfiguration);
            configurationBuilder.AddAzureKeyVault(
                new Uri(keyVaultUri!),
                credential);
        }

        return configurationBuilder;
    }

    public static bool ShouldUseKeyVault(IHostEnvironment environment, string? keyVaultUri) =>
        !environment.IsEnvironment("Testing") &&
        !string.IsNullOrWhiteSpace(keyVaultUri);
}
