namespace Zyp.Api.Contracts;

public class UrlAnalyticsApiResponse
{
    public required string ShortUrl { get; set; }
    public required string LongUrl { get; set; }
    public long ClickCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
