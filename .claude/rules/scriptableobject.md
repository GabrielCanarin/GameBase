---
paths:
  - "Assets/**/*.cs"
  - "Assets/_Project/Data/**/*.asset"
---

# Regra: ScriptableObject

## Dois usos permitidos (e apenas dois)

1. **Definition** (dado estático de gameplay): herda de `GameBase.Database.Definition`. Campos `[SerializeField] private` + getters somente leitura. **Estado de jogo NUNCA vive em SO** (persiste no asset em play mode no editor) — estado vive na classe de simulação, criada via método fábrica `Create()`.
2. **Event Channel** (glue desacoplada): herda de `EventChannel<T>` do Core (ou segue o padrão do `VoidEventChannel`). Crie um tipo concreto novo apenas quando precisar de payload novo. Use channel SÓ quando não existe referência natural entre os sistemas — se um objeto pode referenciar o outro, use evento C# direto.

## Padrão obrigatório

- `[CreateAssetMenu(menuName = "GameBase/<Categoria>/<Tipo>", fileName = "New<Tipo>")]`.
- `OnValidate` para defaults e sanidade (`[Min]` nos campos numéricos). Ao herdar de `Definition`, sobrescreva `OnValidate` como `protected override` chamando `base.OnValidate()`.
- Todo Definition novo: id no padrão `modulo.nome_snake` (o id NÃO é gerado automaticamente; o validador rejeita qualquer outro formato — ver `DefinitionId`), asset em `Assets/_Project/Data/Definitions/<Modulo>/`, registrado no `GameDatabase.asset` (botão **Collect All Definitions** ou `/novo-dado`).

## Modelagem (o desenho da "tabela")

Guia completo com a analogia de banco relacional: `docs/guias/modelagem-de-dados.md`. O essencial:

- **Um fato vive em UM lugar**: valor que dois tipos precisam = extrair Definition própria e referenciar, nunca duplicar o campo.
- **Relação fixa = referência serializada tipada** (a "foreign key" com constraint); id em string só para lookup dinâmico (spawn por id, save, debug).
- **Campo atômico com unidade no nome** (`regenPerSecond`, `cooldownSeconds`); nunca dois valores numa string.
- **Nada derivável serializado**: o que dá para calcular de outros campos é propriedade/conta na simulação.
- **Renomear campo serializado exige `[FormerlySerializedAs("nomeAntigo")]`** — sem ele o Unity zera o valor em todos os `.asset` existentes.
- Variação de conteúdo = outro `.asset`; variação de estrutura = composição (referência); herança de Definition só quando o comportamento especializa.

## Exemplo canônico

```csharp
using GameBase.Database;
using UnityEngine;

namespace GameBase.Modules.Health
{
    [CreateAssetMenu(menuName = "GameBase/Health/Health Definition", fileName = "NewHealthDefinition")]
    public sealed class HealthDefinition : Definition
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField, Min(0f)] private float regenPerSecond;

        public float MaxHealth => maxHealth;
        public float RegenPerSecond => regenPerSecond;

        public Health Create()
        {
            return new Health(maxHealth, regenPerSecond);
        }
    }
}
```

## Criando o `.asset` textualmente (permitido)

Diferente de cenas/prefabs, o `.asset` de SO pode ser criado/editado como texto:

1. Pegue o guid do script no `.cs.meta` correspondente (linha `guid:`).
2. Copie um `.asset` existente do mesmo tipo e ajuste `m_Name`, `id` e os campos, OU use o template:

```yaml
%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!114 &11400000
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 0}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: <guid do .cs.meta>, type: 3}
  m_Name: <NomeDoAsset>
  m_EditorClassIdentifier:
  id: modulo.nome_snake
  <campos serializados em camelCase>
```

3. Gere o `.meta` do asset (`scripts/new-metas.ps1`) e registre no `GameDatabase.asset`.

Detalhe de serialização: o Unity grava um **espaço ao final** de `m_EditorClassIdentifier: ` (e de outros campos vazios). Copiar de um `.asset` existente preserva isso — mais um motivo para essa ser a via preferencial. O template acima **não** traz o espaço (markdown não preserva espaço no fim de linha de forma confiável): ao usá-lo, adicione o espaço no arquivo final, ou aceite um diff de uma linha no primeiro save do editor.

## Proibições

- Setter público ou método que mute um SO em runtime.
- SO como singleton de estado global.
- Definition fora do `GameDatabase.asset`.

## Checklist

- [ ] Definition imutável em runtime, com `Create()` se produz simulação
- [ ] Id `modulo.nome_snake` único (rode a validação do database)
- [ ] Asset em `_Project/Data/Definitions/<Modulo>/` e coletado no database
