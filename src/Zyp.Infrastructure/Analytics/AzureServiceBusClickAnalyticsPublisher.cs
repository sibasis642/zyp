using System.Collections.Concurrent;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Zyp.Application.Interfaces;
using Zyp.Application.Models;

namespace Zyp.Infrastructure.Analytics;

public class AzureServiceBusClickAnalyticsPublisher : IClickAnalyticsPublisher, IAsyncDisposable
{
    private readonly ServiceBusSender _sender;
    private readonly ServiceBusClient _client;

    public AzureServiceBusClickAnalyticsPublisher(string connectionString, string queueName)
    {
        _client = new ServiceBusClient(connectionString);
        _sender = _client.CreateSender(queueName);
    }

    public async Task PublishClickAsync(ClickAnalyticsEvent clickEvent, CancellationToken cancellationToken = default)
    {
        var messageBody = JsonSerializer.Serialize(clickEvent);
        var message = new ServiceBusMessage(messageBody)
        {
            ContentType = "application/json"
        };

        await _sender.SendMessageAsync(message, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await _sender.DisposeAsync();
        await _client.DisposeAsync();
    }
}
