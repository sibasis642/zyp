using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.DependencyInjection;
using Zyp.Application.Analytics;
using Zyp.Application.Interfaces;
using Zyp.Infrastructure.Analytics;
using Zyp.Infrastructure.Caching;
using Zyp.Infrastructure.Data;
using Zyp.Infrastructure.Repositories;
using Zyp.Infrastructure.Services;

namespace Zyp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string redisConnectionString,
        string? serviceBusConnectionString,
        string clickAnalyticsQueueName)
    {
        services.AddDbContext<ZypDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnectionString;
        });

        services.AddSingleton<IRedirectCache, RedisRedirectCache>();
        services.AddScoped<IUrlRepository, UrlRepository>();
        services.AddSingleton<IShortCodeGenerator, Base62ShortCodeGenerator>();
        services.AddClickAnalyticsPublishing(serviceBusConnectionString, clickAnalyticsQueueName);

        return services;
    }

    public static IServiceCollection AddInfrastructureForAnalyticsConsumer(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ZypDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUrlRepository, UrlRepository>();

        return services;
    }

    public static IServiceCollection AddInfrastructureForTesting(this IServiceCollection services, string databaseName)
    {
        services.AddDbContext<ZypDbContext>(options =>
            options.UseInMemoryDatabase(databaseName));

        services.AddSingleton<IRedirectCache, InMemoryRedirectCache>();
        services.AddScoped<IUrlRepository, UrlRepository>();
        services.AddSingleton<IShortCodeGenerator, Base62ShortCodeGenerator>();
        services.AddClickAnalyticsPublishing(serviceBusConnectionString: null, clickAnalyticsQueueName: AnalyticsConstants.DefaultClickAnalyticsQueueName);

        return services;
    }

    private static IServiceCollection AddClickAnalyticsPublishing(
        this IServiceCollection services,
        string? serviceBusConnectionString,
        string clickAnalyticsQueueName)
    {
        if (string.IsNullOrWhiteSpace(serviceBusConnectionString))
        {
            services.AddSingleton<InMemoryClickAnalyticsPublisher>();
            services.AddSingleton<IClickAnalyticsPublisher>(sp =>
                sp.GetRequiredService<InMemoryClickAnalyticsPublisher>());
        }
        else
        {
            services.AddSingleton<IClickAnalyticsPublisher>(_ =>
                new AzureServiceBusClickAnalyticsPublisher(serviceBusConnectionString, clickAnalyticsQueueName));
        }

        return services;
    }
}
