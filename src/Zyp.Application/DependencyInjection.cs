using Microsoft.Extensions.DependencyInjection;
using Zyp.Application.Interfaces;
using Zyp.Application.Services;

namespace Zyp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUrlShorteningService, UrlShorteningService>();
        services.AddScoped<IClickAnalyticsProcessor, ClickAnalyticsProcessor>();
        return services;
    }

    public static IServiceCollection AddApplicationForAnalyticsConsumer(this IServiceCollection services)
    {
        services.AddScoped<IClickAnalyticsProcessor, ClickAnalyticsProcessor>();
        return services;
    }
}
