# DrawKit

Solução C#/.NET 10 destinada a uma biblioteca gráfica extensível, motivada inicialmente pela conversão da API `StdDraw.java`.

## Orientação arquitetural

O futuro núcleo será independente da tecnologia de apresentação. Foi criado `DrawKit.Core`; continuam previstos `DrawKit.Drawing2D`, `DrawKit.Rendering.Wpf` e `DrawKit.Compatibility`. A biblioteca poderá evoluir para outros backends e desenho 3D. O primeiro backend gráfico previsto utiliza WPF e renderização híbrida vectorial/rasterizada.

## Estado atual

A Entrega 07 implementou `Geometry/DrawPoint2D.cs` em `DrawKit.Core`, mantendo compilação e testes pendentes. A Entrega 08 formalizou o planeamento dos testes e da validação local. A Entrega 09 criou e integrou `DrawKit.Core.Tests`. A Entrega 10 documentou a arquitetura do namespace de testes `Geometry`, sem implementar ou executar testes. A Entrega 11 documentou os 17 cenários de `DrawPoint2D`. A Entrega 12 implementou os testes unitários P2D-001 a P2D-015, sem os compilar ou executar. A Entrega 13 documentou a revisão estática dos testes e os requisitos da validação local, também sem compilação nem execução. A Entrega 14 criou o script PowerShell; a sua primeira execução local foi entretanto documentada na Entrega 15, com compilação sem erros/avisos e 30 testes aprovados. A Entrega 15 acrescentou também o launcher CMD. A Entrega 16 reviu estaticamente os exemplos de DrawPoint2D e identificou a necessidade de os verificar por compilação e execução independentes. A Entrega 17 especificou os testes de conformidade dos exemplos EX-P2D-6.1–6.7. A Entrega 18 implementou os sete testes xUnit, sem os executar. A avaliação final de P2D-017 permanece pendente. P2D-016 já possui evidência de compilação local; P2D-017 continua a exigir evidência individual de compilação e execução dos exemplos.

## Documentação e gestão

- [CHANGELOG.md](CHANGELOG.md): alterações efetivamente realizadas na solução.
- [ArchitecturalMilestones.md](ArchitecturalMilestones.md): planeamento e progresso global.
- [Docs/CodingConventions.md](Docs/CodingConventions.md): convenções C# (tipos explícitos, `new(...)`).
- [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md): regras globais e locais de numeração, entregas e registos.
- [Docs/ValidationWorkflow.md](Docs/ValidationWorkflow.md): plano de testes automatizados e validação no computador local.

## Entregas oficiais

`01-DrawKit-01.zip`: criação da solução sem projetos.

`02-DrawKit-02.zip`: documentação das convenções e formalização dos registos e entregas.

`03-DrawKit-03.zip`: regra de granularidade das entradas do CHANGELOG e normalização do histórico global.

`04-DrawKit.Core-01.zip`: criação efetiva do projeto `DrawKit.Core` e dos seus registos.

`05-DrawKit.Core-02.zip`: documentação arquitetural de `Geometry`.

`06-DrawKit.Core-03.zip`: especificação técnica de `DrawPoint2D`.

`07-DrawKit.Core-04.zip`: implementação de `DrawPoint2D` (compilação e testes pendentes).

`08-DrawKit-04.zip`: planeamento global de testes, scripts e validação local.

`09-DrawKit.Core.Tests-01.zip`: criação e integração do projeto de testes `DrawKit.Core.Tests`.

`10-DrawKit.Core.Tests-02.zip`: documentação arquitetural do namespace de testes `Geometry`.

`11-DrawKit.Core.Tests-03.zip`: especificação individual dos cenários de `DrawPoint2DTests`.

`12-DrawKit.Core.Tests-04.zip`: implementação dos testes unitários de `DrawPoint2D`, com execução pendente.

`13-DrawKit.Core.Tests-05.zip`: revisão estática dos testes e preparação documental da validação local.

`14-DrawKit-05.zip`: criação de `Scripts/RunValidation.ps1`, atualização do procedimento e fecho do planeamento/implementação global M5.

`15-DrawKit-06.zip`: registo formal de evidências da execução local da Entrega 14 e criação de [RunValidation.bat](Scripts/RunValidation.bat) para execução por CMD.

A antiga `08-DrawKit.Core-05.zip` está excluída da sequência oficial. A execução local da Entrega 14 foi recebida e analisada; ver [2026-12-02-Delivery14.md](Docs/ValidationEvidence/2026-12-02-Delivery14.md). A conclusão global de M6 e o critério de integração P2D-017 permanecem pendentes. O novo launcher BAT ainda não foi executado localmente.

`16-DrawKit-07.zip`: revisão estática de conformidade dos exemplos de DrawPoint2D; validação funcional P2D-017 pendente.

`17-DrawKit.Core.Tests-06.zip`: especificação dos testes de conformidade dos exemplos de DrawPoint2D (P2D-017); implementação e execução pendentes.

`18-DrawKit.Core.Tests-07.zip`: implementação dos sete testes xUnit de conformidade dos exemplos de `DrawPoint2D`, com revisão estática e execução local ainda pendentes.

`19-DrawKit.Core.Tests-08.zip`: revisão estática documentada dos sete testes de conformidade, com M6 local de revisão concluído; P2D-017 e validação global aguardam execução no computador do utilizador.

`20-DrawKit-08.zip`: registo da segunda execução local, compilação aprovada e 37/37 testes aprovados; milestone global M6 concluído. O encerramento do milestone M3 próprio de `DrawKit.Core` fica reservado para entrega posterior do respetivo âmbito.

## Estado atualizado — Entrega 30

A Entrega 29 foi compilada e testada no computador local com .NET SDK 10.0.403: 0 erros, 0 avisos e **70/70 testes aprovados**, incluindo seis testes de conformidade dos exemplos de `DrawVector2D`. A Entrega 30 regista formalmente esta evidência em [2026-12-09-Delivery29.md](Docs/ValidationEvidence/2026-12-09-Delivery29.md) e conclui M7 global. Os testes reproduzem os exemplos, mas não compilam literalmente os blocos Markdown. A conclusão de M5 do projeto `DrawKit.Core` fica reservada para a próxima entrega desse âmbito.

`30-DrawKit-09.zip`: registo da terceira validação local e conclusão de M7 global; código, testes e scripts inalterados.

## Estado atualizado — Entrega 37

A Entrega 36 foi compilada e testada no computador local com SDK .NET 10.0.403: **0 erros, 0 avisos e 81/81 testes aprovados**, incluindo **11/11 da integração `DrawPoint2D.Translate(DrawVector2D)`**. A previsão anterior de 12 execuções PVI foi corrigida com base nos resultados e na contagem do código de testes. A configuração `net10.0` e os ficheiros relevantes não apresentam dependências de WPF; os limites desta conclusão constam do relatório da evidência.

`37-DrawKit-10.zip`: registo da quarta validação local e conclusão de M8 global; código e registos dos projetos inalterados. A conclusão de M7 local de `DrawKit.Core` fica reservada para entrega própria.
