# Pilar 1 — Reusable Systems & Glue

## Problema

Jogos crescem virando uma bola de código onde tudo conhece tudo: o inimigo conhece a UI, a UI conhece o save, o save conhece o player. Nada é reaproveitável no próximo jogo, e cada mudança quebra três sistemas.

## Solução no template

Separar o código em três zonas com regras de dependência estritas:

| Zona | O que é | Reuso |
|---|---|---|
| `Assets/GameBase/` | Fundação: loop de simulação, tempo, eventos, database | Todo jogo derivado |
| `Assets/Modules/<X>/` | Uma mecânica por pasta, independente e publicável | Entre jogos, via cópia ou pacote UPM |
| `Assets/_Project/` | O jogo específico: cenas, dados, composição ("glue") | Não reutiliza — é o jogo |

A "glue" — o código que liga os sistemas genéricos num jogo concreto — é fina e vive em `_Project` (ex.: `GameBootstrap`). Sistemas genéricos nunca conhecem a glue.

## Como aplicar

- Mecânica nova → `/novo-modulo` → pasta própria com asmdef, testes e README.
- Módulo **nunca referencia outro módulo**. Se dois módulos precisam conversar, o código do jogo (`Game`) faz a ponte, ou um event channel desacopla.
- Código nasceu em `_Project` e você percebeu que serve para qualquer jogo? Promova a módulo: mova, crie asmdef/testes/README, remova referências específicas do jogo.
- Sinal de alerta: se para copiar uma mecânica para outro projeto você precisaria levar mais três pastas junto, ela não é um módulo — é glue disfarçada.

## Exemplo no repo

`Assets/Modules/Health/` não sabe o que é um "inimigo" nem uma "poção": expõe `TakeDamage`/`Heal`/eventos, e quem dá significado é o jogo. Por isso serve para qualquer jogo com vida.

## Erros comuns

- Criar "módulo" que importa `Game` — inverte a seta de dependência e mata o reuso.
- Colocar instâncias de dados (`.asset`) dentro do módulo — conteúdo é do jogo (`_Project/Data`), módulo leva código.
- Generalizar cedo demais: só promova a módulo o que o jogo atual já precisa de verdade.
