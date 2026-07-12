namespace Zyp.Application.Models;

public class RedirectResult
{
    public bool IsSuccess { get; init; }
    public string? LongUrl { get; init; }
    public string? ErrorMessage { get; init; }

    public static RedirectResult Success(string longUrl) =>
        new()
        {
            IsSuccess = true,
            LongUrl = longUrl
        };

    public static RedirectResult Failure(string errorMessage) =>
        new()
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
}
