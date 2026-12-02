# Architectural Milestones — DrawKit.Core.Tests

Milestones e registos de trabalho em ordem inversa, datas em `YYYY-MM-DD`.

**Record Status:** `O` (Open: datas de início e conclusão vazias); `S` (Started: início preenchido, conclusão vazia); `C` (Completed: início e conclusão preenchidos).

**Milestone Status:** Not Started se todos os registos estão `O`; In Progress se há progresso mas ainda faltam registos; Completed se todos estão `C`.

A conclusão da criação documental ou do projeto não implica compilação, execução dos testes ou validação da biblioteca.

## Milestone M4 — Static review and local validation preparation

**Work scope:** Rever o projeto e os testes implementados e preparar a execução local e a análise dos relatórios da solução.

**Acceptance criteria:** Revisão estática documentada; configuração e critérios de execução definidos, sem presumir que os testes foram executados.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [DrawPoint2DTests.Review.md](Geometry/Docs/DrawPoint2DTests.Review.md) — Revisão estática e preparação | Geometry/Docs/DrawPoint2DTests.Review.md |

## Milestone M3 — DrawPoint2D automated test implementation

**Work scope:** Implementar os cenários P2D-001 a P2D-017 conforme a especificação individual de testes.

**Acceptance criteria:** Ficheiro de testes criado, casos identificáveis e verificados por inspeção com os resultados esperados. Não implica execução.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [DrawPoint2DTests.cs](Geometry/DrawPoint2DTests.cs) — Implementação de DrawPoint2DTests | Geometry/DrawPoint2DTests.cs |

## Milestone M2 — Test documentation

**Work scope:** Documentar o namespace de testes Geometry e depois especificar os testes de DrawPoint2D antes da sua implementação.

**Acceptance criteria:** Documentos criados com contratos, cobertura, cenários, resultados esperados, limitações e dependências; cada documento entregue separadamente.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [DrawPoint2DTests.md](Geometry/Docs/DrawPoint2DTests.md) — Especificação individual dos testes de DrawPoint2D | Geometry/Docs/DrawPoint2DTests.md |
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [README.md](Geometry/Docs/README.md) — Documentação arquitetural dos testes Geometry | Geometry/Docs/README.md |

## Milestone M1 — Project foundation

**Work scope:** Criar a estrutura do projeto de testes, a referência à biblioteca, as dependências necessárias e os registos locais, integrando o projeto na solução.

**Acceptance criteria:** Projeto `net10.0` presente, dependências e referência especificadas, solução atualizada e registos locais criados; estrutura ZIP íntegra. Não implica restauro, compilação ou execução.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [CHANGELOG.md](CHANGELOG.md) — registo local | CHANGELOG.md |
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [ArchitecturalMilestones.md](ArchitecturalMilestones.md) — milestones locais | ArchitecturalMilestones.md |
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [DrawKit.Core.Tests.csproj](DrawKit.Core.Tests.csproj) — projeto e referência | DrawKit.Core.Tests.csproj |
