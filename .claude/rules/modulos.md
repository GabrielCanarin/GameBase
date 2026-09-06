---
paths:
  - "Assets/Modules/**"
---

# Regra: Módulos de Mecânica

Todo módulo em `Assets/Modules/<Nome>/` é uma mecânica **independente e publicável**. Na dúvida, **copie o padrão do Health** (`Assets/Modules/Health/`). O raciocínio por trás de cada decisão está em `docs/guias/criando-um-modulo.md`.

## Anatomia obrigatória

```
Assets/Modules/<Nome>/
├── README.md                                  # doc no formato publicável (seções abaixo)
├── Runtime/
│   ├── GameBase.Modules.<Nome>.asmdef         # refs: só GameBase.Core e/ou GameBase.Database
│   ├── <Nome>.cs                              # simulação pura (sem UnityEngine se possível)
│   ├── <Nome>Definition.cs                    # dado estático + fábrica Create()
│   ├── <Nome>Component.cs                     # adapter fino (opcional se módulo é lógica pura)
│   └── <Nome>View.cs                          # view (opcional)
├── Editor/                                    # só se precisar de tooling
└── Tests/
    ├── EditMode/                              # regras da simulação — a maior parte
    └── PlayMode/                              # integração com runner/view — o mínimo
```

## As 4 classes canônicas

1. **`<Nome>`** — simulação pura: estado + regras + eventos `Action<T>`. Construída com valores primitivos.
2. **`<Nome>Definition : Definition`** — os dados. `Create()` fabrica a simulação.
3. **`<Nome>Component : MonoBehaviour`** — cria a simulação no primeiro acesso (e no `Awake`), registra `ITickable` no runner em `OnEnable`/`OnDisable`; referência obrigatória ausente falha alto com mensagem clara.
4. **`<Nome>View : MonoBehaviour`** — assina eventos da simulação, só apresenta.

## Dependências

- Permitido: `GameBase.Core`, `GameBase.Database`, pacotes da Unity.
- **Proibido: outro módulo** (sem discussão explícita com o usuário). Comunicação entre módulos: pelo código do jogo (`Game`) ou por event channels.
- Instâncias de Definition (`.asset`) do jogo ficam em `Assets/_Project/Data/Definitions/<Nome>/` — **nunca dentro do módulo** (o módulo leva código, não conteúdo).

## README obrigatório (seções, na ordem)

1. Título + parágrafo do que é
2. Arquitetura (tabela classe → papel)
3. Dependências
4. Uso rápido (passos + snippet)
5. API pública (tabela)
6. Dados (tabela campo → significado → unidade)
7. Testes (o que cobrem, como rodar)
8. Limitações e roadmap
9. Licença

## Pronto para publicar quando

- [ ] Suíte 100% verde (`/rodar-testes`)
- [ ] README completo, sem TODOs
- [ ] Zero referências fora de Core/Database
- [ ] Nenhum valor de gameplay hardcoded (tudo na Definition)
- [ ] Hot paths sem alocação por frame (`.claude/rules/performance.md`)
- [ ] `/publicar-modulo <Nome>` passa o checklist e gera package.json/CHANGELOG
