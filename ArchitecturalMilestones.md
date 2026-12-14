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

## Milestone M8 — Local validation evidence for DrawPoint2D/DrawVector2D integration

**Work scope:** Receber e analisar os resultados da Entrega 36, confirmar os testes de integração PVI e o critério PVI-008 (compilação e ausência de dependências de renderização no núcleo), e registar a diferença entre a contagem prevista e a efetiva. Sem alterar os milestones locais de `DrawKit.Core`.

**Acceptance criteria:** Relatórios locais efetivamente recebidos; build e testes verificáveis; onze resultados PVI aprovados; configuração e dependências inspecionadas; identidade dos ficheiros essenciais confirmada; limitações explicitadas.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-14 | 2026-12-14 | 2026-12-14 | [2026-12-14-Delivery36.md](Docs/ValidationEvidence/2026-12-14-Delivery36.md) — Receção e avaliação da compilação e 81 testes aprovados da Entrega 36, incluindo PVI-008 | Docs/ValidationEvidence/2026-12-14-Delivery36.md |

## Milestone M7 — Local validation evidence for DrawVector2D

**Work scope:** Receber e analisar os relatórios da execução da Entrega 29, verificar a compilação, o conjunto de testes de `DrawVector2D` e os seis exemplos V2D-017, sem alterar os registos locais de `DrawKit.Core`.

**Acceptance criteria:** Evidência local efetivamente recebida; compilação com resultado verificável; resultados xUnit identificados; limitações de verificação dos exemplos documentadas; identidade de ficheiros críticos verificada.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-09 | 2026-12-09 | 2026-12-09 | [2026-12-09-Delivery29.md](Docs/ValidationEvidence/2026-12-09-Delivery29.md) — Receção e avaliação da compilação e de 70 testes aprovados da Entrega 29 | Docs/ValidationEvidence/2026-12-09-Delivery29.md |

## Milestone M6 — Local compilation, automated tests and evidence assessment

**Work scope:** Executar a compilação e os testes no computador local, recolher evidências, analisar resultados e corrigir eventuais falhas.

**Acceptance criteria:** Relatórios de compilação e testes efetivamente recebidos e analisados; critérios de aceitação de `DrawPoint2D` comprovados ou falhas documentadas e corrigidas; nenhuma validação presumida.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-08 | 2026-12-08 | 2026-12-08 | [2026-12-08-Delivery19.md](Docs/ValidationEvidence/2026-12-08-Delivery19.md) — Receção e avaliação da compilação e 37 testes aprovados da Entrega 19 | Docs/ValidationEvidence/2026-12-08-Delivery19.md |
| C | 2026-12-08 | 2026-12-08 | 2026-12-08 | [DrawPoint2DExamplesTests.Review.md](tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DExamplesTests.Review.md) — Revisão estática dos sete testes de conformidade (não executados) | tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DExamplesTests.Review.md |
| C | 2026-12-03 | 2026-12-03 | 2026-12-03 | [DrawPoint2DExamplesTests.cs](tests/DrawKit.Core.Tests/Geometry/DrawPoint2DExamplesTests.cs) — Implementação dos testes de conformidade EX-P2D-6.1–6.7 (ainda não executados) | tests/DrawKit.Core.Tests/Geometry/DrawPoint2DExamplesTests.cs |
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [DrawPoint2DExamplesTests.md](tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DExamplesTests.md) — Especificação de testes de conformidade dos exemplos (P2D-017) | tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DExamplesTests.md |
| C | 2026-12-02 | 2026-12-02 | 2026-12-08 | [2026-12-02-P2D-017-ExamplesReview.md](Docs/ValidationEvidence/2026-12-02-P2D-017-ExamplesReview.md) — Verificação executável de P2D-017 e conclusão dos critérios de validação | Docs/ValidationEvidence/2026-12-02-P2D-017-ExamplesReview.md |
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [2026-12-02-P2D-017-ExamplesReview.md](Docs/ValidationEvidence/2026-12-02-P2D-017-ExamplesReview.md) — Revisão estática dos exemplos 6.1–6.7 e identificação de evidências em falta | Docs/ValidationEvidence/2026-12-02-P2D-017-ExamplesReview.md |
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [2026-12-02-Delivery14.md](Docs/ValidationEvidence/2026-12-02-Delivery14.md) — Receção e análise inicial dos resultados da compilação e testes locais (Entrega 14) | Docs/ValidationEvidence/2026-12-02-Delivery14.md

## Milestone M5 — Automated test infrastructure and execution scripts

**Work scope:** Criar o projeto `DrawKit.Core.Tests` e os seus registos, documentação de `Geometry`, especificação e implementação dos testes de `DrawPoint2D` e script reprodutível de execução.

**Acceptance criteria:** Cada elemento tem a sua entrega e registo apropriados; testes P2D-001–P2D-017 com resultados esperados definidos e implementados; script de execução e relatório documentados; revisão estática efetuada antes de solicitar execução local. O milestone não comprova execução.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-02 | 2026-12-02 | [RunValidation.bat](Scripts/RunValidation.bat) — Launcher CMD da validação local | Scripts/RunValidation.bat |
| C | 2026-12-01 | 2026-12-02 | 2026-12-02 | [RunValidation.ps1](Scripts/RunValidation.ps1) — Script e documentação da execução local | Scripts/RunValidation.ps1 |
| C | 2026-12-02 | 2026-12-02 | 2026-12-02 | [DrawPoint2DTests.Review.md](tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DTests.Review.md) — Revisão estática dos testes de DrawPoint2D | tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DTests.Review.md |
| C | 2026-12-01 | 2026-12-02 | 2026-12-02 | [DrawPoint2DTests.cs](tests/DrawKit.Core.Tests/Geometry/DrawPoint2DTests.cs) — Testes automatizados de DrawPoint2D | tests/DrawKit.Core.Tests/Geometry/DrawPoint2DTests.cs |
| C | 2026-12-01 | 2026-12-02 | 2026-12-02 | [DrawPoint2DTests.md](tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DTests.md) — Especificação individual de DrawPoint2DTests | tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DTests.md |
| C | 2026-12-01 | 2026-12-02 | 2026-12-02 | [README.md](tests/DrawKit.Core.Tests/Geometry/Docs/README.md) — Documentação de Geometry para testes | tests/DrawKit.Core.Tests/Geometry/Docs/README.md |
| C | 2026-12-01 | 2026-12-02 | 2026-12-02 | [Tests.csproj](tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj) — Criação do projeto e registos próprios | tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj |

## Milestone M4 — Test strategy and external validation planning

**Work scope:** Formalizar a estratégia de testes automatizados, a execução de compilação e testes em Visual Studio 2026/.NET 10, os relatórios e o calendário de entregas; manter intacto o projeto `DrawKit.Core` nesta etapa.

**Acceptance criteria:** `Docs/ValidationWorkflow.md` criado; `Docs/DeliveryAndRecords.md` atualizado com a sequência oficial e a política de evidências; registos globais em ordem inversa. Sem criação de testes, código ou relatórios de execução.

**Milestone Status:** Completed

| #Status | Order Date | Start Date | Completion Date | Document | Path |
|---|---|---|---|---|---|
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) — Regras de entrega e evidência de validação | Docs/DeliveryAndRecords.md |
| C | 2026-12-01 | 2026-12-01 | 2026-12-01 | [ValidationWorkflow.md](Docs/ValidationWorkflow.md) — Estratégia de testes e validação local | Docs/ValidationWorkflow.md |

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