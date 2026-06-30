using ShopifyErpWebhookBridge.Api.Contracts;

namespace ShopifyErpWebhookBridge.Api.Services;

public sealed class OrderEventNormalizer
{
    public ErpOrderEvent Normalize(ShopifyOrderWebhook webhook)
    {
        if (webhook.LineItems.Count == 0)
        {
            throw new InvalidOperationException("Order webhook must contain at least one line item.");
        }

        return new ErpOrderEvent(
            webhook.WebhookId,
            webhook.OrderId,
            webhook.CustomerEmail.Trim().ToLowerInvariant(),
            webhook.TotalPrice,
            webhook.Currency.ToUpperInvariant(),
            DateTime.UtcNow,
            webhook.LineItems.Select(item => new ErpOrderLine(
                item.Sku.Trim().ToUpperInvariant(),
                item.Quantity,
                item.Price,
                item.Quantity * item.Price)).ToList());
    }
}
