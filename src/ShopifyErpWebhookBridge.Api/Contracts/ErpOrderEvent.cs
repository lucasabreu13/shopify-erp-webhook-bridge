namespace ShopifyErpWebhookBridge.Api.Contracts;

public sealed record ErpOrderEvent(
    string WebhookId,
    string ExternalOrderId,
    string CustomerEmail,
    decimal Total,
    string Currency,
    DateTime ReceivedAtUtc,
    IReadOnlyList<ErpOrderLine> Lines);

public sealed record ErpOrderLine(string Sku, int Quantity, decimal UnitPrice, decimal LineTotal);
