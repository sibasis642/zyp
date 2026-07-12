using Zyp.Application.Models;

namespace Zyp.Application.Interfaces;

public interface IClickAnalyticsProcessor
{
    Task ProcessClickEventsAsync(
        IReadOnlyCollection<ClickAnalyticsEvent> clickEvents,
        CancellationToken cancellationToken = default);
}
