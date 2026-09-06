# Guia: Modelagem de Dados (Definitions)

Como desenhar as "tabelas" do jogo. No template, o banco é o `GameDatabase.asset`, e cada tipo de `Definition` é uma tabela. Este guia traduz boas práticas de modelagem de banco (normalização, chaves, constraints) para o mundo de ScriptableObjects — o resumo operacional vive em `.claude/rules/scriptableobject.md`.

## O mapa mental (banco relacional → template)

| Conceito de banco | Aqui | Exemplo real |
|---|---|---|
| Tabela | classe `<X>Definition` | `HealthDefinition` |
| Coluna | campo `[SerializeField] private` + getter | `maxHealth`, `regenPerSecond` |
| Linha (registro) | arquivo `.asset` em `_Project/Data/Definitions/<Modulo>/` | `Health_Dummy.asset` |
| Chave primária | `id` no formato `modulo.nome_snake`, único no database | `health.dummy` |
| Chave estrangeira | campo serializado tipado apontando para outra `Definition` | — |
| Constraint / CHECK | `[Min]`, `OnValidate`, `DatabaseValidator` | `[Min(1f)] maxHealth` |
| SELECT por chave | `database.Get<T>(id)` / `TryGet<T>` / `GetAll<T>` | `Get<HealthDefinition>("health.dummy")` |
| Migração de schema | mudança na classe + `[FormerlySerializedAs]` | ver regra 7 |

## As regras de modelagem

### 1. Um fato vive em UM lugar (a "normalização" daqui)

Nenhum valor de gameplay existe em duas Definitions. Se dois tipos precisam do mesmo bloco de dados, **extraia uma Definition própria e referencie** — não copie os campos.

Exemplo hipotético: se inimigo e jogador têm vida, os dois **referenciam** uma `HealthDefinition`; nunca cada um carrega seu próprio `maxHealth` duplicado. Balancear vida = editar um asset, não caçar cópias.

### 2. Relação fixa usa referência tipada, não id em string

A "foreign key" daqui é o campo serializado tipado (exemplo hipotético de um consumidor):

```csharp
[SerializeField] private HealthDefinition health;
```

O editor só aceita o tipo certo, mostra a referência no Inspector e o validador pega nulo — constraint de graça. Id em string (`database.Get<T>("health.dummy")`) é **só** para lookup dinâmico: spawn por id, save, debug. String como relação fixa é FK sem constraint — quebra silenciosamente.

### 3. Uma tabela por conceito

Cada Definition modela **um** conceito do jogo, com nome de domínio (`HealthDefinition`, não `StatsGeraisDefinition`). Sinal clássico de macarrão: campo que só faz sentido para metade dos assets do tipo — divida em dois tipos, ou extraia a parte comum (regra 1).

### 4. Composição em vez de herança

- Variação de **conteúdo** (grunt tem 50 de vida, boss tem 500) = outra linha, isto é, outro `.asset` do mesmo tipo.
- Variação de **estrutura** (boss também tem fases) = compor: referenciar outra Definition com o bloco novo.
- Herança de Definition só quando o comportamento realmente especializa — árvore profunda de herança de dados é o macarrão orientado a objetos.

### 5. Coluna atômica, com unidade no nome

Um campo guarda **um** valor, e o nome carrega a unidade: `regenPerSecond`, não `regen`; `cooldownSeconds`, não `cd`. Nunca dois valores codificados numa string (`"10;fire"`) — isso é coluna não-atômica, o pecado original de todo banco bagunçado.

### 6. Não persista o que dá para calcular

Valor derivável de outros campos (dano por segundo = dano ÷ cooldown) é **propriedade calculada ou conta na simulação**, nunca um campo serializado — campo derivado dessincroniza na primeira edição, igual coluna calculada gravada em banco.

### 7. Renomear coluna sem perder os dados

O Unity casa campo ↔ asset pelo **nome**. Renomear campo serializado sem cuidado zera o valor em todos os `.asset` existentes. Sempre (exemplo hipotético — se `regenPerSecond` tivesse nascido como `regen`):

```csharp
using UnityEngine.Serialization;

[SerializeField, FormerlySerializedAs("regen")] private float regenPerSecond;
```

Depois que os assets forem re-salvos pelo editor, o atributo pode sair.

### 8. Estado NUNCA vira tabela

Vida **atual**, cooldown **restante**, posição — isso é estado de simulação, não dado. Estado não vira Definition, não vira `.asset`, não entra no database (pilares 1 e 2). A dupla "config na tabela / valor corrente na memória" é a separação que impede a variável duplicada.

## E o save (persistência de estado)?

Ainda não existe — nada no template grava em disco, de propósito (sem gameplay, sem o que salvar). Quando o primeiro jogo derivado precisar, o desenho já decorre das regras acima:

- Save = **snapshot do estado da simulação + ids das Definitions** (`health.dummy`) — nunca cópia dos valores delas. Ao carregar, `database.Get<T>(id)` reidrata a parte estática. Zero duplicação entre save e database, por construção.
- JSON em `Application.persistentDataPath`, com campo de **versão** para migração de saves antigos.
- `PlayerPrefs` só para preferências pequenas (volume, idioma) — nunca estado de jogo. `BinaryFormatter` nunca (inseguro e deprecado).
- O sistema nasce via `/tdd`: o snapshot é C# puro, testável sem editor.

## Checklist ao criar ou alterar uma Definition

- [ ] O valor novo já não existe em outra Definition? (regra 1)
- [ ] Relações fixas são referências tipadas; string id só em lookup dinâmico
- [ ] Campos atômicos, com unidade no nome; nada derivável serializado
- [ ] Renomeação usou `[FormerlySerializedAs]`
- [ ] Nenhum estado disfarçado de dado
