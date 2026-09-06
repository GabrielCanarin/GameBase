---
description: Roda a suíte de testes via Unity CLI e reporta falhas
argument-hint: "[EditMode|PlayMode|All]"
---

Rode a suíte de testes do projeto e reporte o resultado.

Plataforma pedida: `$ARGUMENTS` (se vazio, use `All`).

1. Execute:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/run-tests.ps1 -Platform <plataforma>
```

2. Se o script abortar porque o editor Unity está aberto, peça ao usuário para fechá-lo e pare.
3. Com resultado em mãos, reporte: total, passados, falhados por plataforma.
4. Para cada falha, mostre o nome completo do teste e a mensagem, e proponha a correção **no código de produção** seguindo o fluxo TDD.

Regras:
- Detalhes do script e troubleshooting: `docs/guias/rodando-testes.md`.
- NUNCA enfraqueça ou remova uma asserção para o teste passar.
- NUNCA marque teste com `[Ignore]` para "resolver" falha.
- Se a falha revelar teste errado (expectativa incorreta de verdade), explique o porquê antes de alterar o teste.
