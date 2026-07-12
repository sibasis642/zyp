namespace Zyp.Application.Validation;

public static class UrlValidator
{
    public static bool IsValidLongUrl(string? longUrl, out string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(longUrl))
        {
            errorMessage = "Long URL is required.";
            return false;
        }

        if (!Uri.TryCreate(longUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            errorMessage = "Long URL must be a valid absolute HTTP or HTTPS URL.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    public static bool IsValidShortCode(string? shortCode, out string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(shortCode))
        {
            errorMessage = "Short URL code is required.";
            return false;
        }

        if (shortCode.Length != UrlShorteningConstants.ShortCodeLength)
        {
            errorMessage = $"Short URL code must be exactly {UrlShorteningConstants.ShortCodeLength} characters.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }
}
