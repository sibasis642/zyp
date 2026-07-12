using Zyp.Api.Controllers;
using Zyp.Application;
using Zyp.Application.Analytics;
using Zyp.Infrastructure;
using Zyp.Infrastructure.Logging;
using Zyp.Infrastructure.Secrets;

namespace Zyp.Api;

public partial class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Configuration.AddZypKeyVault(builder.Environment, builder.Configuration);
        builder.Services.AddSecretManagement(builder.Configuration, builder.Environment);
        builder.Services.AddZypLogging(builder.Configuration, builder.Environment);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddApplication();

        if (builder.Environment.IsEnvironment("Testing"))
        {
            var testDatabaseName = builder.Configuration["TestDatabaseName"] ?? "ZypTestDb";
            builder.Services.AddInfrastructureForTesting(testDatabaseName);
        }
        else
        {
            builder.Services.AddInfrastructure(
                builder.Configuration.GetConnectionString("DefaultConnection")
                ?? "Server=(localdb)\\mssqllocaldb;Database=ZypDb;Trusted_Connection=True;TrustServerCertificate=True",
                builder.Configuration.GetConnectionString("Redis")
                ?? "localhost:6379",
                builder.Configuration.GetConnectionString("ServiceBus"),
                builder.Configuration[AnalyticsConstants.ClickAnalyticsQueueNameKey]
                ?? AnalyticsConstants.DefaultClickAnalyticsQueueName);
        }

        var app = builder.Build();
        var shouldEnableSwagger = app.Environment.IsDevelopment();

        if (shouldEnableSwagger)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();
    }
}

public partial class Program;
