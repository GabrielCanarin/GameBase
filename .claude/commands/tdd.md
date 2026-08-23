---
description: Desenvolve uma feature pelo fluxo TDD (dado → teste vermelho → verde → refatora)
argument-hint: "<descrição da feature>"
---

Desenvolva pelo fluxo TDD: **$ARGUMENTS**

Fluxo obrigatório:

1. **Identifique o módulo/asmdef alvo.** Mecânica nova = módulo novo (`/novo-modulo`). Extensão de mecânica existente = módulo existente.
2. **COMECE PELO DADO.** Antes de qualquer lógica: quais valores de gameplay a feature envolve? Crie/altere a `<X>Definition` primeiro (ver `.claude/rules/scriptableobject.md`). Nenhum número chumbado em código.
3. **Escreva UM teste que falha** descrevendo o próximo comportamento (ver `.claude/rules/testes.md`; EditMode para lógica pura).
4. **Confirme o vermelho**: `powershell -ExecutionPolicy Bypass -File scripts/run-tests.ps1 -Platform EditMode` (se o editor estiver aberto, peça ao usuário para rodar pelo Test Runner e reportar).
5. **Implementação mínima** que faz o teste passar — nada além.
6. **Confirme o verde** (mesma execução).
7. **Refatore** mantendo verde (nomes, duplicação, simplicidade).
8. **Repita** do passo 3 até a feature completa. Ao final, rode a suíte inteira (`-Platform All`).

Regras:
- Lógica de simulação NUNCA nasce sem teste vermelho antes.
- Um comportamento por ciclo — não escreva cinco testes de uma vez.
- Se descobrir design ruim no meio, pare, refatore no verde, continue.
