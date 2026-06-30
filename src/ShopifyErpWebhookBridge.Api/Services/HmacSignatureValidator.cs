using System.Security.Cryptography;
using System.Text;

namespace ShopifyErpWebhookBridge.Api.Services;

public sealed class HmacSignatureValidator(WebhookSecret secret)
{
    public bool IsValid(string rawBody, string signature)
    {
        if (string.IsNullOrWhiteSpace(signature))
        {
            return false;
        }

        var expected = Sign(rawBody);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected),
            Encoding.UTF8.GetBytes(signature));
    }

    public string Sign(string rawBody)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret.Value));
        return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(rawBody)));
    }
}
