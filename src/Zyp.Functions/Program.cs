using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Zyp.Application;
using Zyp.Application.Analytics;
using Zyp.Infrastructure;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices((context, services) =>
    {
        services.AddApplicationForAnalyticsConsumer();

        var connectionString = context.Configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\mssqllocaldb;Database=ZypDb;Trusted_Connection=True;TrustServerCertificate=True";

        services.AddInfrastructureForAnalyticsConsumer(connectionString);
    })
    .Build();

host.Run();
