# Shopify ERP Webhook Bridge

Ponte de integracao para receber webhooks de e-commerce, validar assinatura, normalizar o payload e preparar eventos para consumo por um ERP.

Lucas Abreu Pedro criou este projeto para demonstrar C#, ASP.NET Core, REST API, integracao de sistemas, JSON, e-commerce, Clean Code e testes automatizados.

## O que o projeto demonstra

- Endpoint de webhook em ASP.NET Core.
- Validacao de assinatura HMAC.
- Normalizacao de pedidos para contrato interno.
- Idempotencia por `webhook_id`.
- Separacao entre contratos, seguranca, normalizacao e armazenamento.
- Testes unitarios com xUnit.
- Pipeline GitHub Actions.

## Endpoints

```text
GET  /health
POST /webhooks/shopify/orders-paid
GET  /events
```

## Como rodar

```bash
dotnet restore
dotnet test
dotnet run --project src/ShopifyErpWebhookBridge.Api
```

## Exemplo de payload

```json
{
  "webhook_id": "evt_1001",
  "order_id": "450789469",
  "customer_email": "cliente@example.com",
  "total_price": 249.90,
  "currency": "BRL",
  "line_items": [
    { "sku": "RING-001", "quantity": 2, "price": 124.95 }
  ]
}
```

## Cenario de portfolio

Este projeto representa um problema comum em e-commerce: integrar uma loja online ao ERP mantendo rastreabilidade, validacao de origem e contrato de dados limpo para o time operacional.
