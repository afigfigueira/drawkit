# DrawPoint2DVectorIntegrationTests — Revisão estática

| Campo | Valor |
|---|---|
| Projeto | `DrawKit.Core.Tests` |
| Namespace | `DrawKit.Core.Tests.Geometry` |
| Objeto revisto | `Geometry/DrawPoint2DVectorIntegrationTests.cs` |
| Especificação | `Geometry/Docs/DrawPoint2DVectorIntegrationTests.md` |
| Contrato de produção | `src/DrawKit.Core/Geometry/Docs/DrawPoint2DVectorIntegration.md` |
| Entrega da implementação | `35-DrawKit.Core.Tests-16.zip` |
| Entrega desta revisão | `36-DrawKit.Core.Tests-17.zip` |
| Data | 2026-12-09 |
| Método | Inspeção estática, sem compilação nem execução |

## 1. Âmbito e método

Revisão da implementação xUnit de `DrawPoint2DVectorIntegrationTests`, em comparação com a especificação PVI-001 a PVI-008, com a API pública de `DrawPoint2D.Translate(DrawVector2D)` e com as convenções C# da solução. A análise verifica a presença dos testes, os dados usados, as asserções e os limites da evidência obtida por inspeção de código-fonte. Não constitui execução de testes ou validação funcional.

## 2. Rastreabilidade

| Cenário | Teste revisto | Resultado da inspeção |
|---|---|---|
| PVI-001 | `Translate_WithVector_ReturnsExpectedPoint` | Verifica `(3,4) + (2,-1) = (5,3)` por coordenadas e igualdade estrutural. |
| PVI-002 | `Translate_WithZeroVector_ReturnsEqualPoint` | Verifica a preservação de `(-2,6)` com `DrawVector2D.Zero`. |
| PVI-003 | `Translate_VectorAndComponentOverloads_AreEquivalent` e `Translate_VectorAndComponentOverloads_ThrowOnSameOverflow` | Compara ambas as sobrecargas em três conjuntos de dados e num caso de overflow. |
| PVI-004 | `Translate_DoesNotMutatePointOrVector` | Verifica o resultado e os valores originais do ponto e do vetor. |
| PVI-005 | `Translate_WithNegativeAndFractionalComponents_ReturnsExactResult` | Usa frações binárias representáveis exatamente e compara `(-5.75,2.75)`. |
| PVI-006 | `Translate_WhenResultIsNonFinite_ThrowsOverflow` | Duas variantes de soma não finita, nos componentes X e Y, exigindo `OverflowException`. |
| PVI-007 | `Translate_WithDefaultValues_UsesZeroCoordinates` | Abrange ambos os tipos `default`, translação por vetor zero e translação da origem. |
| PVI-008 | Compilação, execução e inspeção de dependências | **Pendente:** não é demonstrável pela revisão estática dos testes. |

## 3. Verificações técnicas

- A classe pública de testes declara **sete métodos `[Fact]` e dois `[Theory]`**. Os três casos de equivalência e os dois casos de overflow representam **12 execuções xUnit previstas** no total, sujeitas à descoberta e execução efetivas.
- Os testes utilizam `DrawKit.Core.Geometry`, `System` e `Xunit`; não importam WPF ou namespaces de apresentação. Isto não substitui a inspeção do projeto e das dependências exigida por PVI-008.
- As asserções utilizam exclusivamente a API pública, sem reflexão nem dependência de detalhes internos da delegação.
- Os casos de `OverflowException` seguem a validação de resultados não finitos de `Translate(double, double)`.
- Não foram identificadas mutações de estado global, alterações à cultura ou dependências entre testes.
- As declarações de variáveis utilizam tipos explícitos, sem `var`; as construções target-typed respeitam as convenções do projeto.
- Os testes de valores fracionários utilizam números exatamente representáveis em binário. Não se identificou dependência indevida de comparação aproximada nesses casos.

## 4. Limites e riscos residuais

1. **Sem execução:** não foi efetuada compilação .NET 10, restauro NuGet, descoberta de testes nem execução xUnit nesta entrega. A compatibilidade real do código continua por confirmar através dos relatórios locais.
2. **Cobertura delimitada:** a equivalência entre sobrecargas é testada em amostras representativas, não em todos os valores finitos possíveis. Os casos de overflow não demonstram exaustivamente o comportamento em todas as combinações extremas.
3. **PVI-008 pendente:** a compilação, a execução e a análise das dependências do projeto exigem os relatórios `Build.log`, `Tests.trx`, `ValidationSummary.md` e inspeção de `.csproj`.
4. **Resultados esperados:** o número previsto de execuções deve ser confrontado com os resultados efetivamente descobertos; não se presume sucesso.

## 5. Conclusão e critério de aceitação

A revisão estática identifica correspondência entre os sete cenários funcionais PVI-001–007, a especificação documental e a API observável. Não foram encontradas incompatibilidades inequívocas na inspeção. A tarefa de revisão do milestone local **M12** pode ser registada como concluída (`C`), encerrando **M12 no âmbito da implementação e revisão estática apenas**.

A implementação de `DrawPoint2D`, a integração PVI-008 e o milestone **M7 de `DrawKit.Core`** continuam à espera de validação local baseada em evidências, sem alteração nesta entrega.

## 6. Procedimento de validação local

Depois de extrair `36-DrawKit.Core.Tests-17.zip`, executar na raiz da solução:

```cmd
Scripts\RunValidation.bat 36-DrawKit.Core.Tests-17.zip
```

Devolver o ZIP com a solução e os relatórios produzidos. A análise dos resultados, as correções eventualmente necessárias e a conclusão de milestones de validação serão tratadas em entregas posteriores.
