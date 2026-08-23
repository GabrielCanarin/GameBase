---
paths:
  - "Assets/**/*.cs"
---

# Regra: MonoBehaviour

Aplica-se a qualquer classe que herde de `MonoBehaviour`.

## Padrão obrigatório

- MonoBehaviour é **adapter ou view FINO**: zero regra de jogo. A lógica vive em uma classe de simulação C# pura que ele cria/possui (padrão Humble Object).
- Dois papéis permitidos, seguindo o módulo Health:
  - **`<X>Component`** (adapter): cria a simulação a partir da `<X>Definition` no `Awake`, registra no `SimulationRunner` em `OnEnable`, desregistra em `OnDisable`.
  - **`<X>View`** (apresentação): assina eventos C# da simulação em `OnEnable`, desassina em `OnDisable`, só mexe em visual (transform, material, UI).
- Campos serializados: `[SerializeField] private` + propriedade pública somente leitura se precisar expor.
- **Todo `+=` em `OnEnable` tem seu `-=` em `OnDisable`.** Sem exceção.
- Sem lógica de simulação em `Update`: implemente `ITickable` na classe de simulação e registre no `SimulationRunner.Loop`.
- `GetComponent`/`Find*` só em `Awake`/`OnEnable` (nunca por frame).

## Exemplo canônico

```csharp
using GameBase.Core;
using UnityEngine;

namespace GameBase.Modules.Health
{
    public sealed class HealthComponent : MonoBehaviour
    {
        [SerializeField] private HealthDefinition definition;
        [SerializeField] private SimulationRunner runner;

        public Health Health { get; private set; }

        private void Awake()
        {
            Health = definition.Create();
        }

        private void OnEnable()
        {
            if (runner != null)
            {
                runner.Loop.Register(Health);
            }
        }

        private void OnDisable()
        {
            if (runner != null)
            {
                runner.Loop.Unregister(Health);
            }
        }
    }
}
```

## Proibições

- Regra de jogo dentro do MonoBehaviour (cálculo de dano, custo, cooldown...).
- Singleton estático (`public static X Instance`).
- Campos públicos mutáveis serializados (use `[SerializeField] private`).
- `Update` fazendo trabalho de simulação.
- Alocação por frame e `Instantiate`/`Destroy` em loop de gameplay — pooling (`UnityEngine.Pool.ObjectPool<T>`); ver `.claude/rules/performance.md`.

## Checklist

- [ ] Dá para testar a regra de jogo sem instanciar este MonoBehaviour? (Se não, a lógica está no lugar errado)
- [ ] Todo subscribe tem unsubscribe
- [ ] Referências vêm do Inspector (serializadas), não de `Find` em runtime
