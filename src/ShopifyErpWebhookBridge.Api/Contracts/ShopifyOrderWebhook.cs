using System.Text.Json.Serialization;

namespace ShopifyErpWebhookBridge.Api.Contracts;

public sealed record ShopifyOrderWebhook(
    [property: JsonPropertyName("webhook_id")] string WebhookId,
    [property: JsonPropertyName("order_id")] string OrderId,
    [property: JsonPropertyName("customer_email")] string CustomerEmail,
    [property: JsonPropertyName("total_price")] decimal TotalPrice,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("line_items")] List<ShopifyLineItem> LineItems);

public sealed record ShopifyLineItem(
    [property: JsonPropertyName("sku")] string Sku,
    [property: JsonPropertyName("quantity")] int Quantity,
    [property: JsonPropertyName("price")] decimal Price);
