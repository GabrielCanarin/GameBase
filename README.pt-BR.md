# GameBase

[English](README.md) | **Português**

Template base em Unity 6 (URP, 3D) para desenvolvimento de jogos guiado por IA, com TDD e arquitetura modular. Este repositório é o ponto de partida dos jogos: clone, derive e desenvolva com as regras já codificadas para o assistente (Claude Code) seguir.

## Filosofia (os 6 pilares)

1. **Game Database — always start with the data**: valores de gameplay vivem em ScriptableObjects (`Definition`) catalogados no `GameDatabase.asset`, nunca no código.
2. **Simulation & View**: regras em classes C# puras testáveis; MonoBehaviours são adapters/views finos.
3. **Dealing With Time**: o tempo entra por um único funil (`SimulationLoop`/`ITickable`) — pause, timescale e testes determinísticos de graça.
4. **Reusable Systems & Glue**: cada mecânica é um módulo independente em `Assets/Modules/`, documentado e publicável.
5. **DOD + TDD**: dados separados de lógica; lógica nasce de teste vermelho.
6. **Performance by Default**: zero alocação por frame em hot path, pooling e referências cacheadas — o jogo nunca pesa por culpa do código.

Detalhes: `docs/arquitetura.md` e `docs/pilares/`.

## Requisitos

- **Unity 6000.5.7f1** (via Unity Hub)
- **Git LFS**: `git lfs install` após clonar — **neste template nenhum binário entra** (ver "Derivando um jogo"); o LFS já configurado no `.gitattributes` assume nos jogos derivados
- **UnityYAMLMerge** (merge inteligente de cenas/prefabs — configuração local, uma vez por máquina):

```powershell
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver "\"C:/Program Files/Unity/Hub/Editor/6000.5.7f1/Editor/Data/Tools/UnityYAMLMerge.exe\" merge -p %O %B %A %A"
```

## Começando

1. Clone (ou use como template) e abra a pasta no Unity Hub.
2. Abra `Assets/_Project/Scenes/Main.unity`.
3. Rode os testes: editor fechado, `powershell -ExecutionPolicy Bypass -File scripts/run-tests.ps1` (ou pelo Test Runner no editor). Tudo verde = ambiente ok.

## Estrutura

| Caminho | Propósito |
|---|---|
| `Assets/GameBase/` | Núcleo reutilizável (Core + Database) |
| `Assets/Modules/` | Módulos de mecânica — `Health/` é a referência viva |
| `Assets/_Project/` | O jogo: cenas, settings, dados, composição |
| `docs/` | Arquitetura, pilares e guias |
| `.claude/` | Rules por tipo de arquivo, commands e permissões do assistente |
| `scripts/` | `run-tests.ps1` (suíte via CLI), `new-metas.ps1` (gera `.meta`), `check-metas.ps1` (confere metas e binários) |

## Desenvolvendo com Claude Code

O `CLAUDE.md` orienta o assistente; as rules em `.claude/rules/` carregam automaticamente por tipo de arquivo. Comandos:

| Comando | Faz |
|---|---|
| `/tdd <feature>` | Fluxo red-green-refactor começando pelo dado |
| `/novo-modulo <Nome>` | Estrutura completa de módulo novo |
| `/novo-dado <Tipo> <nome>` | Instância de Definition registrada no database |
| `/rodar-testes [plataforma]` | Suíte via CLI com relatório de falhas |
| `/publicar-modulo <Nome>` | Checklist + arquivos UPM para publicação |

## Derivando um jogo

Importante: **este repositório template não recebe assets binários** (imagens, áudio, modelos) — o GitHub não permite marcar como template repositórios com conteúdo LFS. Arte vive nos jogos derivados, onde o LFS já configurado no `.gitattributes` assume automaticamente.

1. Novo repositório a partir deste template.
2. Renomeie produto/empresa em `ProjectSettings > Player`.
3. Desenvolva as mecânicas como módulos (`/novo-modulo`) e o específico do jogo em `_Project`.
4. Módulo maduro pode voltar para o template ou ser publicado (`/publicar-modulo`).

## Licença

[MIT](LICENSE) © 2026 Gabriel Canarin Salazar.
