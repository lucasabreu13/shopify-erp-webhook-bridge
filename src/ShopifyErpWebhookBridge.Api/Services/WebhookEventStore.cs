using System.Collections.Concurrent;
using ShopifyErpWebhookBridge.Api.Contracts;

namespace ShopifyErpWebhookBridge.Api.Services;

public sealed class WebhookEventStore
{
    private readonly ConcurrentDictionary<string, ErpOrderEvent> events = new();

    public bool TryAdd(ErpOrderEvent orderEvent)
    {
        return events.TryAdd(orderEvent.WebhookId, orderEvent);
    }

    public IReadOnlyCollection<ErpOrderEvent> List()
    {
        return events.Values.OrderByDescending(item => item.ReceivedAtUtc).ToList();
    }
}
