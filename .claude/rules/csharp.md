---
paths:
  - "Assets/**/*.cs"
---

# Regra: C# (geral)

Vale para todo `.cs` do projeto. Regras mais específicas (MonoBehaviour, ScriptableObject, testes, editor) complementam esta.

## Padrão obrigatório

- **C# 9 no máximo** (Unity 6): namespace com chaves (nunca file-scoped), sem `required`, evite `init`.
- Namespace = nome do asmdef em que o arquivo vive (ex.: `GameBase.Modules.Health`). Sem subnamespace por pasta.
- **Um tipo público por arquivo**; nome do arquivo = nome do tipo.
- Nomenclatura: tipos/métodos/propriedades/eventos públicos em `PascalCase`; campos privados em `camelCase` **sem prefixo** (compatível com `[SerializeField]`); interfaces `I*`; sem abreviações (`definition`, não `def`).
- Classes concretas são `sealed` por padrão; abra herança só com intenção.
- Ordem dos membros: campos → propriedades → eventos → construtores → mensagens Unity (`Awake`, `OnEnable`...) → métodos públicos → métodos privados.
- `var` só quando o tipo é evidente na mesma linha.
- Valide argumentos públicos com exceções (`ArgumentOutOfRangeException` etc.) e mensagens úteis.
- Idioma do código e de comentários: **inglês**.

## Comentários

- No máximo um sumário de 1–3 linhas no **topo do arquivo/classe** quando o propósito não for óbvio pelo nome.
- **Se não precisa, não coloque.** Nada de comentário linha a linha, nada de `// Arrange`, nada de comentário que repete o código.
- Proibido `#region`.

## Exemplo canônico

```csharp
using System;

namespace GameBase.Modules.Health
{
    // Pure health simulation: damage, heal, death and regeneration over time.
    public sealed class Health : ITickable
    {
        public float Max { get; }
        public float Current { get; private set; }

        public event Action<float> Changed;

        public Health(float maxHealth)
        {
            if (maxHealth <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHealth), "Max health must be positive.");
            }

            Max = maxHealth;
            Current = maxHealth;
        }
    }
}
```

## Proibições

- `static` mutável (campos estáticos que guardam estado de jogo).
- `UnityEngine.Input` (Input System é exclusivo; a API legada lança exceção).
- Valores de gameplay hardcoded — pertencem a uma `Definition`.
- Código público sem teste quando for lógica de simulação (ver fluxo TDD no CLAUDE.md).

## Checklist antes de finalizar

- [ ] Compila em C# 9 (sem features novas)
- [ ] Namespace = asmdef; arquivo = tipo
- [ ] Nenhum comentário desnecessário
- [ ] Nenhum valor de gameplay chumbado
