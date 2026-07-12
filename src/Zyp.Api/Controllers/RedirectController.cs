using Microsoft.AspNetCore.Mvc;
using Zyp.Application.Interfaces;
using Zyp.Application.Validation;

namespace Zyp.Api.Controllers;

[ApiController]
public class RedirectController : ControllerBase
{
    private readonly IUrlShorteningService _urlShorteningService;

    public RedirectController(IUrlShorteningService urlShorteningService)
    {
        _urlShorteningService = urlShorteningService;
    }

    [HttpGet("favicon.ico")]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult IgnoreFavicon()
    {
        return NotFound();
    }

    [HttpGet("{shortCode}")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RedirectToLongUrl(string shortCode, CancellationToken cancellationToken)
    {
        if (IsIgnoredBrowserRequest(shortCode) ||
            !UrlValidator.IsValidShortCode(shortCode, out _))
        {
            return NotFound();
        }

        var result = await _urlShorteningService.GetRedirectUrlAsync(shortCode, cancellationToken);

        if (!result.IsSuccess)
        {
            if (result.ErrorMessage?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true ||
                result.ErrorMessage?.Contains("expired", StringComparison.OrdinalIgnoreCase) == true)
            {
                return NotFound(new { error = result.ErrorMessage });
            }

            return BadRequest(new { error = result.ErrorMessage });
        }

        return Redirect(result.LongUrl!);
    }

    private static bool IsIgnoredBrowserRequest(string shortCode) =>
        string.Equals(shortCode, "favicon.ico", StringComparison.OrdinalIgnoreCase);
}
