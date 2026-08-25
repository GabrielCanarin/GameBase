---
description: Cria a estrutura de um novo módulo de mecânica em Assets/Modules
argument-hint: "<NomeEmPascalCase>"
---

Crie um novo módulo de mecânica chamado: **$ARGUMENTS**

Pré-requisitos: nome em PascalCase, singular, descrevendo a mecânica (ex.: `Stamina`, `Inventory`). Se `Assets/Modules/$ARGUMENTS/` já existe, pare e avise.

Passos (siga `.claude/rules/modulos.md`; o Health é a referência viva):

1. Crie a árvore:
   - `Assets/Modules/$ARGUMENTS/Runtime/GameBase.Modules.$ARGUMENTS.asmdef` (modelo em `.claude/rules/asmdef.md`; refs: `GameBase.Core`, `GameBase.Database`)
   - `Assets/Modules/$ARGUMENTS/Tests/EditMode/GameBase.Modules.$ARGUMENTS.Tests.EditMode.asmdef`
   - `Assets/Modules/$ARGUMENTS/Tests/PlayMode/GameBase.Modules.$ARGUMENTS.Tests.PlayMode.asmdef` (modelos em `.claude/rules/testes.md`)
2. Crie `README.md` com as 9 seções obrigatórias (ordem em `.claude/rules/modulos.md`), preenchendo o que já se sabe e marcando o resto com `TODO`.
3. Pergunte ao usuário quais são os primeiros comportamentos da mecânica, se ainda não estiverem claros.
4. Desenvolva via fluxo `/tdd`: `$ARGUMENTS Definition` (dados primeiro) → classe de simulação `$ARGUMENTS` com o primeiro teste vermelho → verde → siga.
5. Gere os `.meta` (`powershell -ExecutionPolicy Bypass -File scripts/new-metas.ps1`) e confira com `scripts/check-metas.ps1`.
6. Rode a suíte: `scripts/run-tests.ps1 -Platform All`.

Checklist final antes de commitar:
- [ ] Compila e testes verdes
- [ ] Nenhuma referência a outro módulo
- [ ] README sem seções vazias (TODOs só onde combinado)
- [ ] Todos os arquivos com `.meta`
