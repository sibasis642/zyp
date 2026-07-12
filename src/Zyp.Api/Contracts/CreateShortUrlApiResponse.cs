namespace Zyp.Api.Contracts;

public class CreateShortUrlApiResponse
{
    public required string ShortUrl { get; set; }
    public required string LongUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
