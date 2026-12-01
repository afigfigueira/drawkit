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

## Milestone M3 — Changelog event granularity

**Work scope:** Formalizar a granularidade de uma entrada por ficheiro principal e a associação facultativa ao registo de milestones para qualquer tipo de evento; normalizar o CHANGELOG global já existente.

**Acceptance criteria:** A regra está expressa em `Docs/DeliveryAndRecords.md`; cada entrada do CHANGELOG corrente tem um único ficheiro principal; as entradas históricas das entregas 01 e 02 foram desagregadas sem alterar os ZIPs anteriores; a pasta `src/` permanece vazia; arquivo íntegro. Não implica aprovação arquitetural externa.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [CHANGELOG.md](CHANGELOG.md) — normalização de entradas | CHANGELOG.md |
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) — granularidade de eventos | Docs/DeliveryAndRecords.md |

## Milestone M2 — First project foundation

**Work scope:** Criar o projeto `DrawKit.Core` e registos locais numa entrega específica do projeto.

**Acceptance criteria:** `src/DrawKit.Core/DrawKit.Core.csproj`, `CHANGELOG.md`, `ArchitecturalMilestones.md` e estrutura inicial presentes; ZIP íntegro; criação documentada. Não implica tipos C# nem testes.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | DrawKit.Core — criação de projeto | src/DrawKit.Core/ |

## Milestone M1 — Solution governance and delivery conventions

**Work scope:** Documentar as convenções C#, as regras de entregas e os registos globais, preservando a ausência de projetos nesta etapa.

**Acceptance criteria:** Os dois documentos de `Docs/` e as referências globais existem; a sequência `NN-DrawKit-nn.zip` estar documentada; o directorio `src/` estar vazio e o ZIP haber sido verificado.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [CodingConventions.md](Docs/CodingConventions.md) — Convenções de programação | Docs/CodingConventions.md |
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) — Regras de entregas e registos | Docs/DeliveryAndRecords.md |

## Milestone M0 — Solution foundation

**Work scope:** Criar a solução sem projetos e os registos globais iniciais.

**Acceptance criteria:** [DrawKit.sln](DrawKit.sln), [README.md](README.md), [CHANGELOG.md](CHANGELOG.md) e [ArchitecturalMilestones.md](ArchitecturalMilestones.md) existem; o directorio `src/` está vazio e integridade do ZIP foi verificada.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [ArchitecturalMilestones.md](ArchitecturalMilestones.md) — registo global | ArchitecturalMilestones.md |
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [CHANGELOG.md](CHANGELOG.md) — registo global | CHANGELOG.md |
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [README.md](README.md) — apresentação da solução | README.md |
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [DrawKit.sln](DrawKit.sln) — solução sem projetos | DrawKit.sln |