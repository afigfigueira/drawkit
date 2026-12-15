# Architectural Milestones — DrawKit.Core

Registo de planeamento e execução do projeto. Milestones e registos de trabalho apresentados em **ordem inversa**. Datas em YYYY-MM-DD. Os estados `O`, `S`, `C` significam Open, Started e Completed; a conclusão de um registo não implica compilação, aprovação arquitetural ou validação funcional.

## Milestone M7 — Implementação e validação da integração DrawPoint2D/DrawVector2D

**Work scope:** Implementar a sobrecarga `DrawPoint2D.Translate(DrawVector2D)` após especificação, preparar testes PVI-001–PVI-008 no projeto de testes e reunir evidências da validação local em entregas distintas.

**Acceptance criteria:** Sobrecarga conforme a especificação M6, documentação XML, testes especificados, implementados e executados com evidência de compilação e execução; compatibilidade preservada com `Translate(double, double)` e com os ciclos já validados. A conclusão técnica não implica aprovação arquitetural formal.

**Milestone Status:** In Progress

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-09 | 2026-12-09 | 2026-12-14 | [DrawPoint2D.cs](Geometry/DrawPoint2D.cs) — sobrecarga Translate(DrawVector2D) implementada; testes PVI-001–PVI-008 e validação local pendentes | Geometry/DrawPoint2D.cs |

## Milestone M6 — Especificação de integração entre ponto e vector

**Work scope:** Especificar a semântica, API, invariantes, casos extremos, exemplos e plano de testes para a integração de `DrawPoint2D` com `DrawVector2D`, antes de modificar a implementação.

**Acceptance criteria:** Documento [DrawPoint2DVectorIntegration.md](Geometry/Docs/DrawPoint2DVectorIntegration.md) criado, com contrato e cenários PVI-001–PVI-008; registos locais atualizados. A conclusão não equivale à implementação ou aprovação arquitetural.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [DrawPoint2DVectorIntegration.md](Geometry/Docs/DrawPoint2DVectorIntegration.md) — especificação criada | Geometry/Docs/DrawPoint2DVectorIntegration.md |

## Milestone M5 — DrawVector2D implementation and technical validation

**Work scope:** Implementar [DrawVector2D.cs](Geometry/DrawVector2D.cs) após a especificação, preparar os testes automatizados e analisar as evidências de compilação e execução local, em entregas separadas.

**Acceptance criteria:** Código e documentação XML conformes ao contrato final; testes V2D-001 a V2D-017 especificados, implementados e executados nos respetivos âmbitos; registos e evidências verificáveis. Nenhuma implementação ou validação é antecipada pela criação deste milestone.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-08 | 2026-12-08 | 2026-12-09 | [DrawVector2D.cs](Geometry/DrawVector2D.cs) — implementação e validação técnica concluídas; evidências da execução local da Entrega 29 e relatório global da Entrega 30; 70 testes aprovados na solução, incluindo 33 de DrawVector2D | Geometry/DrawVector2D.cs |

## Milestone M4 — DrawVector2D object specification

**Work scope:** Documentar individualmente o conceito vectorial 2D, API, invariantes, política numérica, exceções, exemplos, limitações e cenários de teste, antes de implementar código.

**Acceptance criteria:** Documento [DrawVector2D.md](Geometry/Docs/DrawVector2D.md) criado com os requisitos técnicos, cenários e decisões abertas, e registos locais atualizados. A criação documental não é aprovação arquitetural nem validação de software.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-08 | 2026-12-08 | 2026-12-08 | [DrawVector2D.md](Geometry/Docs/DrawVector2D.md) — especificação individual criada | Geometry/Docs/DrawVector2D.md |

## Milestone M3 — DrawPoint2D implementation and validation

**Work scope:** Implementar [DrawPoint2D.cs](Geometry/DrawPoint2D.cs) segundo a especificação individual, documentar a API pública em XML e validar compilação e cenários de teste.

**Acceptance criteria:** Contrato analisado, código implementado e compilado em `net10.0` sem dependências de interface gráfica; testes P2D-001 a P2D-017 executados e registados. A mera criação do código não conclui este milestone.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-08 | [DrawPoint2D.cs](Geometry/DrawPoint2D.cs) — implementação, compilação e testes validados; evidência na Entrega 19 e registo global na Entrega 20 | Geometry/DrawPoint2D.cs |

## Milestone M2 — DrawPoint2D object specification

**Work scope:** Criar a documentação individual do tipo geométrico `DrawPoint2D`, incluindo responsabilidades, API, invariantes, erros, exemplos, limitações e critérios de teste.

**Acceptance criteria:** [DrawPoint2D.md](Geometry/Docs/DrawPoint2D.md) criado, com contrato detalhado e cenários de validação, e registos atualizados. A conclusão deste milestone **não representa aprovação do contrato, compilação nem execução de testes**.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [DrawPoint2D.md](Geometry/Docs/DrawPoint2D.md) — especificação individual | Geometry/Docs/DrawPoint2D.md |

## Milestone M1 — Geometry namespace documentation

**Work scope:** Documentar o propósito, responsabilidades, dependências, limitações, extensões e critérios de validação do namespace `DrawKit.Core.Geometry`, antes de criar qualquer tipo geométrico.

**Acceptance criteria:** [README.md](Geometry/Docs/README.md) criado com especificação arquitetural e registo atualizado. A aprovação da arquitetura é independente da mera criação do ficheiro.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [README.md](Geometry/Docs/README.md) — Geometry namespace | Geometry/Docs/README.md |

## Milestone M0 — Project foundation

**Work scope:** Criar `DrawKit.Core` como biblioteca .NET 10 sem dependências WPF, os diretórios iniciais e os registos locais.

**Acceptance criteria:** Ficheiro `.csproj`, diretórios e registos locais presentes, projeto referenciado na solução, arquivo verificável. Não estão previstos nesta etapa tipos C# nem compilação.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [CHANGELOG.md](CHANGELOG.md) — registo local | DrawKit.Core/CHANGELOG.md |
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [ArchitecturalMilestones.md](ArchitecturalMilestones.md) — registo local | DrawKit.Core/ArchitecturalMilestones.md |
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [DrawKit.Core.csproj](DrawKit.Core.csproj) — projeto e diretórios | DrawKit.Core/DrawKit.Core.csproj |
