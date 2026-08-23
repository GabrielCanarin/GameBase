---
description: Prepara um módulo para publicação como pacote UPM
argument-hint: "<NomeDoModulo>"
---

Prepare o módulo para publicação: **$ARGUMENTS** (pasta `Assets/Modules/$ARGUMENTS/`).

1. **Checklist de prontidão** (pare e liste pendências se algo falhar):
   - Suíte 100% verde (`scripts/run-tests.ps1 -Platform All`)
   - README completo com as 9 seções, sem TODOs
   - asmdef Runtime referencia apenas `GameBase.Core`/`GameBase.Database`
   - Nenhum valor de gameplay hardcoded
2. Pergunte ao usuário o identificador do pacote (padrão sugerido: `com.<usuario>.<modulo-em-minusculas>`) e a licença.
3. Gere na raiz do módulo:
   - `package.json` UPM:

```json
{
  "name": "com.<usuario>.<modulo>",
  "version": "0.1.0",
  "displayName": "<Modulo>",
  "description": "<primeira frase do README>",
  "unity": "6000.5",
  "dependencies": {}
}
```

   - `CHANGELOG.md` (formato Keep a Changelog, versão 0.1.0 com o estado atual)
   - `LICENSE.md` com a licença escolhida
4. **Atenção à dependência de GameBase.Core/Database**: o pacote publicado precisa que o consumidor também tenha esses assemblies. Documente isso no README (seção Dependências) — ou, se o usuário quiser o módulo 100% standalone, proponha copiar as interfaces mínimas (`ITickable`) para dentro do módulo e remover a referência.
5. Gere os `.meta` novos (`scripts/new-metas.ps1`) e rode a suíte de novo.
6. Explique ao usuário as duas formas de extrair:
   - **Embedded package**: mover `Assets/Modules/$ARGUMENTS/` para `Packages/com.<usuario>.<modulo>/` (com os `.meta`).
   - **Repositório próprio**: novo repo com o conteúdo do módulo na raiz; consumo via git URL no manifest.
