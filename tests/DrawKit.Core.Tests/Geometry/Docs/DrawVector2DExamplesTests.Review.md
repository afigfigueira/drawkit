# DrawVector2DExamplesTests — Revisão estática (V2D-017)

**Data:** 2026-12-09  
**Entrega:** `29-DrawKit.Core.Tests-14.zip`  
**Âmbito:** `DrawKit.Core.Tests`  
**Estado:** Revisão estática concluída; compilação e execução local dos seis testes ainda pendentes.  
**Ficheiro revisto:** `Geometry/DrawVector2DExamplesTests.cs` (criado na Entrega 28 e não alterado nesta entrega).

## 1. Referências verificadas

- `src/DrawKit.Core/Geometry/Docs/DrawVector2D.md`, exemplos §6.1–§6.6.
- `tests/DrawKit.Core.Tests/Geometry/Docs/DrawVector2DExamplesTests.md`, matriz e critérios EX-V2D.
- `tests/DrawKit.Core.Tests/Geometry/DrawVector2DExamplesTests.cs`.
- `src/DrawKit.Core/Geometry/DrawVector2D.cs`.
- `tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj`.

A revisão foi feita pela comparação das expressões C#, dos resultados e exceções esperados e da API implementada. **Não se executaram** `dotnet build`, `dotnet test`, nem os seis testes nesta entrega.

## 2. Matriz de rastreabilidade

| ID | Método `[Fact]` | Verificação por inspeção | Situação |
|---|---|---|---|
| EX-V2D-6.1 | `Example_6_1_ConstructionAndComponents` | Construção de `(3, 4)`, leitura e asserção de `X` e `Y`. | Coerente; não executado |
| EX-V2D-6.2 | `Example_6_2_LengthAndSquaredLength` | Comprimento `5.0` e comprimento quadrático `25.0`. | Coerente; não executado |
| EX-V2D-6.3 | `Example_6_3_ArithmeticWithoutMutation` | Soma `(6,4)`, diferença `(-2,-6)`, escala `(4,-2)`, oposto `(-2,1)` e preservação dos operandos. | Coerente; não executado |
| EX-V2D-6.4 | `Example_6_4_DotAndCrossProducts` | Vetores ortogonais; produto escalar `0.0` e cruzado 2D `1.0`. | Coerente; não executado |
| EX-V2D-6.5 | `Example_6_5_EqualityAndDeconstruction` | `==`, `AlmostEquals(..., 0.0)` e desconstrução `(1,2)`. | Coerente; não executado |
| EX-V2D-6.6 | `Example_6_6_InvalidArgumentsAndOverflow` | `ArgumentOutOfRangeException` com `ParamName` `x` e `factor`; `OverflowException` ao escalar o valor máximo. | Coerente; não executado |

Foram identificados **seis métodos** decorados com `[Fact]`, um por exemplo, com nomes rastreáveis à matriz da especificação. Não foram encontrados desvios inequívocos entre valores esperados, API e asserções por inspeção.

## 3. Verificações transversais

| Critério | Resultado da inspeção |
|---|---|
| Contrato de `DrawVector2D` | Os membros utilizados (`X`, `Y`, `Length`, `LengthSquared`, `Add`, `Subtract`, `Scale`, `Negate`, `Dot`, `Cross`, `AlmostEquals`, `==`, `Deconstruct`) correspondem aos nomes e assinaturas do código de produção. |
| Verificação de exceções | Os tipos de exceção e os nomes de parâmetro são confrontados explicitamente nos testes de §6.6. |
| Convenções C# | Declarações de variáveis com tipos explícitos; construtores `new(...)` onde aplicável; sem `var`. |
| Isolamento e determinismo | Apenas dados locais e valores numéricos determinísticos; não modifica a cultura, a consola ou outro estado global. |
| Tecnologia de apresentação | Sem dependências WPF ou operações de renderização. |
| Testes anteriores | Não foram modificados os testes de `DrawPoint2D` nem os testes unitários anteriores de `DrawVector2D`. |
| Compilação e execução | **Não verificadas nesta entrega.** |

## 4. Limitações e observações

1. Os testes verificam o **comportamento reproduzido** dos seis exemplos da secção 6, mas não compilam os blocos Markdown literalmente como programas autónomos. Este limite faz parte do contrato documental.
2. O exemplo 6.6 contém expressões comentadas no documento de produção; os testes concretizam-nas com `Assert.Throws<T>`, preservando o propósito da especificação.
3. A correspondência por inspeção com a API e xUnit não substitui o restauro de pacotes, a compilação ou a execução num ambiente .NET 10.
4. Esta revisão não amplia a cobertura V2D-001–015, nem resolve a oportunidade de reforço de testes de cultura identificada em `DrawVector2DTests.Review.md`.
5. `DrawVector2D.md` ainda descreve a API como não implementada; esse estado documental deverá ser corrigido numa futura entrega do âmbito `DrawKit.Core`, após a fase de validação pertinente.
6. Não foi encontrado motivo inequívoco para alterar `DrawVector2DExamplesTests.cs` nesta fase. Qualquer erro observado em execução será objeto de correção rastreada numa entrega própria.

## 5. Conclusões e critérios de aceitação

- [x] Os seis métodos EX-V2D-6.1–6.6 estão identificados e rastreáveis ao documento de especificação.
- [x] Entradas, operações e resultados esperados confrontados com o contrato e o código de produção.
- [x] Exceções, imutabilidade, isolamento e limitações documentados.
- [x] Revisão estática de M10 concluída, sem modificar os ficheiros C#.
- [ ] Compilação local da entrega com saída `0` e sem erros.
- [ ] Os seis resultados individuais `Passed` confirmados em `Tests.trx`.
- [ ] Critérios V2D-016 e V2D-017 formalmente avaliados mediante relatórios de execução.

**Conclusão:** M10 de `DrawKit.Core.Tests` pode passar a **Completed** quanto à implementação e revisão estática. O milestone M5 de `DrawKit.Core`, relativo à implementação e validação de `DrawVector2D`, permanece **In Progress**; não se declara V2D-016 ou V2D-017 validado.

## 6. Procedimento para a execução local

Na raiz da solução extraída no computador do utilizador:

```cmd
Scripts\RunValidation.bat 29-DrawKit.Core.Tests-14.zip
```

O procedimento deverá produzir `Build.log`, `Build.binlog`, `Tests.trx` e `ValidationSummary.md` sob `TestReports/`. Devolver os relatórios e o ZIP da solução para análise. A contagem exata de testes e o estado de aprovação dependerão exclusivamente da evidência recolhida.
