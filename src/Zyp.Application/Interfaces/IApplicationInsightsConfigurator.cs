using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Zyp.Application.Interfaces;

public interface IApplicationInsightsConfigurator
{
    bool IsEnabled(IHostEnvironment environment, IConfiguration configuration);

    string? GetConnectionString(IConfiguration configuration);
}
