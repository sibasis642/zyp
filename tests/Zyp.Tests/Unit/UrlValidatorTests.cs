using Zyp.Application;
using Zyp.Application.Validation;

namespace Zyp.Tests.Unit;

public class UrlValidatorTests
{
    [Test]
    public void IsValidLongUrl_ReturnsFalse_WhenUrlIsMissing()
    {
        var isValid = UrlValidator.IsValidLongUrl(null, out var errorMessage);

        Assert.That(isValid, Is.False);
        Assert.That(errorMessage, Is.EqualTo("Long URL is required."));
    }

    [Test]
    public void IsValidLongUrl_ReturnsFalse_WhenUrlIsNotAbsoluteHttpOrHttps()
    {
        var isValid = UrlValidator.IsValidLongUrl("not-a-url", out var errorMessage);

        Assert.That(isValid, Is.False);
        Assert.That(errorMessage, Is.EqualTo("Long URL must be a valid absolute HTTP or HTTPS URL."));
    }

    [TestCase("https://example.com")]
    [TestCase("http://example.com/path")]
    public void IsValidLongUrl_ReturnsTrue_ForValidUrls(string longUrl)
    {
        var isValid = UrlValidator.IsValidLongUrl(longUrl, out var errorMessage);

        Assert.That(isValid, Is.True);
        Assert.That(errorMessage, Is.Empty);
    }

    [Test]
    public void IsValidShortCode_ReturnsFalse_WhenLengthIsInvalid()
    {
        var isValid = UrlValidator.IsValidShortCode("abc", out var errorMessage);

        Assert.That(isValid, Is.False);
        Assert.That(errorMessage, Is.EqualTo($"Short URL code must be exactly {UrlShorteningConstants.ShortCodeLength} characters."));
    }
}
