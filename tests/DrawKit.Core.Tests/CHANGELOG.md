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
| 3 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [CHANGELOG.md](CHANGELOG.md) | Repository | Criado o registo de alterações do projeto de testes, sem eventos de validação. Entrega `09-DrawKit.Core.Tests-01.zip`. |
| 2 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Repository | Criado o plano local para a documentação, implementação e revisão dos testes. Entrega `09-DrawKit.Core.Tests-01.zip`. |
| 1 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [DrawKit.Core.Tests.csproj](DrawKit.Core.Tests.csproj); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Repository | Criado o projeto de testes `net10.0`, com xUnit, adaptador VSTest e referência a DrawKit.Core; concluído apenas o trabalho estrutural M0. Compilação, restauro NuGet e testes pendentes. Entrega `09-DrawKit.Core.Tests-01.zip`. |
