# Architectural Milestones — DrawKit

Este registo acompanha o trabalho planeado e realizado na solução DrawKit. Os milestones e os registos de trabalho são apresentados em **ordem inversa**. Datas em YYYY-MM-DD.

## Record Status

| Status | Name | Description |
|---|---|---|
| O | Open | Trabalho ainda não iniciado; início e conclusão vazios. |
| S | Started | Trabalho iniciado; conclusão vazia. |
| C | Completed | Âmbito e critérios de aceitação satisfeitos. |

## Milestone Status

- **Not Started:** todos os registos aplicáveis estão em `O`.
- **In Progress:** pelo menos um registo está em `S` ou `C`, mas não todos em `C`.
- **Completed:** todos os registos aplicáveis estão em `C`.

A conclusão do trabalho não implica aprovação arquitetural, compilação nem validação de código.

## Milestone M1 — First project foundation

**Work scope:** Criar futuramente `DrawKit.Core` e os respetivos registos locais, numa entrega própria do âmbito do projeto.

**Acceptance criteria:** O projeto e os seus registos existem no repositório; o arquivo correspondente é verificado. Não implica implementação de tipos nem testes compilados.

**Milestone Status:** Not Started

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| O | 2026-12-01 | | | DrawKit.Core — estrutura e registos iniciais | src/DrawKit.Core/ |

## Milestone M0 — Solution foundation

**Work scope:** Criar a solução sem projetos e os registos globais iniciais.

**Acceptance criteria:** [DrawKit.sln](DrawKit.sln), [README.md](README.md), [CHANGELOG.md](CHANGELOG.md) e [ArchitecturalMilestones.md](ArchitecturalMilestones.md) existem; o directorio `src/` está vazio e integridade do ZIP foi verificada.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | Fundação da solução sem projetos | [DrawKit.sln](DrawKit.sln); [README.md](README.md); [CHANGELOG.md](CHANGELOG.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md); src/ |
