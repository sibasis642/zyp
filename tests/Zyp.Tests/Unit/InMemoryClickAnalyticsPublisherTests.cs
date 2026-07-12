using Zyp.Application.Models;
using Zyp.Infrastructure.Analytics;

namespace Zyp.Tests.Unit;

public class InMemoryClickAnalyticsPublisherTests
{
    [Test]
    public async Task PublishClickAsync_StoresEvent_ForLaterInspection()
    {
        var publisher = new InMemoryClickAnalyticsPublisher();
        var clickEvent = new ClickAnalyticsEvent
        {
            ShortCode = "abc1234",
            ClickedAtUtc = DateTime.UtcNow
        };

        await publisher.PublishClickAsync(clickEvent);

        Assert.That(publisher.PublishedEvents, Has.Count.EqualTo(1));
        Assert.That(publisher.PublishedEvents.First().ShortCode, Is.EqualTo("abc1234"));
    }
}
