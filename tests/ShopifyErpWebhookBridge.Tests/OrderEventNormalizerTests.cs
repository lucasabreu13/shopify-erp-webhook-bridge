using ShopifyErpWebhookBridge.Api.Contracts;
using ShopifyErpWebhookBridge.Api.Services;
using Xunit;

namespace ShopifyErpWebhookBridge.Tests;

public sealed class OrderEventNormalizerTests
{
    [Fact]
    public void Normalize_CleansCustomerAndSkuFields()
    {
        var normalizer = new OrderEventNormalizer();
        var webhook = new ShopifyOrderWebhook(
            "evt-1",
            "order-1",
            "CLIENTE@EXAMPLE.COM ",
            200m,
            "brl",
            [new ShopifyLineItem(" ring-001 ", 2, 100m)]);

        var normalized = normalizer.Normalize(webhook);

        Assert.Equal("cliente@example.com", normalized.CustomerEmail);
        Assert.Equal("RING-001", normalized.Lines.Single().Sku);
        Assert.Equal(200m, normalized.Lines.Single().LineTotal);
    }
}
