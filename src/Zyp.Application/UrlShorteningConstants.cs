namespace Zyp.Application;

public static class UrlShorteningConstants
{
    public const int ShortCodeLength = 7;
    public const int MaxCollisionRetries = 5;
    public const string RedirectCacheKeyPrefix = "zyp:redirect:";
    public static readonly TimeSpan RedirectCacheTtl = TimeSpan.FromHours(24);
}
