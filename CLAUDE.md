# GameBase — Template Unity para Desenvolvimento Guiado por IA

Template base (Unity 6000.5.7f1, URP, 3D) para derivar jogos. O desenvolvimento é guiado por TDD e por seis pilares de arquitetura. Este arquivo é o hub: as regras detalhadas estão em `.claude/rules/`, a filosofia em `docs/`.

## Os 6 pilares

1. **Game Database — ALWAYS START WITH THE DATA**: valor de gameplay nunca é hardcoded; vive em uma `Definition` (ScriptableObject) registrada no `GameDatabase.asset`. → `docs/pilares/01-game-database.md`
2. **Simulation & View**: regra de jogo vive em classe C# pura (testável sem editor); MonoBehaviour é adapter/view fino. → `docs/pilares/02-simulation-view.md`
3. **Dealing With Time**: simulação nunca lê `Time.deltaTime` direto; recebe `deltaTime` via `ITickable.Tick` do `SimulationLoop` (pause/timescale/determinismo). → `docs/pilares/03-dealing-with-time.md`
4. **Reusable Systems & Glue**: mecânicas viram módulos independentes em `Assets/Modules/`; glue desacoplada usa event channels. → `docs/pilares/04-reusable-systems.md`
5. **DOD + TDD**: dados separados de lógica; lógica de simulação NUNCA nasce sem um teste vermelho antes. → `docs/pilares/05-dod-tdd.md`
6. **Performance by Default**: limpo E leve — zero alocação por frame em hot path, referências cacheadas, pooling; otimização além disso só com Profiler. → `docs/pilares/06-performance.md`

## Mapa do repositório

| Caminho | Propósito |
|---|---|
| `Assets/GameBase/Core/` | Núcleo reutilizável: `SimulationLoop`, `ITickable`, `IClock`, event channels |
| `Assets/GameBase/Database/` | `GameDatabase`, `Definition`, `DefinitionId` (formato do id), validação e tooling de editor |
| `Assets/GameBase/TestUtilities/` | `SerializedField.Set` — injeta campos `[SerializeField]` em testes; só asmdefs de teste referenciam |
| `Assets/Modules/<Nome>/` | Um módulo de mecânica por pasta (Runtime + Tests + README). **Health é a referência viva** |
| `Assets/_Project/` | Específico do jogo derivado: cenas, settings, dados (`Data/`), scripts de composição |
| `Assets/_Project/Data/` | `GameDatabase.asset` + instâncias de Definition por módulo |
| `.claude/rules/` | Padrão de escrita por tipo de arquivo (carregadas automaticamente por glob) |
| `.claude/commands/` | Fluxos: `/tdd`, `/novo-modulo`, `/novo-dado`, `/rodar-testes`, `/publicar-modulo` |
| `docs/` | Arquitetura, pilares e guias |
| `scripts/` | `run-tests.ps1` (testes via CLI), `new-metas.ps1` (gera .meta que faltam) e `check-metas.ps1` (confere metas/binários antes do commit) |

## Regra de ouro

Antes de criar ou editar qualquer arquivo, siga a rule do tipo (elas carregam automaticamente ao tocar no tipo de arquivo; na dúvida leia em `.claude/rules/`): `csharp.md`, `performance.md`, `monobehaviour.md`, `scriptableobject.md`, `testes.md`, `asmdef.md`, `editor-scripts.md`, `cenas-e-prefabs.md`, `input-actions.md`, `modulos.md`, `markdown-docs.md`.

Na dúvida sobre como estruturar algo novo, **copie o padrão do módulo Health** (`Assets/Modules/Health/`).

## Fluxo TDD (obrigatório para lógica de simulação)

1. Comece pelo dado: crie/ajuste a `Definition` primeiro.
2. Escreva UM teste que falha (EditMode para lógica pura).
3. Rode e confirme o vermelho. 4. Implementação mínima. 5. Verde. 6. Refatore. 7. Repita.

Use `/tdd <descrição da feature>` para seguir o fluxo guiado.

## Como rodar testes

```powershell
powershell -ExecutionPolicy Bypass -File scripts/run-tests.ps1 -Platform All   # ou EditMode | PlayMode
```

- Exige o **editor Unity fechado** (o script detecta e avisa). Exit 0 = verde.
- Caminho do Unity: `UNITY_PATH` ou o padrão `C:\Program Files\Unity\Hub\Editor\6000.5.7f1\Editor\Unity.exe`.
- Falha de teste NUNCA se resolve enfraquecendo a asserção.
- Detalhes e troubleshooting: `docs/guias/rodando-testes.md`.

## Convenções rápidas

- Código C#, nomes e comentários em **inglês**; docs/rules/commits em **PT-BR**.
- Input: sempre o **Input System** (`.inputactions` em `_Project/Input/`; rule `input-actions.md`). Câmera: sempre **Cinemachine 3** (`Unity.Cinemachine`, controle por `Priority`; guia em `docs/guias/camera-cinemachine.md`).
- Namespace = nome do asmdef (exceção: asmdefs de teste usam rootNamespace `<Alvo>.Tests`). IDs de Definition: `modulo.nome_snake` (ex.: `health.dummy`). Como modelar Definitions sem duplicação: `docs/guias/modelagem-de-dados.md`.
- Comentário só quando necessário: no máximo 1–3 linhas no topo do arquivo; nada linha a linha.
- Arquivo criado fora do editor precisa de `.meta` antes do commit: rode `scripts/new-metas.ps1` (funciona com editor aberto ou fechado). Antes de commitar, `scripts/check-metas.ps1` precisa passar (exit 0).
- Referência serializada obrigatória ausente: falhe alto no `Awake` com mensagem que nomeia objeto e campo (ver `HealthComponent`). Ids de Definition são validados por `DefinitionId` — a suíte `Game.Tests.EditMode` valida o `GameDatabase.asset` real.

## Proibições

- Editar `.unity`/`.prefab` textualmente (use editor scripts via `-executeMethod` ou instrua o usuário).
- Hardcodar valores de gameplay (sempre `Definition` + `GameDatabase`).
- `static` mutável / singletons estáticos.
- `UnityEngine.Input` (o projeto usa Input System exclusivo — API legada lança exceção).
- Mover a Main Camera ou escrever camera controller próprio — câmera é Cinemachine 3 (atenção: API 3.x, `CinemachineCamera`, não os tutoriais 2.x).
- Commitar arquivo de `Assets/` sem `.meta`, deletar+recriar asset (perde GUID), mover asset sem mover o `.meta` junto.
- Instalar pacotes/frameworks sem perguntar ao usuário.
- Commitar asset binário (imagem, áudio, modelo) NESTE repositório template — binários viram LFS e o GitHub não permite template com LFS. Arte pertence aos jogos derivados (lá o LFS já configurado assume).
- C# 10+: sem file-scoped namespace, sem `required`; evite `init` (Unity 6 = C# 9).
- Alocação por frame em hot path: LINQ, `new` de coleção, closure, string em `Tick`/`Update`/handler frequente (ver `.claude/rules/performance.md`).
- `Instantiate`/`Destroy` em loop de gameplay — spawn frequente usa `ObjectPool<T>`.
