# API do Gateway

Base URL: `http://localhost:5144`

## Autorizacao de Cartao
`POST /api/transactions/authorize`

```json
{
  "amount": 120.00,
  "currency": "BRL",
  "cardNumber": "4111111111111111",
  "cardHolderName": "Cliente Teste",
  "expMonth": 12,
  "expYear": 2030,
  "cvv": "123",
  "captureMode": "Automatic",
  "captureAmount": 120.00,
  "fingerprint": "fp-123",
  "ipAddress": "127.0.0.1",
  "fraudDecisionHint": "Approve",
  "webhookUrl": "https://example.com/webhook",
  "merchantReference": "pedido-123"
}
```

Resposta:
```json
{
  "transactionId": "guid",
  "status": "Captured",
  "amount": 120.0,
  "currency": "BRL",
  "capturedAmount": 120.0,
  "refundedAmount": 0.0,
  "paymentMethod": "Card",
  "cardToken": "token",
  "cardLast4": "1111",
  "cardExpMonth": 12,
  "cardExpYear": 2030,
  "createdAt": "2026-01-19T17:39:55.0305919+00:00",
  "updatedAt": "2026-01-19T17:39:55.0306483+00:00"
}
```

## Captura
`POST /api/transactions/{id}/capture`

```json
{ "amount": 60.00 }
```

## Cancelamento (Void)
`POST /api/transactions/{id}/void`

```json
{ "webhookUrl": "https://example.com/webhook" }
```

## Estorno (Refund)
`POST /api/transactions/{id}/refund`

```json
{ "amount": 10.00, "reason": "Cliente solicitou" }
```

## Pix Criar
`POST /api/pix`

```json
{
  "amount": 75.50,
  "currency": "BRL",
  "customerName": "Cliente Pix",
  "customerDocument": "00000000000"
}
```

Resposta:
```json
{
  "transactionId": "guid",
  "status": "Pending",
  "amount": 75.5,
  "currency": "BRL",
  "payload": "PIX|...",
  "qrCode": "base64",
  "createdAt": "2026-01-19T17:39:55.0666813+00:00"
}
```

## Pix Confirmar
`POST /api/pix/{id}/confirm`

```json
{ "providerReference": "bank-123" }
```

## Idempotencia
Use o header `Idempotency-Key`. Requisicoes iguais retornam a mesma resposta.
Reutilizar a chave com payload diferente retorna `409`.
