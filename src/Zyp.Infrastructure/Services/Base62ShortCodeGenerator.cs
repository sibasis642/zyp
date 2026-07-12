using System.Security.Cryptography;
using Zyp.Application;
using Zyp.Application.Interfaces;

namespace Zyp.Infrastructure.Services;

public class Base62ShortCodeGenerator : IShortCodeGenerator
{
    private const string Base62Characters = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public string Generate()
    {
        Span<char> code = stackalloc char[UrlShorteningConstants.ShortCodeLength];

        for (var index = 0; index < UrlShorteningConstants.ShortCodeLength; index++)
        {
            var charIndex = RandomNumberGenerator.GetInt32(Base62Characters.Length);
            code[index] = Base62Characters[charIndex];
        }

        return new string(code);
    }
}
