namespace Zyp.Application.Analytics;

public static class AnalyticsConstants
{
    public const string ServiceBusConnectionStringKey = "ConnectionStrings:ServiceBus";
    public const string ClickAnalyticsQueueNameKey = "ServiceBus:ClickAnalyticsQueueName";
    public const string DefaultClickAnalyticsQueueName = "click-analytics";
}
