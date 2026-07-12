using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Zyp.Api.Contracts;
using Zyp.Application.Interfaces;
using Zyp.Application.Models;
using Zyp.Infrastructure.Analytics;
using Zyp.Tests.Support;

namespace Zyp.Tests.Integration;

public class ClickAnalyticsProcessingTests
{
    private ZypWebApplicationFactory _factory = null!;
    private HttpClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _factory = new ZypWebApplicationFactory();
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [TearDown]
    public void TearDown()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    [Test]
    public async Task ProcessClickEventsAsync_UpdatesClickCount_AfterBatchProcessing()
    {
        var longUrl = $"https://example.com/batch-analytics/{Guid.NewGuid()}";
        var createResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = longUrl
        });
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var created = await createResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();

        await _client.GetAsync($"/{created!.ShortUrl}");
        await _client.GetAsync($"/{created.ShortUrl}");
        await _client.GetAsync($"/{created.ShortUrl}");

        var publisher = _factory.Services.GetRequiredService<InMemoryClickAnalyticsPublisher>();
        Assert.That(publisher.PublishedEvents, Has.Count.EqualTo(3));

        using var scope = _factory.Services.CreateScope();
        var processor = scope.ServiceProvider.GetRequiredService<IClickAnalyticsProcessor>();
        await processor.ProcessClickEventsAsync(publisher.PublishedEvents.ToArray());

        var analyticsResponse = await _client.GetAsync($"/api/urls/{created.ShortUrl}/analytics");
        var analytics = await analyticsResponse.Content.ReadFromJsonAsync<UrlAnalyticsApiResponse>();

        Assert.That(analyticsResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(analytics!.ClickCount, Is.EqualTo(3));
    }

    [Test]
    public async Task ProcessClickEventsAsync_ConsolidatesDuplicateShortCodes_InSingleBatch()
    {
        var firstLongUrl = $"https://example.com/batch-one/{Guid.NewGuid()}";
        var secondLongUrl = $"https://example.com/batch-two/{Guid.NewGuid()}";

        var firstCreateResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = firstLongUrl
        });
        var secondCreateResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = secondLongUrl
        });

        var firstCreated = await firstCreateResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();
        var secondCreated = await secondCreateResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();

        await _client.GetAsync($"/{firstCreated!.ShortUrl}");
        await _client.GetAsync($"/{firstCreated.ShortUrl}");
        await _client.GetAsync($"/{secondCreated!.ShortUrl}");

        var batchEvents = new[]
        {
            new ClickAnalyticsEvent { ShortCode = firstCreated.ShortUrl, ClickedAtUtc = DateTime.UtcNow },
            new ClickAnalyticsEvent { ShortCode = firstCreated.ShortUrl, ClickedAtUtc = DateTime.UtcNow },
            new ClickAnalyticsEvent { ShortCode = secondCreated.ShortUrl, ClickedAtUtc = DateTime.UtcNow }
        };

        using var scope = _factory.Services.CreateScope();
        var processor = scope.ServiceProvider.GetRequiredService<IClickAnalyticsProcessor>();
        await processor.ProcessClickEventsAsync(batchEvents);

        var firstAnalyticsResponse = await _client.GetAsync($"/api/urls/{firstCreated.ShortUrl}/analytics");
        var secondAnalyticsResponse = await _client.GetAsync($"/api/urls/{secondCreated.ShortUrl}/analytics");
        var firstAnalytics = await firstAnalyticsResponse.Content.ReadFromJsonAsync<UrlAnalyticsApiResponse>();
        var secondAnalytics = await secondAnalyticsResponse.Content.ReadFromJsonAsync<UrlAnalyticsApiResponse>();

        Assert.That(firstAnalytics!.ClickCount, Is.EqualTo(2));
        Assert.That(secondAnalytics!.ClickCount, Is.EqualTo(1));
    }
}
