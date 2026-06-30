using ShopifyErpWebhookBridge.Api.Contracts;
using ShopifyErpWebhookBridge.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(new WebhookSecret(builder.Configuration["WebhookSecret"] ?? "local-development-secret"));
builder.Services.AddSingleton<HmacSignatureValidator>();
builder.Services.AddSingleton<WebhookEventStore>();
builder.Services.AddSingleton<OrderEventNormalizer>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "shopify-erp-webhook-bridge" }));

app.MapGet("/events", (WebhookEventStore store) => Results.Ok(store.List()));

app.MapPost("/webhooks/shopify/orders-paid", async (
    HttpRequest httpRequest,
    ShopifyOrderWebhook payload,
    HmacSignatureValidator validator,
    OrderEventNormalizer normalizer,
    WebhookEventStore store) =>
{
    using var reader = new StreamReader(httpRequest.Body);
    var rawBody = await reader.ReadToEndAsync();
    var signature = httpRequest.Headers["X-Shopify-Hmac-Sha256"].ToString();

    if (!validator.IsValid(rawBody, signature))
    {
        return Results.Unauthorized();
    }

    var normalized = normalizer.Normalize(payload);
    var stored = store.TryAdd(normalized);

    return stored
        ? Results.Accepted($"/events/{normalized.WebhookId}", normalized)
        : Results.Conflict(new { error = "Webhook already processed", normalized.WebhookId });
});

app.Run();

public partial class Program;
