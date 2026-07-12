namespace Zyp.Application.Models;

public class UrlAnalyticsResult
{
    public bool IsSuccess { get; init; }
    public string? ShortUrl { get; init; }
    public string? LongUrl { get; init; }
    public long ClickCount { get; init; }
    public DateTime? CreatedAt { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public string? ErrorMessage { get; init; }

    public static UrlAnalyticsResult Success(
        string shortUrl,
        string longUrl,
        long clickCount,
        DateTime createdAt,
        DateTime? expiresAt) =>
        new()
        {
            IsSuccess = true,
            ShortUrl = shortUrl,
            LongUrl = longUrl,
            ClickCount = clickCount,
            CreatedAt = createdAt,
            ExpiresAt = expiresAt
        };

    public static UrlAnalyticsResult Failure(string errorMessage) =>
        new()
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
}
