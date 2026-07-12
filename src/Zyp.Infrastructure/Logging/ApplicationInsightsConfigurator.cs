using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Zyp.Application.Interfaces;
using Zyp.Application.Logging;

namespace Zyp.Infrastructure.Logging;

public class ApplicationInsightsConfigurator : IApplicationInsightsConfigurator
{
    public bool IsEnabled(IHostEnvironment environment, IConfiguration configuration) =>
        LoggingConfigurationExtensions.ShouldUseApplicationInsights(
            environment,
            GetConnectionString(configuration));

    public string? GetConnectionString(IConfiguration configuration) =>
        configuration[LoggingConstants.ApplicationInsightsConnectionStringKey];
}
