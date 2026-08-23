---
paths:
  - "Assets/**/Editor/**/*.cs"
---

# Regra: Editor Scripts

## Padrão obrigatório

- Sempre em pasta `Editor/` com asmdef próprio sufixado `.Editor` e `"includePlatforms": ["Editor"]`.
- Namespace: `<AsmdefRuntime>.Editor`.
- `[MenuItem]` sempre sob `"GameBase/..."`.
- Método chamável por batchmode (`-executeMethod`): `public static void`, **sem parâmetros**; termina com `EditorApplication.Exit(código)` apenas quando `Application.isBatchMode`.
- Mutação de objeto serializado: via `SerializedObject`/`SerializedProperty` + `ApplyModifiedPropertiesWithoutUndo`, seguido de `EditorUtility.SetDirty` + `AssetDatabase.SaveAssets`.
- Referências vivas: `DefinitionCollector` e `TemplateAssetSeeder` são os exemplos canônicos.

## Exemplo canônico

```csharp
public static void CollectAndValidate()
{
    var database = FindDatabase();
    var count = Collect(database);
    var errors = DatabaseValidator.Validate(database.Definitions);

    if (errors.Count > 0)
    {
        foreach (var error in errors)
        {
            Debug.LogError($"GameDatabase: {error}");
        }
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(1);
        }
        return;
    }

    Debug.Log($"GameDatabase ok: {count} definition(s).");
    if (Application.isBatchMode)
    {
        EditorApplication.Exit(0);
    }
}
```

## Proibições

- `EditorPrefs` para dados do projeto (é por máquina; dados vão em asset).
- Código de editor em assembly runtime (mesmo com `#if UNITY_EDITOR` — só aceitável para gizmos/`OnValidate`).
- `EditorApplication.Exit` fora de batchmode (mata o editor do usuário).

## Checklist

- [ ] Asmdef `.Editor` com includePlatforms Editor
- [ ] Salvou assets modificados (`SetDirty` + `SaveAssets`)
- [ ] Entry points de batch são `public static void` sem parâmetros
