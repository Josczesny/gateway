# Gateway de Pagamento

Projeto base em .NET 8 com camadas separadas e fluxo inicial de pagamento.

## Estrutura
- `Gateway.Api`: API REST (controllers, middleware, DI)
- `Gateway.Application`: casos de uso e contratos
- `Gateway.Core`: entidades e enums de dominio
- `Gateway.Infrastructure`: in-memory, criptografia, antifraude fake

## Documentacao
- `DOCS/API.md`
- `DOCS/ARCHITECTURE.md`
- `DOCS/SECURITY.md`

## Principais Endpoints
- `POST /api/transactions/authorize`
- `POST /api/transactions/{id}/capture`
- `POST /api/transactions/{id}/void`
- `POST /api/transactions/{id}/refund`
- `POST /api/pix`
- `POST /api/pix/{id}/confirm`

## Idempotencia
Use o header `Idempotency-Key`. Requisicoes com a mesma chave e payload retornam
o mesmo resultado. Payload diferente retorna `409`.

## Configuracao
No `appsettings.json`:
- `CardVault.EncryptionKeyBase64`
- `CardVault.EncryptionIvBase64`

Se nao for configurado, o ambiente usa chave de desenvolvimento.
