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
- Referência a arquivo do repo: caminho **relativo** entre crases (ex.: `docs/pilares/01-game-database.md`) — padrão do repo; link markdown é opcional. Todo caminho citado deve existir.
- Tabelas para fatos enumeráveis (API, campos, mapa de pastas); prosa para explicação.

## Estruturas fixas

- **Doc de pilar** (`docs/pilares/*.md`): Problema → Solução no template → Como aplicar → Exemplo no repo → Erros comuns.
- **README de módulo**: seções e ordem definidas em `.claude/rules/modulos.md`.
- **Rules** (`.claude/rules/*.md`): frontmatter `paths` (quando a rule é por tipo de arquivo); seções Padrão obrigatório → Exemplo canônico → Proibições → Checklist **quando fizerem sentido** — rule curta pode omitir seção vazia.

## Proibições

- Documentar o que não existe ("será implementado...") — docs descrevem o repo real.
- Duplicar conteúdo entre docs — linke a fonte única.
- Screenshots/binários na doc (o repo é texto).

## Checklist

- [ ] Todo caminho/símbolo citado existe no repo
- [ ] Código de exemplo compila (copiado de arquivo real quando possível)
- [ ] Links relativos funcionam
