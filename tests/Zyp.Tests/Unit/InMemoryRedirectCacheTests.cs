using Zyp.Infrastructure.Caching;

namespace Zyp.Tests.Unit;

public class InMemoryRedirectCacheTests
{
    [Test]
    public async Task SetLongUrlAsync_StoresValue_ThatCanBeRetrieved()
    {
        var cache = new InMemoryRedirectCache();

        await cache.SetLongUrlAsync("abc1234", "https://example.com/target");

        var longUrl = await cache.GetLongUrlAsync("abc1234");

        Assert.That(longUrl, Is.EqualTo("https://example.com/target"));
    }

    [Test]
    public async Task GetLongUrlAsync_ReturnsNull_WhenShortCodeIsNotCached()
    {
        var cache = new InMemoryRedirectCache();

        var longUrl = await cache.GetLongUrlAsync("missing");

        Assert.That(longUrl, Is.Null);
    }
}
