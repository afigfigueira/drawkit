# DrawKit

Solução C#/.NET 10 destinada a uma biblioteca gráfica extensível, motivada inicialmente pela conversão da API `StdDraw.java`.

## Orientação arquitetural

O futuro núcleo será independente da tecnologia de apresentação. Estão previstos, sem estarem ainda criados, `DrawKit.Core`, `DrawKit.Drawing2D`, `DrawKit.Rendering.Wpf` e `DrawKit.Compatibility`. A biblioteca poderá evoluir para outros backends e desenho 3D. O primeiro backend gráfico previsto utiliza WPF e renderização híbrida vetorial/rasterizada.

## Estado atual

Esta segunda entrega contém **somente a solução e a documentação global**. A pasta `src/` está vazia. Nenhum projeto ou tipo C# foi ainda criado, compilado ou validado.

## Documentação e gestão

- [CHANGELOG.md](CHANGELOG.md): alterações efetivamente realizadas na solução.
- [ArchitecturalMilestones.md](ArchitecturalMilestones.md): planeamento e progresso global.
- [Docs/CodingConventions.md](Docs/CodingConventions.md): convenções C# (tipos explícitos, `new(...)`).
- [Docs/DeliveryAndRecords.md](Docs/DeliveryAndRecords.md): regras globais e locais de numeração, entregas e registos.

## Entregas oficiais

`01-DrawKit-01.zip`: criação da solução sem projetos.

`02-DrawKit-02.zip`: documentação das convenções e formalização dos registos e entregas.

A próxima entrega prevista, `03-DrawKit.Core-01.zip`, criará o primeiro projeto; ainda não foi realizada.
