using Zyp.Application.Models;

namespace Zyp.Application.Interfaces;

public interface IClickAnalyticsPublisher
{
    Task PublishClickAsync(ClickAnalyticsEvent clickEvent, CancellationToken cancellationToken = default);
}
