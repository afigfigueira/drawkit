# DrawVector2DExamplesTests — Especificação dos testes de conformidade dos exemplos

| Campo | Valor |
|---|---|
| Solução / projeto | `DrawKit` / `DrawKit.Core.Tests` |
| Namespace dos testes | `DrawKit.Core.Tests.Geometry` |
| Ficheiro previsto | `Geometry/DrawVector2DExamplesTests.cs` — **não criado nesta entrega** |
| Contrato de referência | `src/DrawKit.Core/Geometry/Docs/DrawVector2D.md`, §6.1–§6.6 |
| Critério | `V2D-017`, conforme `Geometry/Docs/DrawVector2DTests.md` |
| Milestone local | M9 — especificação dos exemplos; M10 — implementação e revisão (planeado) |
| Estado | Apenas especificação; compilação e execução pendentes |

## 1. Propósito e limites

Definir testes automatizados independentes para **reproduzir o comportamento executável** dos seis exemplos da secção 6 da especificação de `DrawVector2D`, sem modificar o código de produção. Cada exemplo deverá corresponder a um teste xUnit `[Fact]` identificável pelo ID `EX-V2D-6.n`. Os seis IDs são unidades de rastreabilidade documental e não substituem a contagem efetiva do relatório TRX.

Os testes não compilam literalmente blocos Markdown como aplicações autónomas. Reproduzem as declarações, as chamadas e os resultados observáveis em C# compilado dentro do projeto de testes; as verificações de exceções da secção 6.6, comentadas no documento de produção, serão operacionalizadas com `Assert.Throws<T>`.

## 2. Matriz de conformidade

| ID | Secção | Entradas e operações | Critérios de aceitação |
|---|---|---|---|
| **EX-V2D-6.1** | §6.1 Construção e componentes | `new DrawVector2D(3.0, 4.0)`, consultar `X`, `Y` | `X == 3.0`, `Y == 4.0`; sem conversões implícitas ou mutações |
| **EX-V2D-6.2** | §6.2 Norma e norma ao quadrado | `new(3.0, 4.0)`, `Length()`, `LengthSquared()` | Valores exatos `5.0` e `25.0` |
| **EX-V2D-6.3** | §6.3 Aritmética sem mutação | `first = (2,-1)`, `second = (4,5)`; `Add`, `Subtract`, `Scale(2)`, `Negate` | Resultados `(6,4)`, `(-2,-6)`, `(4,-2)`, `(-2,1)`; operandos originais preservados |
| **EX-V2D-6.4** | §6.4 Produtos escalares | `east=(1,0)`, `north=(0,1)`; `Dot`, `Cross` | `dot == 0.0`, `cross == 1.0` |
| **EX-V2D-6.5** | §6.5 Igualdade e desconstrução | `vector=(1,2)`, `same=(1,2)`; `==`, `AlmostEquals(same, 0)`, deconstruct | Ambas as comparações verdadeiras; `x == 1.0`, `y == 2.0` |
| **EX-V2D-6.6** | §6.6 Argumentos e overflow | `new(double.NaN,0)`, `Scale(+Infinity)`, `new(double.MaxValue,1).Scale(2)` | `ArgumentOutOfRangeException` (`x` e `factor`, respetivamente); `OverflowException` no último caso |

## 3. Convenções de implementação

1. Classe a criar: `public sealed class DrawVector2DExamplesTests`, no namespace `DrawKit.Core.Tests.Geometry`, usando xUnit e `[Fact]`.
2. Cada método deve identificar inequivocamente o ID do exemplo no nome ou num comentário imediatamente anterior; nomenclatura clara como `Example_6_1_ConstructionAndComponents`.
3. Usar **tipos explícitos** em declarações de variáveis, preferindo construtores target-typed: `DrawVector2D vector = new(3.0, 4.0);`. Evitar `var`.
4. Usar `Assert.Equal`, `Assert.True` e `Assert.Throws<T>`; quando pertinente, verificar `ArgumentOutOfRangeException.ParamName`, não mensagens dependentes da cultura.
5. Verificar a imutabilidade no exemplo 6.3, sem efetuar alterações à API pública nem introduzir dependências de renderização/WPF.
6. Não é necessário redirecionar `Console.Out` nem modificar a cultura global: nenhum dos seis exemplos exige escrita na consola.
7. As quantidades escolhidas são exatamente representáveis nos casos em que se exige igualdade exata, evitando tolerâncias arbitrárias.
8. Os testes devem ser determinísticos, isolados e compatíveis com execução paralela; não dependem de estado estático mutável.

## 4. Tratamento dos excertos e das exceções

Os blocos do documento de produção são excertos ilustrativos. §6.1 contém uma diretiva `using`; os restantes assumem o contexto de `DrawKit.Core.Geometry`. Cada teste deverá usar o namespace no ficheiro C# e reproduzir as operações relevantes, sem afirmar que o Markdown foi compilado diretamente.

Na secção §6.6, as três expressões de erro são apresentadas como comentários. Para verificar os resultados esperados devem transformar-se em lambdas de teste, por exemplo:

```csharp
ArgumentOutOfRangeException invalidComponent = Assert.Throws<ArgumentOutOfRangeException>(
    () => new DrawVector2D(double.NaN, 0.0));
Assert.Equal("x", invalidComponent.ParamName);

DrawVector2D vector = new(1.0, 2.0);
ArgumentOutOfRangeException invalidFactor = Assert.Throws<ArgumentOutOfRangeException>(
    () => vector.Scale(double.PositiveInfinity));
Assert.Equal("factor", invalidFactor.ParamName);

DrawVector2D maximum = new(double.MaxValue, 1.0);
Assert.Throws<OverflowException>(() => maximum.Scale(2.0));
```

Estes blocos servem apenas para ilustrar a futura implementação e **não constituem testes criados ou executados** nesta entrega.

## 5. Rastreabilidade e critérios de conclusão

| Etapa | Evidência necessária | Estado após esta entrega |
|---|---|---|
| Especificação EX-V2D-6.1–6.6 | Este documento e o milestone M9 | Concluída documentalmente |
| Implementação dos seis testes | `Geometry/DrawVector2DExamplesTests.cs` | Pendente — M10 |
| Revisão estática independente | Relatório `Geometry/Docs/DrawVector2DExamplesTests.Review.md` | Pendente — M10 |
| Compilação .NET 10 / V2D-016 | `Build.log`, `Build.binlog`, códigos de saída | Pendente |
| Execução e conformidade V2D-017 | `Tests.trx`, `ValidationSummary.md`, seis resultados `Passed` | Pendente |

A execução local será efetuada pelo utilizador com `Scripts/RunValidation.bat <DeliveryId>`, seguindo `Docs/ValidationWorkflow.md`. A confirmação de conformidade não poderá basear-se na existência dos ficheiros nem apenas na revisão estática. Em caso de falha, preservar o relatório e planear a correção em entrega própria.

## 6. Limitações e extensões

- Os testes comprovam os **comportamentos reproduzidos**, e não a compilação literal de cada bloco Markdown como programa autónomo.
- O âmbito termina em §6.6 e não cobre futuras operações entre `DrawPoint2D` e `DrawVector2D`, nem desenho 2D ou rendering.
- O critério V2D-017 só poderá ser encerrado após evidências de execução suficientes; a compilação e o teste de independência de WPF (V2D-016) seguem critérios próprios.
- Mudanças futuras aos exemplos exigem revisão da rastreabilidade e, se necessário, atualização da especificação antes de alterar os testes.
