# DrawKit

Solução C#/.NET 10 destinada a uma biblioteca gráfica extensível, motivada inicialmente pela conversão da API `StdDraw.java`.

## Orientação arquitetural

O futuro núcleo será independente da tecnologia de apresentação. Foi criado `DrawKit.Core`; continuam previstos `DrawKit.Drawing2D`, `DrawKit.Rendering.Wpf` e `DrawKit.Compatibility`. A biblioteca poderá evoluir para outros backends e desenho 3D. O primeiro backend gráfico previsto utiliza WPF e renderização híbrida vetorial/rasterizada.

## Estado atual

A quarta entrega introduz `src/DrawKit.Core/`, como biblioteca .NET 10 sem dependência de WPF, e os seus registos iniciais. Ainda não existem tipos C# implementados nem compilação ou testes executados.

## Documentação e gestão

- [CHANGELOG.md](CHANGELOG.md): alterações efetivamente realizadas na solução.
- [ArchitecturalMilestones.md](ArchitecturalMilestones.md): planeamento e progresso global.
- [Docs/CodingConventions.md](Docs/CodingConventions.md): convenções C# (tipos explícitos, `new(...)`).
- [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md): regras globais e locais de numeração, entregas e registos.

## Entregas oficiais

`01-DrawKit-01.zip`: criação da solução sem projetos.

`02-DrawKit-02.zip`: documentação das convenções e formalização dos registos e entregas.

`03-DrawKit-03.zip`: regra de granularidade das entradas do CHANGELOG e normalização do histórico global.

`04-DrawKit.Core-01.zip`: criação efetiva do projeto `DrawKit.Core` e dos seus registos.

A próxima entrega prevista, `05-DrawKit.Core-02.zip`, documentará o namespace `Geometry` (ainda não realizada).
