# Guia: Criando um Módulo

Passo a passo humano para criar uma mecânica nova. Com Claude Code, o comando `/novo-modulo <Nome>` executa este fluxo; este guia explica as decisões.

## 1. Isso é mesmo um módulo?

Faça três perguntas:

- A mecânica faria sentido em outro jogo? (vida, stamina, inventário → sim; "a cutscene do chefe 3" → não, é `_Project`)
- Dá para descrevê-la sem citar outra mecânica? (se "inventário de poções que curam" só existe colado no Health, comece simples e separe depois)
- Ela tem dados próprios? (quase sempre sim — e eles definem a `Definition`)

## 2. Nomeie

PascalCase, singular, o substantivo da mecânica: `Stamina`, `Inventory`, `Cooldown`. O nome vira pasta, asmdef (`GameBase.Modules.Stamina`), namespace e prefixo das classes.

## 3. Estruture

Copie a anatomia do Health (obrigatória, ver `.claude/rules/modulos.md`): `Runtime/` com asmdef referenciando só Core/Database, `Tests/EditMode` e `Tests/PlayMode` com seus asmdefs, `README.md` com as 9 seções.

## 4. Decida as 4 classes

- **Sempre**: `<Nome>` (simulação pura) e `<Nome>Definition` (dados + `Create()`).
- **`<Nome>Component`**: se a mecânica vive pendurada em GameObjects (vida num inimigo → sim; sistema global de quest → talvez não, pode viver no `GameBootstrap`).
- **`<Nome>View`**: só se há apresentação intrínseca à mecânica (barra de vida). UI complexa de jogo é view do jogo, não do módulo.
- **`Editor/`**: só com necessidade real de tooling (validação custom, inspector).

## 5. Desenvolva por TDD

Ordem: campos da `Definition` → primeiro teste vermelho da simulação → verde → próximo comportamento. Ver `docs/pilares/05-dod-tdd.md` e `/tdd`.

## 6. Feche

- `scripts/new-metas.ps1` (metas dos arquivos novos) e `scripts/run-tests.ps1 -Platform All`.
- Crie ao menos um `.asset` de exemplo em `_Project/Data/Definitions/<Nome>/` e colete no database.
- README completo. Quando quiser publicar: `/publicar-modulo <Nome>`.
