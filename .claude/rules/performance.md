---
paths:
  - "Assets/**/*.cs"
---

# Regra: Performance

Limpo E leve — as duas coisas, sempre. O jogo não pode pesar por culpa do código: sem RAM desperdiçada, sem CPU desperdiçada, sem stutter de garbage collector.

## Hot path: a distinção que governa tudo

**Hot path** = código que roda por frame ou muitas vezes por segundo: `Tick`, `Update`, handlers de eventos frequentes (`Changed`), loops sobre coleções por frame.

**Código frio** = inicialização (`Awake`, construtores, `Initialize`), reação rara (morte, level up, menu). Ali, clareza vence micro-otimização.

## Em hot path: ZERO alocação por frame

- **Sem LINQ** (`Where`, `Select`, `Any`, `ToList`...) — cada chamada aloca. Use `for`/`foreach` sobre `List<T>`.
- **Sem `new`** de coleção, array ou objeto por frame — crie uma vez, reuse (exemplo vivo: as listas `pendingAdd`/`pendingRemove` do `SimulationLoop`, criadas uma vez e reusadas).
- **Sem closure que captura variável** em lambda por frame; assine eventos UMA vez (`OnEnable`), nunca por frame.
- **Sem string** montada por frame (`$"..."`, concat, `ToString`) — formatação só em código frio ou quando o valor mudou.
- **Sem boxing**: cuidado com genéricos sobre struct via interface e `object` em APIs.
- Física: use as variantes **NonAlloc** (`Physics.RaycastNonAlloc`, `OverlapSphereNonAlloc`) com buffer pré-alocado.

## Memória (RAM)

- Coleções com capacidade inicial quando o tamanho é previsível (`new List<T>(32)`).
- **Spawn/despawn frequente = pooling** (`UnityEngine.Pool.ObjectPool<T>`), nunca `Instantiate`/`Destroy` em loop de gameplay.
- Não segure referência a asset/objeto que já era — impede o GC/unload de liberar.
- Structs para dados pequenos e imutáveis que existem aos milhares; classes para identidade e ciclo de vida.
- Lembre: quem domina a RAM são texturas/áudio/malhas — código não compensa asset mal configurado (Profiler/Memory Profiler mostram).

## CPU

- Resolva referências UMA vez: `GetComponent`/`Find`/`database.Get<T>(id)` em `Awake`/construtor — nunca por frame. Resultado de `GetAll<T>` é para cachear, não para chamar por frame.
- Trabalho que não precisa ser por frame não roda por frame: eventos quando o valor muda (padrão do template) em vez de polling; timers acumulando `deltaTime` em vez de checagem cara todo tick.
- Loop linear sobre `List<T>` bate dicionário para coleções pequenas; dicionário para lookup por id em coleções grandes (padrão do `GameDatabase`).
- `sqrMagnitude` em vez de `magnitude` para comparar distâncias.

## Medir antes de otimizar fundo

A higiene acima é **baseline, sempre**. Otimização além dela (cache exótico, jobs, unsafe) só com evidência do **Unity Profiler** — e o resultado documentado em comentário curto de topo se o código ficar menos óbvio.

## Checklist

- [ ] Nenhuma alocação em `Tick`/`Update`/handler frequente (sem LINQ, `new`, closure, string)
- [ ] Referências resolvidas em código frio e cacheadas
- [ ] Spawn frequente usa pooling
- [ ] Otimização não-óbvia tem justificativa medida
