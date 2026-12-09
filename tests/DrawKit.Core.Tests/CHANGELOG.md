# Changelog — DrawKit.Core.Tests

Registo dos eventos realizados no projeto de testes. Entradas em ordem inversa, identificadores sequenciais, datas `YYYY-MM-DD`. A coluna `Document` inclui um único ficheiro principal; pode associar `ArchitecturalMilestones.md` quando este registo também é modificado pelo evento.

## Record Format

| Column | Description |
|---|---|
| **#** | Identificador sequencial do evento. |
| **Date** | Data do evento. |
| **Author** | Autor da alteração. |
| **Type** | Tipo do evento. |
| **Document** | Um ficheiro principal; associação opcional a ArchitecturalMilestones.md. |
| **Impact** | Major, Minor, Editorial, Repository ou Correction. |
| **Description** | Alteração efetivamente realizada. |

## Change Types

Created, Completed, Updated, Extended, Corrected, Refactored, Renamed, Moved, Deprecated, Removed, Superseded, Reviewed, Validated.

## Impact Levels

Major, Minor, Editorial, Repository, Correction.

## Entries

| # | Date | Author | Type | Document | Impact | Description |
|---|---|---|---|---|---|---|
| 18 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/DrawPoint2DVectorIntegrationTests.cs](Geometry/DrawPoint2DVectorIntegrationTests.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Implementados testes xUnit para PVI-001–PVI-007, abrangendo equivalência de sobrecargas, imutabilidade, casos fracionários, overflow e valores default. Em M12, a implementação passou de O para C e a revisão estática permanece O. PVI-008 e execução local pendentes. Entrega `35-DrawKit.Core.Tests-16.zip`. |
| 17 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/DrawPoint2DVectorIntegrationTests.md](Geometry/Docs/DrawPoint2DVectorIntegrationTests.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Criada a especificação PVI-001–PVI-008 para a integração de DrawPoint2D com DrawVector2D; M11 concluído documentalmente e M12 planeado para implementação e revisão estática. Nenhum código ou teste executado. Entrega `34-DrawKit.Core.Tests-15.zip`. |
| 16 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Reviewed | [Geometry/Docs/DrawVector2DExamplesTests.Review.md](Geometry/Docs/DrawVector2DExamplesTests.Review.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Concluída a revisão estática dos seis testes EX-V2D-6.1–6.6, documentadas a rastreabilidade, as limitações e as verificações externas pendentes; tarefa de revisão e milestone M10 passaram de O para C no âmbito documental. Não houve compilação nem execução local. Entrega `29-DrawKit.Core.Tests-14.zip`. |
| 15 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/DrawVector2DExamplesTests.cs](Geometry/DrawVector2DExamplesTests.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Implementados seis testes xUnit de conformidade EX-V2D-6.1–6.6, reproduzindo os exemplos documentados, com exceções e imutabilidade; tarefa de implementação de M10 passou de O para C, enquanto a revisão estática permanece O. Compilação e execução não efetuadas. Entrega `28-DrawKit.Core.Tests-13.zip`. |
| 14 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/DrawVector2DExamplesTests.md](Geometry/Docs/DrawVector2DExamplesTests.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Especificados os seis testes de conformidade EX-V2D-6.1–6.6, com resultados esperados e limites de evidência; M9 concluído documentalmente e M10 planeado. Não foram criados nem executados testes. Entrega `27-DrawKit.Core.Tests-12.zip`. |
| 13 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Reviewed | [Geometry/Docs/DrawVector2DTests.Review.md](Geometry/Docs/DrawVector2DTests.Review.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Documentada revisão estática dos testes V2D-001–015, com cobertura identificada e limitação do teste de cultura V2D-015; M8 transitou de S para C no âmbito de implementação/revisão. V2D-016/017 e execução local permanecem pendentes. Entrega `26-DrawKit.Core.Tests-11.zip`. |
| 12 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/DrawVector2DTests.cs](Geometry/DrawVector2DTests.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Implementados os testes unitários dos cenários V2D-001 a V2D-015, incluindo argumentos inválidos, IEEE 754, operações, igualdade e formatação; a tarefa de implementação M8 passou a C, permanecendo a revisão estática O. V2D-016/017 e execução local pendentes. Entrega `25-DrawKit.Core.Tests-10.zip`. |
| 11 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/DrawVector2DTests.md](Geometry/Docs/DrawVector2DTests.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Especificados os cenários V2D-001–017 com entradas, resultados esperados e limitações; M7 documental concluído e M8 de implementação/revisão planeado. Nenhum código de teste criado ou executado. Entrega `24-DrawKit.Core.Tests-09.zip`. |
| 10 | 2026-12-08 | Arnaldo Figueira; GPT-6.2 Sol | Reviewed | [Geometry/Docs/DrawPoint2DExamplesTests.Review.md](Geometry/Docs/DrawPoint2DExamplesTests.Review.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Documentada a revisão estática dos sete testes EX-P2D-6.1–6.7, sem alterações ao código; M6 local transitou de S para C no âmbito da revisão. Compilação e execução permanecem pendentes. Entrega `19-DrawKit.Core.Tests-08.zip`. |
| 9 | 2026-12-03 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/DrawPoint2DExamplesTests.cs](Geometry/DrawPoint2DExamplesTests.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Implementados sete testes xUnit EX-P2D-6.1–6.7 com saída equivalente determinística, sem alterações ao estado global; M6 passou a In Progress, revisão estática e execução local pendentes. Entrega `18-DrawKit.Core.Tests-07.zip`. |
| 8 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/DrawPoint2DExamplesTests.md](Geometry/Docs/DrawPoint2DExamplesTests.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Especificados os sete testes de conformidade dos exemplos EX-P2D-6.1–6.7; milestone M5 de especificação concluído e M6 de implementação planeado. P2D-017 permanece pendente de implementação e execução. Entrega `17-DrawKit.Core.Tests-06.zip`. |
| 7 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/DrawPoint2DTests.Review.md](Geometry/Docs/DrawPoint2DTests.Review.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Documentada a revisão estática dos cenários P2D-001–015 e os requisitos de execução externa P2D-016/017; M4 transitou de O para C pelo âmbito documental. Nenhuma compilação ou execução realizada. Entrega `13-DrawKit.Core.Tests-05.zip`. |
| 6 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/DrawPoint2DTests.cs](Geometry/DrawPoint2DTests.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Implementados os testes automatizados de P2D-001 a P2D-015, com casos parametrizados e isolamento da alteração temporária de cultura; M3 passou de O para C pela criação do código conforme a especificação, sem compilação ou execução. P2D-016 e P2D-017 permanecem critérios de validação externa. Entrega `12-DrawKit.Core.Tests-04.zip`. |
| 5 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/DrawPoint2DTests.md](Geometry/Docs/DrawPoint2DTests.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Especificados individualmente os cenários P2D-001 a P2D-017, incluindo resultados esperados, variações e distinção entre testes unitários e validação de compilação; tarefa documental M2 passou de O para C. Código de teste e execução pendentes. Entrega `11-DrawKit.Core.Tests-03.zip`. |
| 4 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/README.md](Geometry/Docs/README.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Documentada a arquitetura do namespace de testes Geometry, com responsabilidades, estratégias, convenções, limites e critérios de aceitação; tarefa arquitetural de M2 passou de O para C. Sem testes implementados ou executados. Entrega `10-DrawKit.Core.Tests-02.zip`. |
| 3 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [CHANGELOG.md](CHANGELOG.md) | Repository | Criado o registo de alterações do projeto de testes, sem eventos de validação. Entrega `09-DrawKit.Core.Tests-01.zip`. |
| 2 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Repository | Criado o plano local para a documentação, implementação e revisão dos testes. Entrega `09-DrawKit.Core.Tests-01.zip`. |
| 1 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [DrawKit.Core.Tests.csproj](DrawKit.Core.Tests.csproj); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Repository | Criado o projeto de testes `net10.0`, com xUnit, adaptador VSTest e referência a DrawKit.Core; concluído apenas o trabalho estrutural M0. Compilação, restauro NuGet e testes pendentes. Entrega `09-DrawKit.Core.Tests-01.zip`. |
