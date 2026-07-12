namespace Zyp.Application.Models;

public class CreateShortUrlResult
{
    public bool IsSuccess { get; init; }
    public string? ShortUrl { get; init; }
    public string? LongUrl { get; init; }
    public DateTime? CreatedAt { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public string? ErrorMessage { get; init; }

    public static CreateShortUrlResult Success(string shortUrl, string longUrl, DateTime createdAt, DateTime? expiresAt) =>
        new()
        {
            IsSuccess = true,
            ShortUrl = shortUrl,
            LongUrl = longUrl,
            CreatedAt = createdAt,
            ExpiresAt = expiresAt
        };

    public static CreateShortUrlResult Failure(string errorMessage) =>
        new()
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
}
