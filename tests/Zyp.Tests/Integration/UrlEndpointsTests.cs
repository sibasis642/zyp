using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Zyp.Api.Contracts;
using Zyp.Infrastructure.Analytics;
using Zyp.Tests.Support;

namespace Zyp.Tests.Integration;

public class UrlEndpointsTests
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
    public async Task CreateShortUrl_ReturnsCreatedResponse_WithSevenCharacterCode()
    {
        var longUrl = $"https://example.com/{Guid.NewGuid()}";

        var response = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = longUrl
        });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var body = await response.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();
        Assert.That(body, Is.Not.Null);
        Assert.That(body!.ShortUrl, Has.Length.EqualTo(7));
        Assert.That(body.LongUrl, Is.EqualTo(longUrl));
    }

    [Test]
    public async Task CreateShortUrl_ReturnsSameShortUrl_WhenDuplicateLongUrlIsSubmitted()
    {
        var longUrl = $"https://example.com/duplicate/{Guid.NewGuid()}";

        var firstResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = longUrl
        });
        var firstBody = await firstResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();

        var secondResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = longUrl
        });
        var secondBody = await secondResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();

        Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(firstBody!.ShortUrl, Is.EqualTo(secondBody!.ShortUrl));
    }

    [Test]
    public async Task Redirect_Returns302_ToLongUrl()
    {
        var longUrl = $"https://example.com/redirect/{Guid.NewGuid()}";
        var createResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = longUrl
        });
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var created = await createResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();

        var redirectResponse = await _client.GetAsync($"/{created!.ShortUrl}");

        Assert.That(redirectResponse.StatusCode, Is.EqualTo(HttpStatusCode.Redirect));
        Assert.That(redirectResponse.Headers.Location?.ToString(), Is.EqualTo(longUrl));
    }

    [Test]
    public async Task Redirect_PublishesAsyncAnalytics_WithoutSynchronouslyUpdatingClickCount()
    {
        var longUrl = $"https://example.com/analytics/{Guid.NewGuid()}";
        var createResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = longUrl
        });
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var created = await createResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();

        await _client.GetAsync($"/{created!.ShortUrl}");
        await _client.GetAsync($"/{created.ShortUrl}");

        var publisher = GetClickAnalyticsPublisher();
        var analyticsResponse = await _client.GetAsync($"/api/urls/{created.ShortUrl}/analytics");
        var analytics = await analyticsResponse.Content.ReadFromJsonAsync<UrlAnalyticsApiResponse>();

        Assert.That(analyticsResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(analytics!.ClickCount, Is.EqualTo(0));
        Assert.That(publisher.PublishedEvents, Has.Count.EqualTo(2));
        Assert.That(publisher.PublishedEvents.All(click => click.ShortCode == created.ShortUrl), Is.True);
    }

    [Test]
    public async Task Redirect_UsesCache_OnSubsequentRequests_AndPublishesAnalyticsEachTime()
    {
        var longUrl = $"https://example.com/cache/{Guid.NewGuid()}";
        var createResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = longUrl
        });
        var created = await createResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();

        var firstRedirect = await _client.GetAsync($"/{created!.ShortUrl}");
        var secondRedirect = await _client.GetAsync($"/{created.ShortUrl}");

        Assert.That(firstRedirect.StatusCode, Is.EqualTo(HttpStatusCode.Redirect));
        Assert.That(secondRedirect.StatusCode, Is.EqualTo(HttpStatusCode.Redirect));
        Assert.That(firstRedirect.Headers.Location?.ToString(), Is.EqualTo(longUrl));
        Assert.That(secondRedirect.Headers.Location?.ToString(), Is.EqualTo(longUrl));

        var publisher = GetClickAnalyticsPublisher();
        Assert.That(publisher.PublishedEvents, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task CreateShortUrl_ReturnsBadRequest_ForInvalidUrl()
    {
        var response = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = "not-a-valid-url"
        });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task FaviconRequest_ReturnsNotFound_AndIsIgnored()
    {
        var response = await _client.GetAsync("/favicon.ico");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task FaviconRequest_DoesNotPublishAnalytics_WhenShortUrlExists()
    {
        var longUrl = $"https://example.com/favicon/{Guid.NewGuid()}";
        var createResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = longUrl
        });
        var created = await createResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();

        await _client.GetAsync("/favicon.ico");
        await _client.GetAsync($"/{created!.ShortUrl}");

        var publisher = GetClickAnalyticsPublisher();
        Assert.That(publisher.PublishedEvents, Has.Count.EqualTo(1));
        Assert.That(publisher.PublishedEvents.Single().ShortCode, Is.EqualTo(created.ShortUrl));
    }

    [Test]
    public async Task ConcurrentRedirects_PublishAnalyticsEvents_ForEachRedirect()
    {
        var longUrl = $"https://example.com/concurrent/{Guid.NewGuid()}";
        var createResponse = await _client.PostAsJsonAsync("/api/urls", new CreateShortUrlApiRequest
        {
            LongUrl = longUrl
        });
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var created = await createResponse.Content.ReadFromJsonAsync<CreateShortUrlApiResponse>();
        Assert.That(created, Is.Not.Null);

        const int redirectCount = 50;
        var redirectTasks = Enumerable.Range(0, redirectCount)
            .Select(_ => _client.GetAsync($"/{created!.ShortUrl}"))
            .ToArray();

        await Task.WhenAll(redirectTasks);

        var publisher = GetClickAnalyticsPublisher();
        Assert.That(publisher.PublishedEvents, Has.Count.EqualTo(redirectCount));
        Assert.That(publisher.PublishedEvents.All(click => click.ShortCode == created.ShortUrl), Is.True);
    }

    private InMemoryClickAnalyticsPublisher GetClickAnalyticsPublisher() =>
        _factory.Services.GetRequiredService<InMemoryClickAnalyticsPublisher>();
}
