# Pilar 3 — Dealing With Time

## Problema

`Time.deltaTime` espalhado pela lógica acopla toda regra de jogo ao frame rate e ao editor: impossível testar sem rodar cena, impossível pausar sem tocar timescale global (que quebra UI e câmera), impossível acelerar/replay/determinismo.

## Solução no template

O tempo entra na simulação por **um único funil**:

- `ITickable` (`void Tick(float deltaTime)`): contrato de tudo que evolui com o tempo.
- `SimulationLoop` (C# puro): registra tickables e distribui o `deltaTime`, aplicando `IsPaused` e `TimeScale` **da simulação** (UI e câmera continuam vivas quando o jogo pausa).
- `SimulationRunner` (único MonoBehaviour do Core): `Update` → `Loop.Tick(Time.deltaTime)`. É o único lugar do projeto que lê `Time.deltaTime` para gameplay.
- `IClock`/`UnityClock`/`ManualClock`: para código que precisa de tempo absoluto (timestamps, cooldown por instante), injetável e falso em teste.

## Como aplicar

- Regra que evolui com o tempo → implemente `ITickable` na classe de simulação e registre no `runner.Loop` (via `<X>Component`, `OnEnable`/`OnDisable`).
- Em teste, não espere frames: `health.Tick(0.5f)` avança meio segundo instantaneamente; `ManualClock.Advance(2f)` idem para tempo absoluto.
- Pause de gameplay: `runner.Loop.IsPaused = true`. Slow motion/aceleração: `runner.Loop.TimeScale`.
- Ordem entre tickables: `runner.Loop.Register(tickable, ordem)`. Ordem menor roda antes (o que carrega antes do que é carregado: a plataforma antes de quem está em cima dela); sem ordem vale 0 e, na mesma ordem, vale a de registro.

## Exemplo no repo

Regeneração do `Health`: `Tick(deltaTime)` soma `RegenPerSecond * deltaTime`. O teste `Tick_WithRegen_IncreasesCurrentByRatePerSecond` prova a regra com `Tick(0.5f)` — sem cena, sem espera, determinístico.

## Erros comuns

- `Time.deltaTime`/`Time.time` dentro de classe de simulação — quebra o funil e a testabilidade.
- Corrotina com `WaitForSeconds` para regra de jogo — não pausa com a simulação e não testa em EditMode.
- Usar `UnityEngine.Time.timeScale` para pausar gameplay — congela o jogo inteiro, inclusive o que deveria continuar (menus, tweens de UI).
