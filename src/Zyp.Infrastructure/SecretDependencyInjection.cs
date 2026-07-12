using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Zyp.Application.Interfaces;
using Zyp.Infrastructure.Secrets;

namespace Zyp.Infrastructure;

public static class SecretDependencyInjection
{
    public static IServiceCollection AddSecretManagement(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        if (SecretConfigurationExtensions.ShouldUseKeyVault(
                environment,
                configuration[SecretConfigurationExtensions.KeyVaultUriSetting]))
        {
            var keyVaultUri = new Uri(configuration[SecretConfigurationExtensions.KeyVaultUriSetting]!);
            var credential = AzureKeyVaultCredentials.Create(environment, configuration);
            services.AddSingleton<ISecretManager>(_ =>
                new AzureKeyVaultSecretManager(keyVaultUri, credential));
        }
        else
        {
            services.AddSingleton<ISecretManager, ConfigurationSecretManager>();
        }

        return services;
    }
}
