using Zyp.Application.Models;

namespace Zyp.Application.Interfaces;

public interface IUrlShorteningService
{
    Task<CreateShortUrlResult> CreateShortUrlAsync(CreateShortUrlRequest request, CancellationToken cancellationToken = default);
    Task<RedirectResult> GetRedirectUrlAsync(string shortCode, CancellationToken cancellationToken = default);
    Task<UrlAnalyticsResult> GetAnalyticsAsync(string shortCode, CancellationToken cancellationToken = default);
}
