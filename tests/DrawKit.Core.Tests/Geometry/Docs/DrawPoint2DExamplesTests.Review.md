# DrawPoint2DExamplesTests — Revisão estática (P2D-017)

**Data:** 2026-12-08  
**Entrega:** `19-DrawKit.Core.Tests-08.zip`  
**Estado:** revisão estática concluída; compilação e execução dos sete testes ainda pendentes.  
**Objeto analisado:** `Geometry/DrawPoint2DExamplesTests.cs` da Entrega 18, sem modificações nesta entrega.

## 1. Documentação e materiais confrontados

- `src/DrawKit.Core/Geometry/Docs/DrawPoint2D.md`, exemplos §6.1–§6.7;
- `tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DExamplesTests.md`, matriz EX-P2D-6.1–6.7 e critérios P2D-017;
- `tests/DrawKit.Core.Tests/Geometry/DrawPoint2DExamplesTests.cs`;
- `src/DrawKit.Core/Geometry/DrawPoint2D.cs`;
- `tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj`.

A revisão é **estática**, por leitura e comparação de código/contratos. Não foi executado `dotnet build`, `dotnet test`, nem efetuado restauro NuGet nesta entrega. Os 30 testes aprovados anteriormente na Entrega 14 **não** incluem estes sete novos testes.

## 2. Matriz de rastreabilidade

| ID | Método `[Fact]` | Revisão por inspeção | Limite |
|---|---|---|---|
| EX-P2D-6.1 | `Example_6_1_ConstructionAndQueries` | Coordenadas `(10,20)` e origem comparada com `default`; saída equivalente `10`, `20`, `True` | Não executado |
| EX-P2D-6.2 | `Example_6_2_DistanceBetweenPoints` | Distâncias 5 e 25, saídas correspondentes | Não executado |
| EX-P2D-6.3 | `Example_6_3_TranslationWithoutMutation` | Saída de `ToString()` e asserções adicionais de imutabilidade | Não executado |
| EX-P2D-6.4 | `Example_6_4_ExactAndApproximateEquality` | Resultado esperado `False`, `True` conforme tolerância | Não executado |
| EX-P2D-6.5 | `Example_6_5_DeconstructionAndCollections` | Desconstrução, consulta a `HashSet` e asserções de coordenadas | Não executado |
| EX-P2D-6.6 | `Example_6_6_ErrorHandling` | Tratamento de `ArgumentOutOfRangeException` (`ParamName=x`) e `OverflowException`; asserções explícitas | Não executado |
| EX-P2D-6.7 | `Example_6_7_ConceptualDrawingInputs` | Instanciação de `center` e `radius`; nenhuma API gráfica invocada | Não verifica renderização |

Existem exatamente sete métodos assinalados com `[Fact]`, identificáveis individualmente no relatório TRX quando forem executados.

## 3. Verificações transversais

| Verificação | Resultado estático |
|---|---|
| Acesso à API pública de `DrawPoint2D` | As chamadas e assinaturas observadas correspondem às da implementação. |
| Compilabilidade aparente em C# e xUnit | Não foram encontradas incompatibilidades inequívocas por inspeção; **sem garantia de compilação**. |
| Tipos explícitos | Declarações com tipos explícitos, sem `var`. |
| Isolamento | `StringWriter` local; não utiliza `Console.SetOut` nem altera `CultureInfo.CurrentCulture`. |
| Determinismo | Formatação com `CultureInfo.InvariantCulture`; normalização de quebras de linha para comparação. |
| Erros e exceções | Os dois caminhos documentados do exemplo 6.6 são exercitados e têm asserções próprias. |
| Dependências gráficas | Ausentes; exemplo 6.7 limitado aos valores conceptuais. |
| Regressão | Não foram alterados ficheiros de produção nem os testes anteriores. |

## 4. Limitações e observações

1. Os testes reproduzem as **operações e as saídas equivalentes** dos excertos; não compilam literalmente cada bloco Markdown como um programa autónomo. A compilação efetiva dos testes confirmará as expressões incorporadas, não um ficheiro gerado automaticamente a partir da documentação.
2. A saída é escrita em `StringWriter` local, não capturada diretamente de `Console.WriteLine` dos excertos. Esta opção preserva o isolamento e os resultados esperados sob cultura invariável.
3. Os excertos originais são fragmentos inseridos num contexto de aplicação; a verificação não constitui um ensaio separado de cada fragmento completo.
4. O exemplo §6.7 é explicitamente conceptual: a futura API de desenho e a renderização estão fora de âmbito.
5. A inspeção de compatibilidade com xUnit/.NET 10 não substitui o restauro, a compilação e a execução no computador do utilizador.
6. A documentação de produção `DrawPoint2D.md` continua a empregar algumas referências históricas a implementação apenas proposta; a atualização desse documento deverá ocorrer numa entrega específica do âmbito `DrawKit.Core`.

## 5. Critérios de aceitação da revisão e estado

- [x] Os sete métodos EX-P2D-6.1–6.7 estão presentes, rastreáveis à especificação.
- [x] Tipos, valores e exceções confrontados com `DrawPoint2D.cs`.
- [x] Isolamento, cultura, ausência de renderização e limitações documentados.
- [x] Não foram identificados problemas inequívocos por inspeção.
- [ ] Compilação local da Entrega 19 com exit code 0.
- [ ] Execução dos sete novos testes, todos `Passed` em `Tests.trx`.
- [ ] Confirmação do critério P2D-017 mediante análise dos novos relatórios.

A revisão estática de M6 (`DrawKit.Core.Tests`) está **concluída**. O milestone global de validação M6 (`DrawKit`) e P2D-017 continuam **In Progress / pendentes de execução**.

## 6. Próximo procedimento local

Na raiz da solução após extrair a presente entrega:

```cmd
Scripts\RunValidation.bat 19-DrawKit.Core.Tests-08.zip
```

Devolver o ZIP com os relatórios produzidos (incluindo `Build.log`, `Build.binlog`, `Tests.trx` e `ValidationSummary.md`). Uma conclusão formal dependerá dos resultados efetivamente recebidos; não se antecipam contagens nem estados de aprovação.
