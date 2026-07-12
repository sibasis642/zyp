using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Zyp.Api.Contracts;
using Zyp.Application.Interfaces;
using Zyp.Application.Models;

namespace Zyp.Api.Controllers;

[ApiController]
[Route("api/urls")]
public class UrlsController : ControllerBase
{
    private readonly IUrlShorteningService _urlShorteningService;

    public UrlsController(IUrlShorteningService urlShorteningService)
    {
        _urlShorteningService = urlShorteningService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateShortUrlApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateShortUrl(
        [FromBody] CreateShortUrlApiRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = await _urlShorteningService.CreateShortUrlAsync(
            new CreateShortUrlRequest
            {
                LongUrl = request.LongUrl
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            if (result.ErrorMessage?.Contains("attempts", StringComparison.OrdinalIgnoreCase) == true)
            {
                return Conflict(new { error = result.ErrorMessage });
            }

            return BadRequest(new { error = result.ErrorMessage });
        }

        return CreatedAtAction(
            nameof(GetAnalytics),
            new { shortCode = result.ShortUrl },
            new CreateShortUrlApiResponse
            {
                ShortUrl = result.ShortUrl!,
                LongUrl = result.LongUrl!,
                CreatedAt = result.CreatedAt!.Value,
                ExpiresAt = result.ExpiresAt
            });
    }

    [HttpGet("{shortCode}/analytics")]
    [ProducesResponseType(typeof(UrlAnalyticsApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAnalytics(string shortCode, CancellationToken cancellationToken)
    {
        var result = await _urlShorteningService.GetAnalyticsAsync(shortCode, cancellationToken);

        if (!result.IsSuccess)
        {
            if (result.ErrorMessage?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
            {
                return NotFound(new { error = result.ErrorMessage });
            }

            return BadRequest(new { error = result.ErrorMessage });
        }

        return Ok(new UrlAnalyticsApiResponse
        {
            ShortUrl = result.ShortUrl!,
            LongUrl = result.LongUrl!,
            ClickCount = result.ClickCount,
            CreatedAt = result.CreatedAt!.Value,
            ExpiresAt = result.ExpiresAt
        });
    }
}
