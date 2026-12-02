# DrawKit

Solução C#/.NET 10 destinada a uma biblioteca gráfica extensível, motivada inicialmente pela conversão da API `StdDraw.java`.

## Orientação arquitetural

O futuro núcleo será independente da tecnologia de apresentação. Foi criado `DrawKit.Core`; continuam previstos `DrawKit.Drawing2D`, `DrawKit.Rendering.Wpf` e `DrawKit.Compatibility`. A biblioteca poderá evoluir para outros backends e desenho 3D. O primeiro backend gráfico previsto utiliza WPF e renderização híbrida vetorial/rasterizada.

## Estado atual

A Entrega 07 implementou `Geometry/DrawPoint2D.cs` em `DrawKit.Core`, mantendo compilação e testes pendentes. A Entrega 08 formalizou o planeamento dos testes e da validação local. A Entrega 09 criou e integrou `DrawKit.Core.Tests`, sem implementar ou executar testes.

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

A próxima entrega prevista é `09-DrawKit.Core.Tests-01.zip`, destinada à criação do projeto de testes.
