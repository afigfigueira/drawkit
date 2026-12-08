# Changelog — DrawKit

Registo de alterações **efetivamente realizadas** na solução. As entradas têm identificadores sequenciais, apresentam-se em ordem inversa e usam datas YYYY-MM-DD. Cada entrada identifica um único ficheiro principal; `ArchitecturalMilestones.md` pode surgir em segundo lugar quando também tenha sido alterado nesse evento, independentemente do tipo de alteração. Ver [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md).

## Record Format

| Column | Description |
|---|---|
| **#** | Identificador sequencial do evento. |
| **Date** | Data real do evento. |
| **Author** | Autor da alteração, quando identificado. |
| **Type** | Tipo de alteração. |
| **Document** | Um ficheiro principal; opcionalmente `; ArchitecturalMilestones.md` quando o registo também muda. |
| **Impact** | Nível de impacto. |
| **Description** | Alteração efetivamente realizada e estado de validação. |

## Change Types

Created, Completed, Updated, Extended, Corrected, Refactored, Renamed, Moved, Deprecated, Removed, Superseded, Reviewed, Validated.

## Impact Levels

Major, Minor, Editorial, Repository, Correction.

## Entries

| # | Date | Author | Type | Document | Impact | Description |
|---|---|---|---|---|---|---|
| 52 | 2026-12-08 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado após revisão estática dos sete testes de exemplos; P2D-017 permanece por validar. |
| 51 | 2026-12-08 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Registada a Entrega 19 na sequência global e local de `DrawKit.Core.Tests`; entrega cumulativa, sem execução local. |
| 50 | 2026-12-08 | Arnaldo Figueira; GPT-6.2 Sol | Reviewed | [tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DExamplesTests.Review.md](tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DExamplesTests.Review.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Registada revisão estática dos testes EX-P2D-6.1–6.7; M6 global permanece In Progress devido à ausência de resultados locais dos sete testes. Entrega `19-DrawKit.Core.Tests-08.zip`. |
| 49 | 2026-12-03 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado após a implementação dos sete testes dos exemplos; sem novos resultados de execução. |
| 48 | 2026-12-03 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Registada a Entrega 18 no catálogo cumulativo, mantendo a sequência local de DrawKit.Core.Tests. |
| 47 | 2026-12-03 | Arnaldo Figueira; GPT-6.2 Sol | Created | [tests/DrawKit.Core.Tests/Geometry/DrawPoint2DExamplesTests.cs](tests/DrawKit.Core.Tests/Geometry/DrawPoint2DExamplesTests.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Implementados sete testes xUnit correspondentes aos exemplos 6.1–6.7; registado progresso de M6 global sem atribuir validação a P2D-017. Entrega `18-DrawKit.Core.Tests-07.zip`. |
| 46 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado da solução após a especificação dos testes dos exemplos; sem novas execuções. |
| 45 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Registada a Entrega cumulativa 17 no catálogo oficial, sem alterar a sequência local DrawKit. |
| 44 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DExamplesTests.md](tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DExamplesTests.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Criada especificação de conformidade EX-P2D-6.1–6.7; registada em M6 global a conclusão documental, mantendo em curso a execução/validação de P2D-017. Entrega `17-DrawKit.Core.Tests-06.zip`. |
| 43 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado após revisão estática P2D-017 na Entrega `16-DrawKit-07.zip`; validação individual dos exemplos ainda pendente. |
| 42 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Registada a Entrega `16-DrawKit-07.zip`, revisão de evidências globais sem alterar projeto de produção ou testes. |
| 41 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Docs/ValidationEvidence/2026-12-02-P2D-017-ExamplesReview.md](Docs/ValidationEvidence/2026-12-02-P2D-017-ExamplesReview.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Documentada avaliação estática dos sete exemplos e concluída essa tarefa no M6; verificação compilável P2D-017 permanece em S. Nenhum teste executado nesta entrega. |
| 40 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado da solução após a receção da primeira evidência local e a inclusão do launcher CMD; P2D-017 continua pendente. Entrega `15-DrawKit-06.zip`. |
| 39 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Registada a entrega cumulativa `15-DrawKit-06.zip` com sequência local DrawKit 06. |
| 38 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/ValidationWorkflow.md](Docs/ValidationWorkflow.md) | Minor | Descrito o comando BAT parametrizável e a primeira validação local documentada, preservando as reservas sobre P2D-017. |
| 37 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Scripts/RunValidation.bat](Scripts/RunValidation.bat); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Criado launcher CMD que localiza o PowerShell, aceita DeliveryId/configuração e preserva o exit code; adicionada tarefa concluída ao M5. Execução BAT ainda não verificada. |
| 36 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Validated | [Docs/ValidationEvidence/2026-11-08-Delivery14.md](Docs/ValidationEvidence/2026-11-08-Delivery14.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Recebida e analisada evidência real da Entrega 14: build sem avisos/erros, 30/30 testes aprovados, exit codes zero. Execução e análise inicial concluídas em M6, avaliação final pendente (S). |
| 35 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Docs/ValidationEvidence/2026-11-08-Delivery14.md](Docs/ValidationEvidence/2026-11-08-Delivery14.md) | Repository | Criado documento de evidência com origem, contadores TRX, resultados do build, rastreabilidade SHA-256 e limitações da primeira execução local. |
| 34 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado da solução até à Entrega 14; compilação e testes locais continuam pendentes. |
| 33 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Inscrita a entrega cumulativa `14-DrawKit-05.zip` na sequência global, com numeração local DrawKit 05. |
| 32 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/ValidationWorkflow.md](Docs/ValidationWorkflow.md) | Minor | Documentado o procedimento real de execução, retenção por execução e interpretação de códigos de saída e relatórios; nenhuma validação executada. |
| 31 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Scripts/RunValidation.ps1](Scripts/RunValidation.ps1); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Criado o script de compilação e testes com MSBuild, TRX e relatório-resumo, concluindo a tarefa de script em M5 (O → C) e o milestone M5; a validação M6 permanece por iniciar. Entrega `14-DrawKit-05.zip`. |
| 30 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Inscrita a entrega `13-DrawKit.Core.Tests-05.zip` na sequência global, sem alterar a numeração local de DrawKit. |
| 29 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado após a revisão estática dos testes e identificada a próxima etapa de script global; execução ainda pendente. Entrega 13. |
| 28 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DTests.Review.md](tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DTests.Review.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Registada a revisão estática dos testes e a preparação documental da validação; trabalho global M5 atualizado, permanecendo em curso. Sem compilação ou execução. Entrega 13. |
| 27 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Acrescentada a entrega cumulativa `12-DrawKit.Core.Tests-04.zip` à sequência global, sem alterar a sequência local de DrawKit. |
| 26 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado da implementação dos testes e a próxima etapa de revisão; compilação e execução pendentes. Entrega `12-DrawKit.Core.Tests-04.zip`. |
| 25 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [tests/DrawKit.Core.Tests/Geometry/DrawPoint2DTests.cs](tests/DrawKit.Core.Tests/Geometry/DrawPoint2DTests.cs); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Implementada a cobertura unitária P2D-001 a P2D-015 e atualizada a tarefa de M5 para C; P2D-016 e P2D-017 continuam sujeitos a evidência externa. Sem compilação ou execução. Entrega `12-DrawKit.Core.Tests-04.zip`. |
| 24 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Inscrita a entrega cumulativa `11-DrawKit.Core.Tests-03.zip` na sequência global, sem alterar a numeração local do âmbito DrawKit. |
| 23 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado documental e a próxima entrega prevista após a especificação dos testes de DrawPoint2D. Entrega `11-DrawKit.Core.Tests-03.zip`. |
| 22 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DTests.md](tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DTests.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Especificados os 17 cenários de DrawPoint2D e concluída a tarefa documental de M5. Implementação de testes e validações continuam pendentes. Entrega `11-DrawKit.Core.Tests-03.zip`. |
| 21 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Atualizada a sequência cumulativa com `10-DrawKit.Core.Tests-02.zip`; numeração local de DrawKit preservada. |
| 20 | 2026-12-02 | Arnaldo Figueira; GPT-6.2 Sol | Created | [tests/DrawKit.Core.Tests/Geometry/Docs/README.md](tests/DrawKit.Core.Tests/Geometry/Docs/README.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Minor | Criada a documentação arquitetural dos testes Geometry; concluída a tarefa respetiva do milestone global M5. O milestone mantém-se In Progress; código e testes não executados. Entrega `10-DrawKit.Core.Tests-02.zip`. |
| 19 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Adicionada a Entrega `09-DrawKit.Core.Tests-01.zip` ao catálogo global, sem alterar a numeração local de DrawKit. |
| 18 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado da solução e a sequência das entregas após a criação do projeto de testes. |
| 17 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [DrawKit.sln](DrawKit.sln); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Repository | Integrado `DrawKit.Core.Tests` na solução; concluído o registo estrutural de M5, que passou a In Progress. Testes e validação ainda não iniciados. Entrega `09-DrawKit.Core.Tests-01.zip`. |
| 16 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj](tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj) | Repository | Criado o projeto de testes .NET 10, com referência a DrawKit.Core e dependências xUnit/VSTest. Ainda não restaurado ou compilado. Entrega `09-DrawKit.Core.Tests-01.zip`. |
| 15 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Atualizada a sequência oficial até `08-DrawKit-04.zip` e a política de evidências de validação externa; M4 concluído, M5 e M6 por iniciar. |
| 14 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Docs/ValidationWorkflow.md](Docs/ValidationWorkflow.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Planeados testes automatizados, relatórios de compilação e testes e fases de execução local. Criados os milestones M4–M6; a conclusão de M4 corresponde apenas ao planeamento. Entrega `08-DrawKit-04.zip`. |
| 13 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado oficial da solução após a Entrega 07 e o encaminhamento da fase de testes na Entrega 08. |
| 12 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md) | Repository | Atualizado o catálogo de entregas para assinalar `04-DrawKit.Core-01.zip` como realizada, sem alterar a numeração local de DrawKit. |
| 11 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [DrawKit.sln](DrawKit.sln); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Repository | Adicionado o primeiro projeto `DrawKit.Core` à solução; concluído o registo de criação em M2. Os registos locais e o ficheiro `.csproj` pertencem à entrega `04-DrawKit.Core-01.zip`. |
| 10 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Corrected | [CHANGELOG.md](CHANGELOG.md) | Correction | Reorganizadas as entradas históricas das entregas 01 e 02 em eventos individuais por ficheiro, sem agrupar ficheiros principais nem modificar os ZIPs já entregues. Entrega `03-DrawKit-03.zip`. |
| 9 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Formalizada a regra de um ficheiro principal por evento e a associação facultativa de `ArchitecturalMilestones.md` para qualquer tipo de alteração quando o registo muda; concluído M3. Entrega `03-DrawKit-03.zip`. |
| 8 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizado o estado atual e a próxima entrega prevista após a formalização da convenção. Entrega `03-DrawKit-03.zip`. |
| 7 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Updated | [README.md](README.md) | Editorial | Atualizadas as referências às convenções e ao estado da solução na entrega `02-DrawKit-02.zip`. |
| 6 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Criadas as regras de numeração global/local, âmbito e histórico; atualizado o registo de M1. Entrega `02-DrawKit-02.zip`. |
| 5 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [Docs/CodingConventions.md](Docs/CodingConventions.md); [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Major | Criadas as convenções de tipos explícitos, `new(...)` e documentação prévia; atualizado o registo de M1. Entrega `02-DrawKit-02.zip`. |
| 4 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [ArchitecturalMilestones.md](ArchitecturalMilestones.md) | Repository | Criado o registo global de planeamento e estados para a fundação da solução. Entrega `01-DrawKit-01.zip`. |
| 3 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [CHANGELOG.md](CHANGELOG.md) | Repository | Criado o registo global de alterações. Entrega `01-DrawKit-01.zip`. |
| 2 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [README.md](README.md) | Repository | Criada a apresentação da solução e da sua motivação. Entrega `01-DrawKit-01.zip`. |
| 1 | 2026-12-01 | Arnaldo Figueira; GPT-6.2 Sol | Created | [DrawKit.sln](DrawKit.sln) | Repository | Criada a solução sem projetos. A pasta `src/` foi deixada vazia. Entrega `01-DrawKit-01.zip`. |



