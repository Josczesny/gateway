# Seguranca

## Dados sensiveis
- CVV nunca persistido.
- PAN armazenado com criptografia AES-256 (vault).

## Transporte
- TLS 1.2+ via HTTPS do ASP.NET Core.

## Auditoria
- Logs imutaveis (stdout) com timestamp, ator, acao e IP.

## Boas praticas recomendadas
- Use chaves reais no `appsettings.json` (base64).
- Rotacione chaves periodicamente.
- Restrinja IPs e habilite WAF na borda.
