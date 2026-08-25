# Pilar 5 — Data-Oriented Design + Test-Driven Development

## Problema

Lógica misturada com dados e sem testes: cada mudança de balanceamento é um deploy de código, cada refatoração é uma aposta, e bugs de regra só aparecem jogando.

## Solução no template

Os dois lados do mesmo princípio — **separar o que muda do que executa**:

- **DOD (na medida certa)**: dados descritos em `Definition` (o QUE), regras em classes de simulação puras (o COMO), estado dentro da simulação. Sem herança profunda de "GameObject inteligente"; composição de dados + funções sobre eles. (Não é DOTS/ECS — é o princípio, sem o framework.)
- **TDD**: a regra nasce do teste. Red → Green → Refactor, guiado por `/tdd`.

## Como aplicar

Ciclo completo de uma feature:

1. **Dado primeiro**: campos e unidades na `Definition` (pilar 1).
2. **Um teste vermelho** em EditMode descrevendo o próximo comportamento.
3. **Verde mínimo**, sem antecipar o futuro.
4. **Refatorar no verde.**
5. Repetir. Integração (Component/View) por último, com poucos testes PlayMode.

O que testar e o que não:

| Testar (muito) | Não testar |
|---|---|
| Regras de simulação (dano, custo, progressão) | Renderização, física da engine |
| Validação de dados (`DatabaseValidator`) | Layout de UI |
| Contratos do Core (`SimulationLoop`, channels) | Getters triviais |
| Integração mínima (registro no runner, view reage) | O editor da Unity |

Test doubles: manuais e pequenos (`ManualClock`, `RecordingTickable`) — sem lib de mock. Se precisou mockar demais, o design está acoplado demais; conserte o design.

## Exemplo no repo

Ordem real de construção do módulo Health: `HealthDefinition` (dados) → `HealthTests` caso a caso → `Health` crescendo teste a teste → `HealthComponent`/`HealthBarView` com 7 testes PlayMode. ~20 testes de regra, 7 de integração.

## Erros comuns

- Escrever a classe inteira e "testar depois" — os testes viram descrição do bug, não da regra.
- Testar via PlayMode o que EditMode cobre — suíte 10x mais lenta à toa.
- Enfraquecer asserção para passar — proibido; o teste é o contrato.
- DOD interpretado como "structs em todo lugar" — aqui é disciplina de separação, não otimização prematura.
