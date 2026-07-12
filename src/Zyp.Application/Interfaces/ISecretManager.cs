namespace Zyp.Application.Interfaces;

public interface ISecretManager
{
    Task<string?> GetSecretAsync(string secretName, CancellationToken cancellationToken = default);
}
