# Pilar 1 — Game Database: ALWAYS START WITH THE DATA

## Problema

Valores de gameplay espalhados por código (`health = 100`), por prefabs e por cenas viram um jogo impossível de balancear: ninguém sabe onde um número vive, mudar exige recompilar, e designer não toca em nada sem programador.

## Solução no template

Todo valor de gameplay vive em uma **`Definition`** (ScriptableObject) registrada no **`GameDatabase.asset`**:

- `Definition` (`Assets/GameBase/Database/Runtime/Definition.cs`): base de todo dado estático, com `id` único (`modulo.nome_snake`).
- `GameDatabase` — catálogo único, indexado por id, com `Get<T>`, `TryGet<T>` e `GetAll<T>`. `Initialize()` valida (id vazio, duplicado, referência nula) e **falha alto** na inicialização, não silenciosamente no meio do jogo.
- Tooling: inspector com **Collect All Definitions**/**Validate**; `DefinitionCollector.CollectAndValidate` roda em CI/batch.

"Always start with the data" é ordem de trabalho: ao criar qualquer feature, defina primeiro o dado (quais campos, quais unidades), depois a simulação que o consome.

## Como aplicar

1. Feature nova → primeiro pergunte "quais números/configurações isso tem?" → crie/estenda a `<X>Definition`. Como desenhar campos e relações sem duplicação (a "modelagem das tabelas"): `docs/guias/modelagem-de-dados.md`.
2. Instâncias: `/novo-dado <Tipo> <nome>` → `.asset` em `_Project/Data/Definitions/<Modulo>/` → coletar no database.
3. Código consome via referência serializada no Inspector (caminho primário) ou `database.Get<XDefinition>("modulo.id")` (lookup dinâmico: saves, spawn por id, debug).
4. A simulação recebe valores primitivos no construtor (via `Create()`) — não segura o SO.

## Exemplo no repo

`HealthDefinition` (maxHealth, regenPerSecond) → `Health_Dummy.asset` (`id: health.dummy`) → registrado em `GameDatabase.asset` → `HealthComponent` cria a simulação com `definition.Create()`.

## Erros comuns

- "É só um numerozinho" — não existe. Numerozinho chumbado hoje é o balanceamento impossível de amanhã.
- Guardar **estado** em SO (vida atual, cooldown restante): SO é dado estático; estado vive na simulação.
- Ids inventados na hora sem padrão: sempre `modulo.nome_snake`, validado pelo database.
- Migrar para JSON/planilha "por precaução": ScriptableObject cobre até jogos médios; se um dia precisar, a fronteira `Definition` isola a migração.
