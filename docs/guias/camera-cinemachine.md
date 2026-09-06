# Guia: Câmera com Cinemachine

O template usa **Cinemachine 3** (`com.unity.cinemachine`) para toda câmera de gameplay. Câmera é **camada de View** (pilar 2): a simulação nunca sabe que câmera existe.

## Atenção: Cinemachine 3, não 2

A API mudou entre as versões e a maioria dos tutoriais na internet é da 2.x:

| Cinemachine 2 (tutoriais antigos) | Cinemachine 3 (este projeto) |
|---|---|
| namespace `Cinemachine` | namespace `Unity.Cinemachine` |
| `CinemachineVirtualCamera` | `CinemachineCamera` |
| `CinemachineFreeLook` | `CinemachineCamera` + FreeLook Modifier |
| Follow + LookAt separados | Tracking Target único (LookAt opcional) |
| Cinemachine Path | Unity Splines |

## Setup padrão

O pacote já está instalado, mas a cena `Main.unity` ainda **não** tem câmera Cinemachine — ela entra junto com a primeira mecânica que precisar de câmera de gameplay. Quando chegar a hora:

1. Crie a primeira câmera pelo menu `GameObject > Cinemachine` — o Unity adiciona o `CinemachineBrain` à `Main Camera` automaticamente.
2. Cada enquadramento do jogo é uma `CinemachineCamera` própria (gameplay, mira, cutscene, morte...), configurada **no editor ou em prefab** — rigs não se constroem por código.
3. O Brain blenda sozinho para a câmera ativa de maior `Priority`.

## Regras de uso

- **Nunca** mover o transform da `Main Camera` ou escrever camera controller próprio — isso é reimplementar o Cinemachine por fora.
- Código controla câmera de UMA forma: trocando qual `CinemachineCamera` está ativa (via `Priority` ou `gameObject.SetActive`). Adapter fino (MonoBehaviour em `_Project`) reage a eventos da simulação (ex.: `Died` → ativa a câmera de morte).
- Input de câmera (orbitar, zoom): `CinemachineInputAxisController`, que já integra com o Input System — sem ler input na mão para câmera.
- Câmeras são fixas na cena/prefab e alternadas — nunca `Instantiate`/`Destroy` de câmera em gameplay (pilar 6).
- Tremida de tela: `CinemachineImpulseSource`/`Listener` — disparada por um adapter reagindo a evento da simulação (ex.: `Damaged`), nunca pela simulação.

## Exemplo de adapter

```csharp
using GameBase.Modules.Health;
using Unity.Cinemachine;
using UnityEngine;

namespace Game
{
    public sealed class DeathCameraAdapter : MonoBehaviour
    {
        [SerializeField] private HealthComponent player;
        [SerializeField] private CinemachineCamera deathCamera;

        private void OnEnable()
        {
            player.Health.Died += OnPlayerDied;
        }

        private void OnDisable()
        {
            player.Health.Died -= OnPlayerDied;
        }

        private void OnPlayerDied()
        {
            deathCamera.Priority = 100;
        }
    }
}
```

## Erros comuns

- Copiar código de tutorial CM2 (`CinemachineVirtualCamera`) — não compila na 3.x.
- Lerp de posição de câmera em `Update` próprio — o Brain já blenda; duas mãos no volante dá briga.
- Simulação referenciando câmera — inverte o pilar Simulation & View.
