namespace Zyp.Domain.Entities;

public class Url
{
    public Guid Id { get; set; }
    public required string ShortUrl { get; set; }
    public required string LongUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public long ClickCount { get; set; }
}
