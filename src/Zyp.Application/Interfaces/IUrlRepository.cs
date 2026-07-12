using Zyp.Domain.Entities;

namespace Zyp.Application.Interfaces;

public interface IUrlRepository
{
    Task<Url?> GetByShortCodeAsync(string shortCode, CancellationToken cancellationToken = default);
    Task<Url?> GetByLongUrlAsync(string longUrl, CancellationToken cancellationToken = default);
    Task<bool> ShortCodeExistsAsync(string shortCode, CancellationToken cancellationToken = default);
    Task<Url> AddAsync(Url url, CancellationToken cancellationToken = default);
    Task IncrementClickCountAsync(string shortCode, CancellationToken cancellationToken = default);
    Task IncrementClickCountsAsync(
        IReadOnlyDictionary<string, int> clickCountsByShortCode,
        CancellationToken cancellationToken = default);
}
