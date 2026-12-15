# Changelog — DrawKit.Core

Regista apenas eventos efetivamente realizados neste projeto. Identificadores sequenciais e apresentação em ordem inversa. A coluna `Document` identifica um ficheiro principal; pode acrescentar `; ArchitecturalMilestones.md` quando o registo de trabalho também é alterado. Ver `../../Docs/DeliveryAndRecords.md`.

## Record Format

| Column | Description |
|---|---|
| **#** | Identificador sequencial do evento. |
| **Date** | Data real, YYYY-MM-DD. |
| **Author** | Autor evidenciado. |
| **Type** | Tipo da alteração. |
| **Document** | Um ficheiro principal, opcionalmente associado a [ArchitecturalMilestones.md](ArchitecturalMilestones.md). |
| **Impact** | Major, Minor, Editorial, Repository, Correction. |
| **Description** | Efeito real e limitações de validação. |

## Change Types

Created, Completed, Updated, Extended, Corrected, Refactored, Renamed, Moved, Deprecated, Removed, Superseded, Reviewed, Validated.

## Impact Levels

Major, Minor, Editorial, Repository, Correction.

## Entries

| # | Date | Author | Type | Document | Impact | Description |
|---|---|---|---|---|---|---|
| 16 | 2026-12-14 | Arnaldo Figueira; GPT-6.2 Sol | Validated | [Geometry/DrawPoint2D.cs](Geometry/DrawPoint2D.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Formalizada a conclusão de M7 (S → C), com base na execução local da Entrega 36 e na evidência global da Entrega 37: compilação net10.0 sem erros ou avisos, 81/81 testes aprovados (11/11 PVI) e independência de renderização confirmada nos ficheiros relevantes examinados. Sem aprovação arquitetural formal. Entrega `38-DrawKit.Core-11.zip`. |
| 15 | 2026-12-14 | Arnaldo Figueira; GPT-6.2 Sol | Updated |  [Geometry/Docs/DrawPoint2DVectorIntegration.md](Geometry/Docs/DrawPoint2DVectorIntegration.md) | Editorial | Atualizado o estado da integração, os resultados e as limitações da evidência da validação PVI-001–PVI-008; corrigida a previsão de 12 para 11 testes PVI efetivos. Entrega `38-DrawKit.Core-11.zip`. |
| 14 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Geometry/DrawPoint2D.cs](Geometry/DrawPoint2D.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Acrescentada a sobrecarga `DrawPoint2D.Translate(DrawVector2D)`, delegando na sobrecarga de componentes e preservando a política de overflow e a imutabilidade. M7 passou de O para S; testes PVI-001–PVI-008, compilação e validação local ainda pendentes. Entrega `33-DrawKit.Core-10.zip`. |
| 13 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/DrawPoint2DVectorIntegration.md](Geometry/Docs/DrawPoint2DVectorIntegration.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Especificada a sobrecarga proposta `DrawPoint2D.Translate(DrawVector2D)`, respetivos invariantes, exceções, exemplos e cenários PVI-001–PVI-008. M6 concluído quanto à especificação e M7 planeado; código, testes e validação ainda pendentes. Entrega `32-DrawKit.Core-09.zip`. |
| 12 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Validated | [Geometry/DrawVector2D.cs](Geometry/DrawVector2D.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Formalizada a conclusão de M5 (S → C) com base na validação local da Entrega 29 e evidência registada na Entrega 30: .NET 10.0.403, compilação sem erros ou avisos, 70 testes aprovados na solução (33 de DrawVector2D, incluindo seis dos exemplos). Não houve compilação literal dos blocos Markdown nem aprovação arquitetural formal. Entrega `31-DrawKit.Core-08.zip`. |
| 11 | 2026-12-09 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Geometry/Docs/DrawVector2D.md](Geometry/Docs/DrawVector2D.md) | Editorial | Corrigido o estado obsoleto de API não implementada, documentadas as evidências técnicas V2D-001–V2D-017 e a limitação relativa aos exemplos Markdown; preservada a distinção entre validação técnica e aprovação arquitetural. Entrega `31-DrawKit.Core-08.zip`. |
| 10 | 2026-12-08 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/DrawVector2D.cs](Geometry/DrawVector2D.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Implementado DrawVector2D conforme a especificação de M4, com componentes finitas, operações vectoriais, escala, produtos, norma escalada, igualdade e documentação XML. M5 passou de O para S; compilação e testes V2D-001–V2D-017 pendentes. Entrega `23-DrawKit.Core-07.zip`. |
| 9 | 2026-12-08 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/DrawVector2D.md](Geometry/Docs/DrawVector2D.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Criada a especificação individual de DrawVector2D com semântica vectorial, contratos, política numérica, exemplos e cenários V2D-001–V2D-017; M4 concluído quanto à criação documental e M5 planeado, sem código ou testes implementados. Entrega `22-DrawKit.Core-06.zip`. |
| 8 | 2026-12-08 | Arnaldo Figueira; GPT-6.2 Sol | Validated | [Geometry/DrawPoint2D.cs](Geometry/DrawPoint2D.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Formalizada a conclusão de M3 (S → C) a partir das evidências das Entregas 19 e 20: compilação .NET 10 sem erros ou avisos, 37 testes aprovados, incluindo sete testes de conformidade dos exemplos. A verificação não compila literalmente os blocos Markdown nem constitui aprovação arquitetural formal. Entrega `21-DrawKit.Core-05.zip`. |
| 7 | 2026-12-08 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Geometry/Docs/DrawPoint2D.md](Geometry/Docs/DrawPoint2D.md) | Editorial | Atualizado o estado histórico de especificação para implementação e validação técnica com evidência documental; preservada a distinção entre testes xUnit de conformidade e compilação literal dos exemplos, bem como a aprovação arquitetural ainda não formalizada. Entrega `21-DrawKit.Core-05.zip`. |
| 6 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/DrawPoint2D.cs](Geometry/DrawPoint2D.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Implementada a estrutura imutável DrawPoint2D conforme o contrato de M2, com validação por double.IsFinite, distâncias, translação, comparação e documentação XML. O registo M3 passou de O para S; compilação .NET 10 e testes P2D-001–P2D-017 continuam pendentes. Entrega `07-DrawKit.Core-04.zip`. |
| 5 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/DrawPoint2D.md](Geometry/Docs/DrawPoint2D.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Criada a especificação completa de `DrawPoint2D` com contratos, invariantes, exemplos C#, limitações e testes P2D-001 a P2D-017; concluído apenas o registo documental M2, mantendo M3 aberto e a aprovação e validação pendentes. Entrega `06-DrawKit.Core-03.zip`. |
| 4 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Geometry/Docs/README.md](Geometry/Docs/README.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Criada a especificação arquitetural de `DrawKit.Core.Geometry`, incluindo propósito, limites, dependências, exemplos conceptuais e critérios de validação; concluído o registo de trabalho M1 relativo à criação documental, sem aprovação do desenho nem implementação C#. Entrega `05-DrawKit.Core-02.zip`. |
| 3 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [CHANGELOG.md](CHANGELOG.md) | Repository | Criado o registo local de alterações, com uma entrada por ficheiro principal. Entrega `04-DrawKit.Core-01.zip`. |
| 2 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Repository | Criado o registo local; M0 concluído quanto à criação estrutural e M1 reservado à documentação Geometry. Entrega `04-DrawKit.Core-01.zip`. |
| 1 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [DrawKit.Core.csproj](DrawKit.Core.csproj); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Repository | Criado o projeto .NET 10 independente de WPF, com estrutura inicial de diretórios; estado de trabalho M0 concluído. Ainda sem classes, compilação ou testes. Entrega `04-DrawKit.Core-01.zip`. |
