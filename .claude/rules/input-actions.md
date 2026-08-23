---
paths:
  - "**/*.inputactions"
---

# Regra: Input Actions

## Padrão obrigatório

- O projeto usa o **Input System (novo) exclusivo**: `UnityEngine.Input` lança exceção em runtime. Nunca o use.
- `.inputactions` é JSON gerado pelo editor: **edite apenas pelo editor Unity** (janela Input Actions). Não edite textualmente — o schema tem ids internos e o editor reescreve o arquivo.
- O asset do projeto vive em `Assets/_Project/Input/InputSystem_Actions.inputactions` e é o asset project-wide (referenciado em `EditorBuildSettings`).
- Consumo em código: por referência serializada a `InputActionReference` (ou ao asset), nunca por string mágica de action/map.
- Input é responsabilidade da camada View/adapter (MonoBehaviour): lê a action e chama a API da simulação. A simulação nunca conhece input.
- Input de câmera (orbitar/zoom): `CinemachineInputAxisController` do Cinemachine 3 — não leia input de câmera na mão (ver `docs/guias/camera-cinemachine.md`).

## Checklist

- [ ] Nenhum `UnityEngine.Input` no código
- [ ] Actions novas criadas pelo editor, não por edição textual
- [ ] Input traduzido em chamada de simulação no adapter, não regra de jogo no handler
