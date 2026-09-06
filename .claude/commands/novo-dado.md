---
description: Cria uma instância de Definition e registra no GameDatabase
argument-hint: "<TipoDefinition> <nome_do_dado>"
---

Crie um novo dado no Game Database: **$ARGUMENTS** (formato: `<TipoDefinition> <nome_snake>`, ex.: `HealthDefinition boss_final`).

1. **Se o tipo de Definition não existe ainda**: isso é uma feature nova — crie o tipo primeiro via `/tdd` no módulo apropriado, depois volte aqui.
2. Determine o módulo do tipo (ex.: `HealthDefinition` → `Health`) e o id no padrão `modulo.nome_snake` (ex.: `health.boss_final`).
3. Crie o `.asset` em `Assets/_Project/Data/Definitions/<Modulo>/<Nome>.asset`:
   - Preferencial: copie um `.asset` existente do mesmo tipo e ajuste `m_Name`, `id` e os campos.
   - Se for o primeiro do tipo: use o template YAML de `.claude/rules/scriptableobject.md` (guid do script no `.cs.meta`).
   - Pergunte ao usuário os valores de gameplay se não estiverem definidos — não invente números silenciosamente.
4. Gere o `.meta`: `powershell -ExecutionPolicy Bypass -File scripts/new-metas.ps1`
5. Registre no database: adicione a referência na lista `definitions` de `Assets/_Project/Data/GameDatabase.asset` (entrada `- {fileID: 11400000, guid: <guid do .asset.meta>, type: 2}`).
6. Valide:
   - Editor fechado (`UNITY_PATH` é opcional, igual ao run-tests.ps1):

     ```powershell
     $unity = if ($env:UNITY_PATH) { $env:UNITY_PATH } else { "C:\Program Files\Unity\Hub\Editor\6000.5.7f1\Editor\Unity.exe" }
     & $unity -batchmode -projectPath . -executeMethod GameBase.Database.Editor.DefinitionCollector.CollectAndValidate -logFile Logs/collect.log
     ```

     e confira exit code 0.
   - Editor aberto: peça ao usuário para clicar em **Validate** no inspector do GameDatabase, ou rode os testes EditMode do Database.
