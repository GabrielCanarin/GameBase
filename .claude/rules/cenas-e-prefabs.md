---
paths:
  - "**/*.unity"
  - "**/*.prefab"
  - "**/*.meta"
---

# Regra: Cenas, Prefabs e Metas

## Política de YAML

- **PROIBIDO editar `.unity` e `.prefab` textualmente.** O grafo de fileIDs/referências é frágil demais. Duas vias sancionadas:
  1. **Editor script** rodado via menu ou `-executeMethod` (ex.: `TemplateAssetSeeder.SetupMainScene`) — preferida para mudanças reproduzíveis.
  2. Instruções passo a passo para o usuário executar no editor.
- `.asset` de ScriptableObject é a exceção: pode ser criado/editado textualmente (ver `.claude/rules/scriptableobject.md`).

## Metas e GUIDs

- **Todo arquivo/pasta em `Assets/` precisa do seu `.meta` commitado.** Arquivo novo criado fora do editor: rode `scripts/new-metas.ps1` (funciona com o editor aberto) ou uma passada batch do Unity.
- **Mover/renomear asset = mover/renomear o `.meta` JUNTO** (preserva o GUID; todas as referências são por GUID).
- **NUNCA deletar e recriar** um asset para "movê-lo" — o GUID novo quebra todas as referências silenciosamente.
- Ao mover uma cena, confira `ProjectSettings/EditorBuildSettings.asset` (o `path` é literal).

## Convenções

- Cenas do jogo em `Assets/_Project/Scenes/`; a cena principal é `Main.unity` com o GameObject `GameSystems` (`SimulationRunner` + `GameBootstrap`).
- Prefabs em `Assets/_Project/Prefabs/`, nomeados em PascalCase pelo que são (`EnemyGrunt`, não `enemy_final_v2`).
- Prefab com `HealthComponent` etc. já sai com as referências (definition, runner) preenchidas — nada de resolver em runtime.

## Checklist

- [ ] Nenhum `.unity`/`.prefab` editado à mão
- [ ] `scripts/check-metas.ps1` passa (todo asset com `.meta`, nenhum `.meta` órfão, nenhum binário)
- [ ] Movimentações levaram o `.meta` junto
