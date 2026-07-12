using System.ComponentModel.DataAnnotations;

namespace Zyp.Api.Contracts;

public class CreateShortUrlApiRequest
{
    [Required(ErrorMessage = "Long URL is required.")]
    [Url(ErrorMessage = "Long URL must be a valid absolute HTTP or HTTPS URL.")]
    public required string LongUrl { get; set; }
}
