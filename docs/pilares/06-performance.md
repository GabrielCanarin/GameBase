# Pilar 6 — Performance by Default

## Problema

Jogo que engasga não é "problema de otimização para depois": stutter de garbage collector, RAM inflada e CPU queimada em trabalho inútil nascem de hábitos de código — e consertar depois custa dez vezes mais do que não sujar agora. Ao mesmo tempo, otimização prematura destrói a clareza que os outros pilares constroem.

## Solução no template

Duas camadas, sem conflito entre elas:

1. **Higiene baseline (sempre, sem medir)**: zero alocação por frame em hot path, referências resolvidas uma vez, pooling para spawn frequente, eventos em vez de polling. Isso não é otimização — é não desperdiçar. A rule `.claude/rules/performance.md` define o contrato completo.
2. **Otimização profunda (só com Profiler)**: qualquer coisa além da higiene exige evidência de medição. Sem número, não se complica código.

A arquitetura dos outros pilares já trabalha a favor: simulação pura é barata de rodar e fácil de medir; eventos (`Changed`) disparam quando o valor muda em vez de a view checar todo frame; o `SimulationLoop` centraliza o custo por frame num único lugar visível.

## Como aplicar

- Ao escrever qualquer `Tick`/`Update`/handler frequente, pergunte: "isso aloca? isso poderia rodar menos vezes?" — antes de commitar, não depois do stutter.
- Coleção iterada por frame: criada uma vez, reusada (padrão das listas pendentes do `SimulationLoop`).
- Inimigos/projéteis/efeitos que nascem e morrem toda hora: `ObjectPool<T>` desde o primeiro dia — trocar `Instantiate` por pool depois é refatoração chata.
- Suspeita de peso: Unity Profiler primeiro (CPU e GC Alloc por frame), Memory Profiler para RAM. Otimize o que aparece no topo, não o que parece lento.

## Exemplo no repo

`SimulationLoop.Tick` itera a lista de tickables direto e guarda registros/remoções feitos durante o tick em duas listas pré-alocadas — zero alocação por tick e custo linear, com a mesma legibilidade. `HealthBarView` só recalcula escala quando `Changed` dispara; nenhum polling.

## Erros comuns

- LINQ "porque é limpo" dentro de `Tick` — limpo e alocando 60 vezes por segundo.
- `GetComponent`/`database.Get` por frame "porque funciona" — funciona e queima CPU à toa.
- Otimizar sem medir: reescrever em struct/jobs um código que custava 0,1% do frame.
- Ignorar assets: nenhum código compensa textura 4K sem compressão. RAM se audita no Memory Profiler, não só no código.
