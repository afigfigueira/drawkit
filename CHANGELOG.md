# Changelog — DrawKit

Registo de alterações **realizadas** à solução. Identificadores sequenciais, entradas em ordem inversa e datas no formato YYYY-MM-DD.

## Record Format

| Column | Description |
|---|---|
| **#** | Identificador sequencial do evento. |
| **Date** | Data real do evento. |
| **Author** | Autor da alteração, quando identificado. |
| **Type** | Tipo de alteração. |
| **Document** | Ficheiro ou âmbito afetado. |
| **Impact** | Nível de impacto. |
| **Description** | Alteração efetivamente realizada e estado de validação. |

## Change Types

Created, Completed, Updated, Extended, Corrected, Refactored, Renamed, Moved, Deprecated, Removed, Superseded, Reviewed, Validated.

## Impact Levels

Major, Minor, Editorial, Repository, Correction.

## Entries

| # | Date | Author | Type | Document | Impact | Description |
|---|---|---|---|---|---|---|
| 2 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Docs/CodingConventions.md](Docs/CodingConventions.md); [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md); [README.md](README.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Formalizadas as convenções C#, a documentação prévia de namespaces e tipos, a gestão dos registos e o esquema `NN-Âmbito-nn.zip`, tratando DrawKit como âmbito próprio. Entrega `02-DrawKit-02.zip`. `src/` permanece vazio; compilação não aplicável. |
| 1 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [DrawKit.sln](DrawKit.sln); [README.md](README.md); [CHANGELOG.md](CHANGELOG.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md); `src/` | Repository | Criada a estrutura inicial da solução, sem projetos, e os dois registos globais. Entrega `01-DrawKit-01.zip`. Verificada a estrutura do arquivo; compilação não executada. |
