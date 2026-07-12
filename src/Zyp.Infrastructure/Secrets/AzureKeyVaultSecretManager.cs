using Azure.Core;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Zyp.Application.Interfaces;

namespace Zyp.Infrastructure.Secrets;

public class AzureKeyVaultSecretManager : ISecretManager
{
    private readonly SecretClient _secretClient;

    public AzureKeyVaultSecretManager(Uri keyVaultUri, TokenCredential credential)
    {
        _secretClient = new SecretClient(keyVaultUri, credential);
    }

    public async Task<string?> GetSecretAsync(string secretName, CancellationToken cancellationToken = default)
    {
        var response = await _secretClient.GetSecretAsync(secretName, cancellationToken: cancellationToken);
        return response.Value.Value;
    }
}
