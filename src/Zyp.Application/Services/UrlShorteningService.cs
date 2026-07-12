using Zyp.Application.Interfaces;
using Zyp.Application.Models;
using Zyp.Application.Validation;
using Zyp.Domain.Entities;

namespace Zyp.Application.Services;

public class UrlShorteningService : IUrlShorteningService
{
    private readonly IUrlRepository _urlRepository;
    private readonly IShortCodeGenerator _shortCodeGenerator;
    private readonly IRedirectCache _redirectCache;
    private readonly IClickAnalyticsPublisher _clickAnalyticsPublisher;

    public UrlShorteningService(
        IUrlRepository urlRepository,
        IShortCodeGenerator shortCodeGenerator,
        IRedirectCache redirectCache,
        IClickAnalyticsPublisher clickAnalyticsPublisher)
    {
        _urlRepository = urlRepository;
        _shortCodeGenerator = shortCodeGenerator;
        _redirectCache = redirectCache;
        _clickAnalyticsPublisher = clickAnalyticsPublisher;
    }

    public async Task<CreateShortUrlResult> CreateShortUrlAsync(
        CreateShortUrlRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!UrlValidator.IsValidLongUrl(request.LongUrl, out var longUrlError))
        {
            return CreateShortUrlResult.Failure(longUrlError);
        }

        var normalizedLongUrl = request.LongUrl.Trim();
        var existingUrl = await _urlRepository.GetByLongUrlAsync(normalizedLongUrl, cancellationToken);
        if (existingUrl is not null)
        {
            await _redirectCache.SetLongUrlAsync(
                existingUrl.ShortUrl,
                existingUrl.LongUrl,
                cancellationToken);

            return CreateShortUrlResult.Success(
                existingUrl.ShortUrl,
                existingUrl.LongUrl,
                existingUrl.CreatedAt,
                existingUrl.ExpiresAt);
        }

        for (var attempt = 0; attempt < UrlShorteningConstants.MaxCollisionRetries; attempt++)
        {
            var shortCode = _shortCodeGenerator.Generate();
            if (await _urlRepository.ShortCodeExistsAsync(shortCode, cancellationToken))
            {
                continue;
            }

            var url = new Url
            {
                Id = Guid.NewGuid(),
                ShortUrl = shortCode,
                LongUrl = normalizedLongUrl,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = null,
                ClickCount = 0
            };

            await _urlRepository.AddAsync(url, cancellationToken);
            await _redirectCache.SetLongUrlAsync(url.ShortUrl, url.LongUrl, cancellationToken);

            return CreateShortUrlResult.Success(
                url.ShortUrl,
                url.LongUrl,
                url.CreatedAt,
                url.ExpiresAt);
        }

        return CreateShortUrlResult.Failure(
            $"Unable to generate a unique short URL after {UrlShorteningConstants.MaxCollisionRetries} attempts.");
    }

    public async Task<RedirectResult> GetRedirectUrlAsync(
        string shortCode,
        CancellationToken cancellationToken = default)
    {
        if (!UrlValidator.IsValidShortCode(shortCode, out var validationError))
        {
            return RedirectResult.Failure(validationError);
        }

        var cachedLongUrl = await _redirectCache.GetLongUrlAsync(shortCode, cancellationToken);
        if (cachedLongUrl is not null)
        {
            await PublishClickAnalyticsAsync(shortCode, cancellationToken);
            return RedirectResult.Success(cachedLongUrl);
        }

        var url = await _urlRepository.GetByShortCodeAsync(shortCode, cancellationToken);
        if (url is null)
        {
            return RedirectResult.Failure("Short URL not found.");
        }

        if (url.ExpiresAt.HasValue && url.ExpiresAt.Value <= DateTime.UtcNow)
        {
            return RedirectResult.Failure("Short URL has expired.");
        }

        await _redirectCache.SetLongUrlAsync(shortCode, url.LongUrl, cancellationToken);
        await PublishClickAnalyticsAsync(shortCode, cancellationToken);

        return RedirectResult.Success(url.LongUrl);
    }

    private Task PublishClickAnalyticsAsync(string shortCode, CancellationToken cancellationToken) =>
        _clickAnalyticsPublisher.PublishClickAsync(
            new ClickAnalyticsEvent
            {
                ShortCode = shortCode,
                ClickedAtUtc = DateTime.UtcNow
            },
            cancellationToken);

    public async Task<UrlAnalyticsResult> GetAnalyticsAsync(
        string shortCode,
        CancellationToken cancellationToken = default)
    {
        if (!UrlValidator.IsValidShortCode(shortCode, out var validationError))
        {
            return UrlAnalyticsResult.Failure(validationError);
        }

        var url = await _urlRepository.GetByShortCodeAsync(shortCode, cancellationToken);
        if (url is null)
        {
            return UrlAnalyticsResult.Failure("Short URL not found.");
        }

        return UrlAnalyticsResult.Success(
            url.ShortUrl,
            url.LongUrl,
            url.ClickCount,
            url.CreatedAt,
            url.ExpiresAt);
    }
}
