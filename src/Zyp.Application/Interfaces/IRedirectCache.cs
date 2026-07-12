namespace Zyp.Application.Interfaces;

public interface IRedirectCache
{
    Task<string?> GetLongUrlAsync(string shortCode, CancellationToken cancellationToken = default);
    Task SetLongUrlAsync(string shortCode, string longUrl, CancellationToken cancellationToken = default);
}
