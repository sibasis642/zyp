using Azure.Core;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Zyp.Infrastructure.Secrets;

public static class AzureKeyVaultCredentials
{
    public const string ManagedIdentityClientIdKey = "KeyVault:ManagedIdentityClientId";
    public const string TenantIdKey = "KeyVault:TenantId";
    public const string ClientIdKey = "KeyVault:ClientId";
    public const string ClientSecretKey = "KeyVault:ClientSecret";

    public static TokenCredential Create(IHostEnvironment environment, IConfiguration configuration)
    {
        if (environment.IsDevelopment())
        {
            return CreateDevelopmentCredential(configuration);
        }

        return CreateDeployedCredential(configuration);
    }

    private static TokenCredential CreateDeployedCredential(IConfiguration configuration)
    {
        var managedIdentityClientId = configuration[ManagedIdentityClientIdKey];

        return string.IsNullOrWhiteSpace(managedIdentityClientId)
            ? new ManagedIdentityCredential()
            : new ManagedIdentityCredential(managedIdentityClientId);
    }

    private static TokenCredential CreateDevelopmentCredential(IConfiguration configuration)
    {
        var tenantId = configuration[TenantIdKey];
        var clientId = configuration[ClientIdKey];
        var clientSecret = configuration[ClientSecretKey];

        if (!string.IsNullOrWhiteSpace(tenantId) &&
            !string.IsNullOrWhiteSpace(clientId) &&
            !string.IsNullOrWhiteSpace(clientSecret))
        {
            return new ClientSecretCredential(tenantId, clientId, clientSecret);
        }

        return new AzureCliCredential();
    }
}
