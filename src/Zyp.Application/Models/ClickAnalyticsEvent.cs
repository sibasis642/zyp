namespace Zyp.Application.Models;

public class ClickAnalyticsEvent
{
    public required string ShortCode { get; init; }
    public DateTime ClickedAtUtc { get; init; }
}
