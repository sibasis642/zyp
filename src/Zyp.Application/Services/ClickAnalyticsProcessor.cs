using Zyp.Application.Interfaces;
using Zyp.Application.Models;

namespace Zyp.Application.Services;

public class ClickAnalyticsProcessor : IClickAnalyticsProcessor
{
    private readonly IUrlRepository _urlRepository;

    public ClickAnalyticsProcessor(IUrlRepository urlRepository)
    {
        _urlRepository = urlRepository;
    }

    public async Task ProcessClickEventsAsync(
        IReadOnlyCollection<ClickAnalyticsEvent> clickEvents,
        CancellationToken cancellationToken = default)
    {
        if (clickEvents.Count == 0)
        {
            return;
        }

        var consolidatedClickCounts = clickEvents
            .GroupBy(clickEvent => clickEvent.ShortCode)
            .ToDictionary(group => group.Key, group => group.Count());

        await _urlRepository.IncrementClickCountsAsync(consolidatedClickCounts, cancellationToken);
    }
}
