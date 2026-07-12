using System.Collections.Concurrent;
using Zyp.Application;
using Zyp.Application.Interfaces;

namespace Zyp.Infrastructure.Caching;

public class InMemoryRedirectCache : IRedirectCache
{
    private readonly ConcurrentDictionary<string, string> _cache = new();

    public Task<string?> GetLongUrlAsync(string shortCode, CancellationToken cancellationToken = default)
    {
        var cacheKey = GetCacheKey(shortCode);
        return Task.FromResult(_cache.TryGetValue(cacheKey, out var longUrl) ? longUrl : null);
    }

    public Task SetLongUrlAsync(string shortCode, string longUrl, CancellationToken cancellationToken = default)
    {
        _cache[GetCacheKey(shortCode)] = longUrl;
        return Task.CompletedTask;
    }

    private static string GetCacheKey(string shortCode) =>
        $"{UrlShorteningConstants.RedirectCacheKeyPrefix}{shortCode}";
}
