# Checklist do Gateway

## Modulo Transacional (Core)
- [x] Autorizacao de cartao (RF01)
- [x] Captura total/parcial (RF02)
- [x] Captura automatica e tardia (RF03)
- [x] Cancelamento (Void) de autorizacao (RF04)
- [x] Estorno total/parcial (RF05)
- [x] Pix: payload e QR dinamico + confirmacao (RF06)

## Modulo de Seguranca e Dados (Compliance)
- [x] Tokenizacao (RF08)
- [x] CVV nao persistido (RNF01)
- [x] PAN criptografado AES-256 (RNF01/RNF02)
- [x] TLS 1.2+ (RNF02) - habilitado via HTTPS do ASP.NET Core
- [x] Idempotencia (RNF04)

## Modulo de Integracao (Developer Experience)
- [x] API REST JSON (RF09)
- [x] Webhooks (RF10) - stub com log
- [ ] Ambiente sandbox isolado (RF12)
- [ ] Dashboard administrativo (RF11)

## Arquitetura e Qualidade (SLA)
- [x] Operacoes atomicas (RNF05) - in-memory com atualizacao unica
- [ ] Performance < 200ms (RNF08) - medir com testes
- [ ] Alta disponibilidade (RNF07) - arquitetura externa
- [x] Auditoria de logs (RNF06)
