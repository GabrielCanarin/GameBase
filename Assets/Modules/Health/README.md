# Módulo Health

Sistema de vida reutilizável: dano, cura, morte e regeneração ao longo do tempo. É também o **módulo de referência** do template — todo módulo novo deve seguir exatamente esta estrutura.

## Arquitetura

| Classe | Papel |
|---|---|
| `Health` | Simulação pura (C# sem UnityEngine). Todo o estado e as regras vivem aqui. Testada em EditMode. |
| `HealthDefinition` | Dado estático (`Definition` do GameDatabase): vida máxima e regeneração. Fábrica da simulação via `Create()`. |
| `HealthComponent` | Adapter fino (MonoBehaviour): cria a simulação no primeiro acesso a `Health` (ou no `Awake`) e a registra no `SimulationRunner` enquanto ativo. Expõe `TakeDamage`/`Heal`. |
| `HealthBarView` | View: assina `Health.Changed` e escala um transform de preenchimento. Nenhuma regra de jogo. |

Fluxo: `HealthDefinition` (dado) → `Health` (simulação) → eventos C# → `HealthBarView` (apresentação).

## Dependências

- `GameBase.Core` (`ITickable`, `SimulationRunner`)
- `GameBase.Database` (`Definition`)

## Uso rápido

1. Crie um asset de dado: `Assets > Create > GameBase > Health > Health Definition` em `Assets/_Project/Data/Definitions/Health/`, preencha `id` (ex.: `health.boss`), vida máxima e regeneração.
2. Registre no `GameDatabase.asset` (botão **Collect All Definitions**).
3. Adicione `HealthComponent` ao GameObject e arraste a definition e o `SimulationRunner` da cena.
4. Opcional: adicione `HealthBarView` apontando para o `HealthComponent` e um transform de fill.

Consumo por código:

```csharp
var definition = database.Get<HealthDefinition>("health.boss");
var health = definition.Create();
health.Died += OnBossDied;
```

## API pública

| Membro | Descrição |
|---|---|
| `Health(float maxHealth, float regenPerSecond = 0)` | Cria a simulação cheia de vida. Lança exceção para max ≤ 0 ou regen < 0. |
| `Current` / `Max` / `RegenPerSecond` / `IsDead` | Estado atual (somente leitura). |
| `TakeDamage(float)` | Aplica dano (clamp em 0). Ignorado se morto. Lança exceção se negativo. |
| `Heal(float)` | Cura (clamp em `Max`). Ignorado se morto — morte é permanente para este módulo. |
| `Tick(float deltaTime)` | Regenera `RegenPerSecond * deltaTime`. Chamado pelo `SimulationLoop`. |
| `Changed(float)` | Evento: novo valor de `Current` após qualquer mudança. |
| `Damaged(float)` | Evento: quantidade de dano solicitada. |
| `Died()` | Evento: disparado uma única vez ao morrer. |

## Dados (`HealthDefinition`)

| Campo | Significado | Unidade |
|---|---|---|
| `maxHealth` | Vida máxima e inicial | pontos (≥ 1) |
| `regenPerSecond` | Regeneração passiva | pontos/segundo (≥ 0) |

## Testes

- `Tests/EditMode`: regras da simulação (`HealthTests`) e fábrica (`HealthDefinitionTests`) — rodam sem cena.
- `Tests/PlayMode`: integração com `SimulationRunner` e view (`HealthComponentTests`, `HealthBarViewTests`).
- Rodar: `scripts/run-tests.ps1` na raiz do projeto (com o editor fechado).

## Limitações e roadmap

- Morte é permanente (sem ressuscitar). Se um jogo precisar, adicionar `Revive()` via TDD.
- Sem invulnerabilidade temporária, escudos ou modificadores de dano — candidatos a módulos próprios.

## Licença

A definir ao publicar (herda a licença do repositório).
