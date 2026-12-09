# Architectural Milestones — DrawKit.Core.Tests

Milestones e registos de trabalho em ordem inversa, datas em `YYYY-MM-DD`.

**Record Status:** `O` (Open: datas de início e conclusão vazias); `S` (Started: início preenchido, conclusão vazia); `C` (Completed: início e conclusão preenchidos).

**Milestone Status:** Not Started se todos os registos estão `O`; In Progress se há progresso mas ainda faltam registos; Completed se todos estão `C`.

A conclusão da criação documental ou do projeto não implica compilação, execução dos testes ou validação da biblioteca.

## Milestone M12 — DrawPoint2D/DrawVector2D integration test implementation and static review

**Work scope:** Implementar os cenários funcionais PVI-001 a PVI-007 em `Geometry/DrawPoint2DVectorIntegrationTests.cs` e documentar a respetiva revisão estática em entrega separada; PVI-008 é validado posteriormente por execução local.

**Acceptance criteria:** Testes xUnit rastreáveis, coerentes com a sobrecarga `Translate(DrawVector2D)`; revisão documentada; nenhuma validação local presumida.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawPoint2DVectorIntegrationTests.Review.md](Geometry/Docs/DrawPoint2DVectorIntegrationTests.Review.md) — Revisão estática dos testes PVI | Geometry/Docs/DrawPoint2DVectorIntegrationTests.Review.md |
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawPoint2DVectorIntegrationTests.cs](Geometry/DrawPoint2DVectorIntegrationTests.cs) — Implementação dos testes PVI | Geometry/DrawPoint2DVectorIntegrationTests.cs |

## Milestone M11 — DrawPoint2D/DrawVector2D integration test specification

**Work scope:** Especificar os oito cenários PVI-001 a PVI-008 de translação de um ponto por um vector, distinguindo testes unitários e verificação de integração local.

**Acceptance criteria:** Matriz rastreável, dados e resultados esperados, exceções, limitação numérica, metodologia de teste e critérios de validação definidos antes da implementação C#.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawPoint2DVectorIntegrationTests.md](Geometry/Docs/DrawPoint2DVectorIntegrationTests.md) — Especificação dos testes PVI de DrawPoint2D/DrawVector2D | Geometry/Docs/DrawPoint2DVectorIntegrationTests.md |

## Milestone M10 — DrawVector2D example conformance implementation and static review

**Work scope:** Implementar os seis testes EX-V2D-6.1–6.6 e documentar a revisão estática em entrega separada, após a especificação M9.

**Acceptance criteria:** `DrawVector2DExamplesTests.cs` com seis casos rastreáveis; revisão documentada; ausência de pressupostos de compilação e execução local.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawVector2DExamplesTests.Review.md](Geometry/Docs/DrawVector2DExamplesTests.Review.md) — Revisão estática dos testes dos exemplos de DrawVector2D | Geometry/Docs/DrawVector2DExamplesTests.Review.md |
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawVector2DExamplesTests.cs](Geometry/DrawVector2DExamplesTests.cs) — Implementação dos testes dos exemplos de DrawVector2D | Geometry/DrawVector2DExamplesTests.cs |

## Milestone M9 — DrawVector2D example conformance specification

**Work scope:** Especificar individualmente a reprodução dos seis exemplos da secção 6 de `DrawVector2D.md`, no âmbito do critério V2D-017.

**Acceptance criteria:** Matriz EX-V2D-6.1–6.6, resultados esperados, exceções, regras de isolamento e limitações, antes de implementação C#.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawVector2DExamplesTests.md](Geometry/Docs/DrawVector2DExamplesTests.md) — Especificação dos testes dos exemplos de DrawVector2D | Geometry/Docs/DrawVector2DExamplesTests.md |

## Milestone M8 — DrawVector2D automated test implementation and static review

**Work scope:** Implementar os testes unitários de V2D-001 a V2D-015 após a especificação e documentar uma revisão estática independente, em entregas separadas.

**Acceptance criteria:** Testes xUnit rastreáveis, revisão documental concluída e distinção explícita de execução local pendente.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawVector2DTests.Review.md](Geometry/Docs/DrawVector2DTests.Review.md) — Revisão estática dos testes de DrawVector2D | Geometry/Docs/DrawVector2DTests.Review.md |
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawVector2DTests.cs](Geometry/DrawVector2DTests.cs) — Implementação dos testes de DrawVector2D | Geometry/DrawVector2DTests.cs |

## Milestone M7 — DrawVector2D automated test specification

**Work scope:** Especificar individualmente os cenários V2D-001 a V2D-017 do contrato público de DrawVector2D, distinguindo testes unitários e validação de integração.

**Acceptance criteria:** Documento de especificação completo, com rastreabilidade e resultados esperados por cenário, limitações numéricas, convenções e critérios de execução; nenhuma implementação ou teste executado nesta entrega.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawVector2DTests.md](Geometry/Docs/DrawVector2DTests.md) — Especificação dos testes de DrawVector2D | Geometry/Docs/DrawVector2DTests.md |

## Milestone M6 — DrawPoint2D example conformance test implementation

**Work scope:** Implementar os sete testes EX-P2D-6.1 a EX-P2D-6.7 em `Geometry/DrawPoint2DExamplesTests.cs`, após a especificação individual, e documentar a respetiva revisão estática.

**Acceptance criteria:** Testes rastreáveis à documentação de produção, sem dependência gráfica e sem efeitos globais não restaurados; não implica execução local.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-02 |2026-12-08 | 2026-12-08 | [DrawPoint2DExamplesTests.Review.md](Geometry/Docs/DrawPoint2DExamplesTests.Review.md) — Revisão estática dos testes dos exemplos | Geometry/Docs/DrawPoint2DExamplesTests.Review.md |
| C | 2026-12-02 | 2026-12-03 | 2026-12-03 | [DrawPoint2DExamplesTests.cs](Geometry/DrawPoint2DExamplesTests.cs) — Implementação dos testes dos exemplos | Geometry/DrawPoint2DExamplesTests.cs |

## Milestone M5 — DrawPoint2D example conformance test specification

**Work scope:** Especificar individualmente os testes de conformidade dos sete exemplos da secção 6 de [DrawPoint2D.md](../../src/DrawKit.Core/Geometry/Docs/DrawPoint2D.md), no âmbito do critério P2D-017.

**Acceptance criteria:** Matriz EX-P2D-6.1–6.7, resultados esperados, isolamento, limitações e critérios de aceitação documentados antes de qualquer código novo.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [DrawPoint2DExamplesTests.md](Geometry/Docs/DrawPoint2DExamplesTests.md) — Especificação dos testes dos exemplos de DrawPoint2D | Geometry/Docs/DrawPoint2DExamplesTests.md |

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
