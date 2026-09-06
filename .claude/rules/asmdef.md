---
paths:
  - "**/*.asmdef"
---

# Regra: Assembly Definitions (.asmdef)

## Padrão obrigatório

- Nome do arquivo = campo `"name"` = nome do assembly. `"rootNamespace"` sempre preenchido com o mesmo nome (testes usam `<Alvo>.Tests`).
- Referências **por nome** (nunca por GUID): não use `"useGUIDs"`.
- Nomes: `GameBase.Core`, `GameBase.Database`, `GameBase.Modules.<Nome>`, `Game`; editor: sufixo `.Editor`; testes: sufixo `.Tests.EditMode` / `.Tests.PlayMode`.

## Regras de dependência (grafo permitido)

```
GameBase.Core           → (nada)
GameBase.Database       → (nada)
GameBase.TestUtilities  → (nada); só asmdefs de teste o referenciam
GameBase.Modules.X      → GameBase.Core, GameBase.Database
Game / Game.Editor      → qualquer um acima
*.Editor                → o runtime correspondente (includePlatforms: ["Editor"])
*.Tests.*               → o alvo + TestRunners (+ GameBase.TestUtilities se usar SerializedField.Set)
```

- **Módulo NUNCA referencia outro módulo** sem discussão explícita com o usuário (quebra a reutilização isolada).
- Core e Database não referenciam nada do projeto — são a fundação.

## Modelos

Runtime:

```json
{
  "name": "GameBase.Modules.<Nome>",
  "rootNamespace": "GameBase.Modules.<Nome>",
  "references": ["GameBase.Core", "GameBase.Database"],
  "includePlatforms": [],
  "excludePlatforms": [],
  "allowUnsafeCode": false,
  "overrideReferences": false,
  "precompiledReferences": [],
  "autoReferenced": true,
  "defineConstraints": [],
  "versionDefines": [],
  "noEngineReferences": false
}
```

Editor: igual ao runtime + `"includePlatforms": ["Editor"]` + referência ao runtime correspondente.

Testes: ver modelos completos em `.claude/rules/testes.md` (exigem `overrideReferences: true`, `precompiledReferences: ["nunit.framework.dll"]`, `defineConstraints: ["UNITY_INCLUDE_TESTS"]`, `autoReferenced: false`).

## Proibições

- Código em `Assets/` fora de um asmdef (cairia no Assembly-CSharp global).
- Dependência circular ou módulo→módulo.
- Esquecer `includePlatforms: ["Editor"]` em assembly de editor (quebra o build).

## Checklist

- [ ] Nome do arquivo = name = rootNamespace
- [ ] Grafo de dependências respeitado
- [ ] `.meta` gerado junto (scripts/new-metas.ps1)
