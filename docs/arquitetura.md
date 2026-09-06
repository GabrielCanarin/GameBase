# Arquitetura do GameBase

Visão geral em uma página. Detalhes de cada pilar em `docs/pilares/`.

## Camadas

```
Definition (dado, ScriptableObject)      "o QUE a coisa é"     GameDatabase.asset
        │ Create()
        ▼
Simulação (classe C# pura)               "as REGRAS"           testada em EditMode
        │ eventos C# (Action<T>)
        ▼
Component (MonoBehaviour adapter fino)   "a PONTE"             cria e registra no runner
        │ referência direta
        ▼
View (MonoBehaviour de apresentação)     "o VISUAL"            assina eventos, nunca decide
```

- O dado desce (Definition → simulação via `Create()`).
- A informação de mudança sobe (simulação → view via eventos).
- A view **nunca** altera regra; o dado **nunca** conhece a view.

## Grafo de assemblies

```
GameBase.Core ──────────┐
GameBase.Database ──────┼──► GameBase.Modules.<X> ──► Game (─► Game.Editor)
      │                 │
      └── *.Editor / *.Tests.* pendurados no seu alvo
```

Regras: Core e Database não dependem de nada; módulo depende só de Core/Database; módulo nunca depende de módulo; `Game` amarra tudo (composition root).

## Ciclo de vida em runtime

1. Cena `Main.unity` carrega o GameObject `GameSystems`.
2. `GameBootstrap.Awake` (execution order -100) chama `GameDatabase.Initialize()` — valida ids e indexa. Dado inválido = exceção imediata, não bug silencioso.
3. `SimulationRunner.Update` chama `SimulationLoop.Tick(Time.deltaTime)` — o único ponto onde o tempo da Unity entra na simulação.
4. Cada `<X>Component` ativo mantém sua simulação registrada no loop.

## Decisões registradas

| Questão | Decisão | Motivo |
|---|---|---|
| Formato de id | `string` `modulo.nome_snake` | Legível, estável para saves, sem recompilar (enum) nem ilegível (GUID) |
| Eventos | `Action<T>` na simulação; event channel SO só sem referência natural | Testável e rastreável; channel global vira spaghetti invisível |
| View ↔ simulação | Humble Object (Component cria e possui a simulação) | Idiomático Unity + TDD real sem framework |
| Database | ScriptableObjects | Inspector, versionável, sem parsing em runtime; modelagem em `docs/guias/modelagem-de-dados.md` |
| asmdef | Referência por nome, nunca GUID | IA/humano editam como texto simples |
| DI | Composition root manual (`GameBootstrap`) | Sem framework: menos magia, mais rastreável |
| Cenas/prefabs | Nunca editados textualmente | Grafo de fileIDs frágil; ver rule cenas-e-prefabs |
| Performance | Higiene baseline sempre (zero aloc/frame, pooling); otimização profunda só com Profiler | Jogo não pesa por culpa do código, sem sacrificar clareza |
| Input | Input System exclusivo (API legada desligada) | Rebinding, multi-device, integração com Cinemachine |
| Câmera | Cinemachine 3 (`CinemachineCamera` + Brain, controle por Priority) | Nunca reimplementar câmera na mão; ver `docs/guias/camera-cinemachine.md` |

## Pegadinhas do ambiente

- **Metas**: todo arquivo de `Assets/` tem `.meta` com GUID; commitar sem meta ou recriar asset quebra referências. `scripts/new-metas.ps1` gera os que faltam; `scripts/check-metas.ps1` confere antes do commit.
- **SO em play mode (editor)**: mudanças em SO persistem no asset — por isso Definition é somente leitura e estado vive na simulação.
- **Testes por CLI**: exigem editor fechado; `-runTests` é incompatível com `-quit` (ver `docs/guias/rodando-testes.md`).
- **C# 9**: Unity 6 não aceita file-scoped namespace/`required`.
- **Input System exclusivo**: `UnityEngine.Input` lança exceção.
