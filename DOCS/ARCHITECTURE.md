# Arquitetura

## Camadas
- `Gateway.Api`: Controllers, middleware, composicao de dependencias.
- `Gateway.Application`: casos de uso e contratos.
- `Gateway.Core`: dominio (entidades, enums, value objects).
- `Gateway.Infrastructure`: adaptadores (in-memory, criptografia, antifraude fake).

## Fluxos
1. **Autorizacao**: antifraude -> tokenizacao -> autorizacao -> status.
2. **Captura**: valida saldo capturavel -> captura -> atualiza status.
3. **Void**: valida status autorizado -> anula.
4. **Refund**: valida capturado -> estorna parcial/total.
5. **Pix**: cria payload + QR -> confirma -> status `Paid`.

## Idempotencia
Implementada via header `Idempotency-Key`, com hash do payload em memoria.

## Observabilidade
Middleware de auditoria registra timestamp, ator (X-Api-Key), path, status e IP.
