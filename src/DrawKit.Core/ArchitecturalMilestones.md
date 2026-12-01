# Architectural Milestones — DrawKit.Core

Registo de planeamento e execução do projeto. Milestones e registos de trabalho apresentados em **ordem inversa**. Datas em YYYY-MM-DD. Os estados `O`, `S`, `C` significam Open, Started e Completed; a conclusão de um registo não implica compilação, aprovação arquitetural ou validação funcional.

## Milestone M1 — Geometry namespace documentation

**Work scope:** Documentar o propósito, responsabilidades, dependências, limitações, extensões e critérios de validação do namespace `DrawKit.Core.Geometry`, antes de criar qualquer tipo geométrico.

**Acceptance criteria:** `Geometry/Docs/README.md` criado com especificação arquitetural e registo atualizado. A aprovação da arquitetura é independente da mera criação do ficheiro.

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
