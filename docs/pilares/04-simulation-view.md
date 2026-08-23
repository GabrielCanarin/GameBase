# Pilar 4 — Simulation & View

## Problema

Quando a regra de jogo vive no MonoBehaviour, testar exige cena, refatorar visual quebra gameplay, e trocar a apresentação (2D→3D, outra UI) exige reescrever a lógica. É a raiz do código espaguete em Unity.

## Solução no template

Padrão **Humble Object** em quatro papéis (ver diagrama em `docs/arquitetura.md`):

| Papel | Tipo | Sabe de |
|---|---|---|
| Simulação (`Health`) | C# puro | Regras e estado. **Não conhece Unity** |
| Definition (`HealthDefinition`) | ScriptableObject | Os dados. Fabrica a simulação |
| Component (`HealthComponent`) | MonoBehaviour fino | Cria a simulação, registra no runner |
| View (`HealthBarView`) | MonoBehaviour fino | Assina eventos, mexe em visual |

Comunicação: a view assina eventos C# da simulação (`Changed`, `Died`) em `OnEnable` e desassina em `OnDisable`. A simulação nunca chama a view.

**Event channels** (SO, no Core) entram só quando não há referência natural entre as pontas — ex.: qualquer morte notificar um contador global de kills. Se um objeto pode referenciar o outro no Inspector, use o evento C# direto.

## Como aplicar

1. Escreva a regra como classe C# pura com construtor recebendo primitivos e eventos `Action<T>` — via TDD (`/tdd`).
2. Component: `Awake` cria via `definition.Create()`; `OnEnable`/`OnDisable` registram no loop.
3. View: um handler por evento; só transform/material/UI. Se a view tem um `if` de regra de jogo ("se vida < 20%, pode usar poção"), a regra está no lugar errado — mova para a simulação e exponha evento/propriedade.

## Exemplo no repo

`Assets/Modules/Health/`: `HealthTests` cobre toda a regra em EditMode (rápido, sem cena); os testes PlayMode só provam a integração (registro no runner, escala da barra). A proporção certa é essa: muitos testes de simulação, poucos de integração.

## Erros comuns

- "Só esse cálculo no Update" — é assim que começa. Cálculo é simulação.
- View que muta a simulação por conta própria (view chama `TakeDamage` por tecla de debug — input é papel de adapter, não da view).
- Simulação segurando referência a `GameObject`/`Transform` — vaza Unity para dentro e mata o teste puro.
- Event channel para tudo — vira spaghetti invisível; channel é exceção, não regra.
