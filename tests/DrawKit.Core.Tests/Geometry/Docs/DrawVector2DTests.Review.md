# DrawVector2DTests — Revisão estática

**Data:** 2026-12-09  
**Entrega:** `26-DrawKit.Core.Tests-11.zip`  
**Base:** `25-DrawKit.Core.Tests-10.zip`  
**Estado:** revisão estática concluída; compilação e execução local **não realizadas nesta entrega**.

## 1. Âmbito e fontes

Foram confrontados, por inspeção, os seguintes ficheiros:

- `tests/DrawKit.Core.Tests/Geometry/DrawVector2DTests.cs`;
- `tests/DrawKit.Core.Tests/Geometry/Docs/DrawVector2DTests.md`;
- `src/DrawKit.Core/Geometry/DrawVector2D.cs` e `Geometry/Docs/DrawVector2D.md`;
- `tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj`.

O objetivo é identificar correspondência estática entre os testes implementados e os contratos V2D-001 a V2D-015, sem confundir inspeção com aprovação de execução. Os ficheiros de código e a especificação foram preservados sem alterações.

## 2. Matriz de rastreabilidade

| Cenário | Elementos observados nos testes | Avaliação por inspeção |
|---|---|---|
| V2D-001–003 | Construtor, propriedades sem setters públicos, `Zero`/`default`, seis componentes inválidas e `ParamName` | Cobertura identificada |
| V2D-004–006 | Norma de (3,4), zero e eixo negativo; `1e200`, `double.MaxValue`, `double.Epsilon` e norma quadrática com overflow | Cobertura identificada |
| V2D-007–008 | Produtos `Dot` e `Cross`, eixos ortogonais, orientação e extremos com `Infinity`/`NaN` | Cobertura identificada |
| V2D-009–011 | `Add`, `Subtract`, `Negate`, `Scale`, imutabilidade, overflow vetorial e fator não finito | Cobertura identificada |
| V2D-012–014 | Igualdade tipada e por objeto, operadores, zeros assinados, hash, tolerância inclusiva e argumentos inválidos | Cobertura identificada |
| V2D-015 | Desconstrução explícita e por tuplo; `ToString()` de `(1.5,-2.25)` | Cobertura parcial quanto à variação de cultura |
| V2D-016 | Compilação .NET 10 e ausência de dependências WPF | **Pendente de evidência local e análise de projeto** |
| V2D-017 | Conformidade dos exemplos documentados §6.1–§6.6 | **Pendente de testes específicos e execução** |

## 3. Correspondência com o código de produção

- Os membros invocados existem na implementação: `X`, `Y`, `Zero`, `Length`, `LengthSquared`, `Dot`, `Cross`, `Add`, `Subtract`, `Negate`, `Scale`, `AlmostEquals`, `Deconstruct`, `Equals`, operadores de igualdade, `GetHashCode` e `ToString`.
- O construtor rejeita coordenadas não finitas com `ArgumentOutOfRangeException` e parâmetros `x` e `y`; `Scale` rejeita fator não finito com parâmetro `factor` e `AlmostEquals` rejeita tolerância inválida com parâmetro `absoluteTolerance`.
- `Add`, `Subtract` e `Scale` verificam os componentes calculados e lançam `OverflowException` quando estes não são finitos. Os métodos escalares podem produzir `Infinity`/`NaN`, de acordo com a especificação.
- `Length()` utiliza escalonamento para limitar overflow evitável; os casos extremos previstos nos testes são coerentes com a aritmética documentada.
- A igualdade de vetores com zeros de sinais diferentes e a igualdade dos respetivos hashes são compatíveis com o uso de `double.Equals` e `HashCode.Combine`.

**Não foram detetadas incompatibilidades inequívocas por inspeção.** Esta conclusão depende da compilação e execução efetivas para confirmação.

## 4. Verificações estruturais e limitações

- Identificados **14 métodos `[Fact]` e 3 métodos `[Theory]`**, com casos adicionais em `[InlineData]`; a contagem não representa resultados efetivamente executados.
- As declarações locais seguem tipos explícitos; não foi encontrado `var`. Os testes não necessitam de WPF, interface gráfica, rede ou ficheiros externos.
- V2D-015 compara `ToString()` com a representação invariável esperada, **mas não altera temporariamente a cultura ativa**. Assim, a independência da cultura não é exercitada diretamente contra uma cultura com vírgula, tal como sugerido na especificação. Este é um ponto de reforço da cobertura, não um erro de teste comprovado. Qualquer ampliação deverá ser especificada e implementada numa entrega própria, respeitando o isolamento de cultura.
- A verificação de ausência de WPF e da configuração dos projetos deve acompanhar V2D-016; a mera compilação não substitui essa inspeção.
- Os testes atuais não compilam os exemplos Markdown como programas autónomos nem reproduzem ainda os exemplos §6.1–§6.6; a validação V2D-017 será preparada em entregas posteriores.
- A API xUnit e as versões NuGet declaradas precisam de confirmação através da compilação local. Não há evidência de execução nova nesta entrega.

## 5. Critérios para validação futura

1. Preparar os testes específicos de conformidade dos exemplos V2D-017, precedidos da respetiva especificação documental.
2. Executar no computador local `Scripts\RunValidation.bat <DeliveryId>` com a entrega apropriada e conservar `Build.log`, `Build.binlog`, `Tests.trx` e `ValidationSummary.md`.
3. Analisar os resultados, distinguir eventuais falhas de testes de limitações de cobertura e registar as evidências antes de fechar o milestone de validação de produção.
4. Se se decidir reforçar V2D-015 com cultura não invariável, fazê-lo em entrega própria, sem alterar retroativamente os testes desta entrega.

## 6. Conclusão

A revisão estática identifica cobertura para V2D-001 a V2D-015 e confirma a correspondência aparente dos testes à API de produção. A tarefa de revisão de M8 fica **C**, concluindo M8 exclusivamente no seu âmbito de implementação e revisão estática. **V2D-016, V2D-017, compilação e execução continuam pendentes.** Nenhum ficheiro C# foi alterado.
