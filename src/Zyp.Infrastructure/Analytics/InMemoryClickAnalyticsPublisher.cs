using System.Collections.Concurrent;
using Zyp.Application.Interfaces;
using Zyp.Application.Models;

namespace Zyp.Infrastructure.Analytics;

public class InMemoryClickAnalyticsPublisher : IClickAnalyticsPublisher
{
    private readonly ConcurrentBag<ClickAnalyticsEvent> _publishedEvents = new();

    public IReadOnlyCollection<ClickAnalyticsEvent> PublishedEvents => _publishedEvents.ToArray();

    public Task PublishClickAsync(ClickAnalyticsEvent clickEvent, CancellationToken cancellationToken = default)
    {
        _publishedEvents.Add(clickEvent);
        return Task.CompletedTask;
    }

    public void Clear() => _publishedEvents.Clear();
}
