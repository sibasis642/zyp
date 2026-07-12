using NSubstitute;
using Zyp.Application.Interfaces;
using Zyp.Application.Models;
using Zyp.Application.Services;
using Zyp.Domain.Entities;

namespace Zyp.Tests.Unit;

public class UrlShorteningServiceTests
{
    private IUrlRepository _urlRepository = null!;
    private IShortCodeGenerator _shortCodeGenerator = null!;
    private IRedirectCache _redirectCache = null!;
    private IClickAnalyticsPublisher _clickAnalyticsPublisher = null!;
    private UrlShorteningService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _urlRepository = Substitute.For<IUrlRepository>();
        _shortCodeGenerator = Substitute.For<IShortCodeGenerator>();
        _redirectCache = Substitute.For<IRedirectCache>();
        _clickAnalyticsPublisher = Substitute.For<IClickAnalyticsPublisher>();
        _service = new UrlShorteningService(
            _urlRepository,
            _shortCodeGenerator,
            _redirectCache,
            _clickAnalyticsPublisher);
    }

    [Test]
    public async Task CreateShortUrlAsync_ReturnsExistingShortUrl_WhenLongUrlAlreadyExists()
    {
        var existingUrl = new Url
        {
            Id = Guid.NewGuid(),
            ShortUrl = "abc1234",
            LongUrl = "https://example.com",
            CreatedAt = DateTime.UtcNow,
            ClickCount = 0
        };

        _urlRepository.GetByLongUrlAsync("https://example.com", Arg.Any<CancellationToken>())
            .Returns(existingUrl);

        var result = await _service.CreateShortUrlAsync(new CreateShortUrlRequest
        {
            LongUrl = "https://example.com"
        });

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.ShortUrl, Is.EqualTo("abc1234"));
        Assert.That(result.LongUrl, Is.EqualTo("https://example.com"));
        _shortCodeGenerator.DidNotReceive().Generate();
        await _redirectCache.Received(1).SetLongUrlAsync("abc1234", "https://example.com", Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task CreateShortUrlAsync_ReturnsFailure_WhenAllCollisionRetriesAreExhausted()
    {
        _urlRepository.GetByLongUrlAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((Url?)null);
        _shortCodeGenerator.Generate().Returns("collide");
        _urlRepository.ShortCodeExistsAsync("collide", Arg.Any<CancellationToken>())
            .Returns(true);

        var result = await _service.CreateShortUrlAsync(new CreateShortUrlRequest
        {
            LongUrl = "https://example.com/new"
        });

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("attempts"));
        _shortCodeGenerator.Received(5).Generate();
    }

    [Test]
    public async Task CreateShortUrlAsync_CreatesUrl_WhenCollisionIsResolvedOnRetry()
    {
        _urlRepository.GetByLongUrlAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((Url?)null);
        _shortCodeGenerator.Generate().Returns("taken01", "unique1");
        _urlRepository.ShortCodeExistsAsync("taken01", Arg.Any<CancellationToken>())
            .Returns(true);
        _urlRepository.ShortCodeExistsAsync("unique1", Arg.Any<CancellationToken>())
            .Returns(false);
        _urlRepository.AddAsync(Arg.Any<Url>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<Url>());

        var result = await _service.CreateShortUrlAsync(new CreateShortUrlRequest
        {
            LongUrl = "https://example.com/retry"
        });

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.ShortUrl, Is.EqualTo("unique1"));
        await _urlRepository.Received(1).AddAsync(
            Arg.Is<Url>(url => url.ShortUrl == "unique1" && url.LongUrl == "https://example.com/retry"),
            Arg.Any<CancellationToken>());
        await _redirectCache.Received(1).SetLongUrlAsync("unique1", "https://example.com/retry", Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GetRedirectUrlAsync_PublishesAnalytics_WhenCacheHit_WithoutUpdatingRepositoryClickCount()
    {
        _redirectCache.GetLongUrlAsync("abc1234", Arg.Any<CancellationToken>())
            .Returns("https://example.com/cached");

        var result = await _service.GetRedirectUrlAsync("abc1234");

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.LongUrl, Is.EqualTo("https://example.com/cached"));
        await _urlRepository.DidNotReceive().GetByShortCodeAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _urlRepository.DidNotReceive().IncrementClickCountAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _clickAnalyticsPublisher.Received(1).PublishClickAsync(
            Arg.Is<ClickAnalyticsEvent>(click => click.ShortCode == "abc1234"),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GetRedirectUrlAsync_PublishesAnalytics_WhenCacheMiss()
    {
        var url = new Url
        {
            Id = Guid.NewGuid(),
            ShortUrl = "abc1234",
            LongUrl = "https://example.com/target",
            CreatedAt = DateTime.UtcNow,
            ClickCount = 0
        };

        _redirectCache.GetLongUrlAsync("abc1234", Arg.Any<CancellationToken>())
            .Returns((string?)null);
        _urlRepository.GetByShortCodeAsync("abc1234", Arg.Any<CancellationToken>())
            .Returns(url);

        var result = await _service.GetRedirectUrlAsync("abc1234");

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.LongUrl, Is.EqualTo("https://example.com/target"));
        await _redirectCache.Received(1).SetLongUrlAsync("abc1234", "https://example.com/target", Arg.Any<CancellationToken>());
        await _urlRepository.DidNotReceive().IncrementClickCountAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _clickAnalyticsPublisher.Received(1).PublishClickAsync(
            Arg.Is<ClickAnalyticsEvent>(click => click.ShortCode == "abc1234"),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GetAnalyticsAsync_ReturnsClickCount_ForExistingShortUrl()
    {
        var url = new Url
        {
            Id = Guid.NewGuid(),
            ShortUrl = "abc1234",
            LongUrl = "https://example.com/target",
            CreatedAt = DateTime.UtcNow,
            ClickCount = 3
        };

        _urlRepository.GetByShortCodeAsync("abc1234", Arg.Any<CancellationToken>())
            .Returns(url);

        var result = await _service.GetAnalyticsAsync("abc1234");

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.ClickCount, Is.EqualTo(3));
        Assert.That(result.ShortUrl, Is.EqualTo("abc1234"));
    }
}
