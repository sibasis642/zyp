using Microsoft.Extensions.Configuration;
using Zyp.Application.Interfaces;

namespace Zyp.Infrastructure.Secrets;

public class ConfigurationSecretManager : ISecretManager
{
    private readonly IConfiguration _configuration;

    public ConfigurationSecretManager(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<string?> GetSecretAsync(string secretName, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_configuration[secretName]);
    }
}
