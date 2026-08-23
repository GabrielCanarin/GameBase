---
paths:
  - "**/*.md"
---

# Regra: Documentação Markdown

## Padrão obrigatório

- Idioma: **PT-BR** (código e identificadores citados permanecem em inglês).
- Um único H1 por arquivo (o título). Hierarquia sem pular níveis.
- Parágrafos curtos; frases completas; sem emojis.
- Blocos de código sempre com linguagem (` ```csharp `, ` ```powershell `, ` ```json `).
- Links **relativos** para arquivos do repo (ex.: `docs/pilares/02-game-database.md`); caminhos citados devem existir.
- Tabelas para fatos enumeráveis (API, campos, mapa de pastas); prosa para explicação.

## Estruturas fixas

- **Doc de pilar** (`docs/pilares/*.md`): Problema → Solução no template → Como aplicar → Exemplo no repo → Erros comuns.
- **README de módulo**: seções e ordem definidas em `.claude/rules/modulos.md`.
- **Rules** (`.claude/rules/*.md`): frontmatter `paths` → Padrão obrigatório → Exemplo canônico → Proibições → Checklist.

## Proibições

- Documentar o que não existe ("será implementado...") — docs descrevem o repo real.
- Duplicar conteúdo entre docs — linke a fonte única.
- Screenshots/binários na doc (o repo é texto).

## Checklist

- [ ] Todo caminho/símbolo citado existe no repo
- [ ] Código de exemplo compila (copiado de arquivo real quando possível)
- [ ] Links relativos funcionam
