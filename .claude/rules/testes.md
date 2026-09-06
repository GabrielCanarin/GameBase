---
paths:
  - "Assets/**/Tests/**/*.cs"
---

# Regra: Testes

## Padrão obrigatório

- Nome do método: `Member_Scenario_ExpectedResult` (inglês). Ex.: `TakeDamage_LethalAmount_RaisesDiedOnce`.
- Classe: `<TipoTestado>Tests`, `sealed`, no namespace `<Asmdef>.Tests`.
- Estrutura AAA (arrange/act/assert) separada por **linhas em branco** — sem comentários `// Arrange`.
- Um comportamento por teste. `[TestCase]` para variações do mesmo comportamento.
- **EditMode por padrão** (lógica pura e SOs); **PlayMode só** quando precisa de GameObject/ciclo de frame (`[UnityTest]` + `yield return null`).
- SO em teste: `ScriptableObject.CreateInstance<T>()` no `[SetUp]` e `Object.DestroyImmediate` no `[TearDown]` (EditMode) / `Object.Destroy` (PlayMode).
- Test doubles **manuais** (ex.: `ManualClock`, `RecordingTickable` interno ao teste) — sem lib de mock.
- Campo serializado privado em teste: `SerializedField.Set(alvo, "nomeDoCampo", valor)` de `GameBase.TestUtilities` (referencie o asmdef no asmdef de teste; exemplo vivo: `HealthTestRig` em `Assets/Modules/Health/Tests/PlayMode/`). Para componentes, crie o GameObject **inativo**, injete, depois `SetActive(true)`.
- Tempo em teste: nunca espere frames para lógica pura — chame `Tick(0.5f)` com deltaTime manual.

## Exemplo canônico

```csharp
[Test]
public void Tick_WithRegen_IncreasesCurrentByRatePerSecond()
{
    var health = new Health(100f, 10f);
    health.TakeDamage(50f);

    health.Tick(0.5f);

    Assert.AreEqual(55f, health.Current);
}
```

## Asmdef de teste (modelos completos)

EditMode (`<Alvo>.Tests.EditMode.asmdef`):

```json
{
  "name": "<Alvo>.Tests.EditMode",
  "rootNamespace": "<Alvo>.Tests",
  "references": ["<Alvo>", "UnityEngine.TestRunner", "UnityEditor.TestRunner"],
  "includePlatforms": ["Editor"],
  "excludePlatforms": [],
  "allowUnsafeCode": false,
  "overrideReferences": true,
  "precompiledReferences": ["nunit.framework.dll"],
  "autoReferenced": false,
  "defineConstraints": ["UNITY_INCLUDE_TESTS"],
  "versionDefines": [],
  "noEngineReferences": false
}
```

PlayMode: idêntico, mas `"includePlatforms": []` e nome `.Tests.PlayMode`. Adicione às references só o que os testes de fato usam: Core/Database se consumidos, e `GameBase.TestUtilities` **apenas** se usar `SerializedField.Set` — referência não usada é referência morta.

## Proibições

- Enfraquecer asserção para o teste passar.
- Teste sem asserção, ou que testa a engine (renderização, física da Unity).
- `Thread.Sleep`/espera real de tempo.
- Lógica condicional dentro do teste (`if`/`try` para "estabilizar").

## Checklist

- [ ] Vermelho antes da implementação (fluxo TDD)
- [ ] Nome descreve comportamento, não implementação
- [ ] EditMode a menos que precise de frame/GameObject
- [ ] Teardown destrói todo Object criado
