using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Zyp.Application.Interfaces;

namespace Zyp.Infrastructure.Logging;

public static class LoggingConfigurationExtensions
{
    public static IServiceCollection AddZypLogging(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.AddSingleton<IApplicationInsightsConfigurator, ApplicationInsightsConfigurator>();

        var configurator = new ApplicationInsightsConfigurator();
        var useApplicationInsights = configurator.IsEnabled(environment, configuration);
        var connectionString = configurator.GetConnectionString(configuration);

        services.AddLogging(logging =>
        {
            if (useApplicationInsights)
            {
                logging.AddApplicationInsights();
            }
        });

        if (useApplicationInsights)
        {
            services.AddApplicationInsightsTelemetry(options =>
            {
                options.ConnectionString = connectionString;
            });
        }

        return services;
    }

    public static bool ShouldUseApplicationInsights(IHostEnvironment environment, string? connectionString) =>
        !environment.IsDevelopment() &&
        !environment.IsEnvironment("Testing") &&
        !string.IsNullOrWhiteSpace(connectionString);
}
