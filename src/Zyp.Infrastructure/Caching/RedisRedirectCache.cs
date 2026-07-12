using Microsoft.Extensions.Caching.Distributed;
using Zyp.Application;
using Zyp.Application.Interfaces;

namespace Zyp.Infrastructure.Caching;

public class RedisRedirectCache : IRedirectCache
{
    private readonly IDistributedCache _cache;

    public RedisRedirectCache(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<string?> GetLongUrlAsync(string shortCode, CancellationToken cancellationToken = default)
    {
        var cachedValue = await _cache.GetStringAsync(GetCacheKey(shortCode), cancellationToken);
        return string.IsNullOrWhiteSpace(cachedValue) ? null : cachedValue;
    }

    public Task SetLongUrlAsync(string shortCode, string longUrl, CancellationToken cancellationToken = default)
    {
        return _cache.SetStringAsync(
            GetCacheKey(shortCode),
            longUrl,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = UrlShorteningConstants.RedirectCacheTtl
            },
            cancellationToken);
    }

    private static string GetCacheKey(string shortCode) =>
        $"{UrlShorteningConstants.RedirectCacheKeyPrefix}{shortCode}";
}
