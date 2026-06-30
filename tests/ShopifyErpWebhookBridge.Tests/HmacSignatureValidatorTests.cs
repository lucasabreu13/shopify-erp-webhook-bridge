using ShopifyErpWebhookBridge.Api.Services;
using Xunit;

namespace ShopifyErpWebhookBridge.Tests;

public sealed class HmacSignatureValidatorTests
{
    [Fact]
    public void IsValid_AcceptsMatchingSignature()
    {
        var validator = new HmacSignatureValidator(new WebhookSecret("secret"));
        var body = "{\"order_id\":\"1001\"}";
        var signature = validator.Sign(body);

        Assert.True(validator.IsValid(body, signature));
    }

    [Fact]
    public void IsValid_RejectsDifferentSignature()
    {
        var validator = new HmacSignatureValidator(new WebhookSecret("secret"));

        Assert.False(validator.IsValid("{\"order_id\":\"1001\"}", "invalid"));
    }
}
