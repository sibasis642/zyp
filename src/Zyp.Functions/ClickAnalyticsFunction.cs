using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Zyp.Application.Analytics;
using Zyp.Application.Interfaces;
using Zyp.Application.Models;

namespace Zyp.Functions;

public class ClickAnalyticsFunction
{
    private readonly IClickAnalyticsProcessor _clickAnalyticsProcessor;
    private readonly ILogger<ClickAnalyticsFunction> _logger;

    public ClickAnalyticsFunction(
        IClickAnalyticsProcessor clickAnalyticsProcessor,
        ILogger<ClickAnalyticsFunction> logger)
    {
        _clickAnalyticsProcessor = clickAnalyticsProcessor;
        _logger = logger;
    }

    [Function(nameof(ProcessClickAnalyticsBatch))]
    public async Task ProcessClickAnalyticsBatch(
        [ServiceBusTrigger(
            $"%{AnalyticsConstants.ClickAnalyticsQueueNameKey}%",
            Connection = AnalyticsConstants.ServiceBusConnectionStringKey,
            IsBatched = true)]
        ServiceBusReceivedMessage[] messages,
        FunctionContext context)
    {
        if (messages.Length == 0)
        {
            return;
        }

        var clickEvents = new List<ClickAnalyticsEvent>(messages.Length);

        foreach (var message in messages)
        {
            var clickEvent = JsonSerializer.Deserialize<ClickAnalyticsEvent>(message.Body.ToString());
            if (clickEvent is null || string.IsNullOrWhiteSpace(clickEvent.ShortCode))
            {
                _logger.LogWarning("Skipping invalid click analytics message with id {MessageId}", message.MessageId);
                continue;
            }

            clickEvents.Add(clickEvent);
        }

        if (clickEvents.Count == 0)
        {
            return;
        }

        await _clickAnalyticsProcessor.ProcessClickEventsAsync(clickEvents, context.CancellationToken);

        _logger.LogInformation(
            "Processed {MessageCount} click analytics messages as {EventCount} consolidated updates",
            messages.Length,
            clickEvents.Count);
    }
}
