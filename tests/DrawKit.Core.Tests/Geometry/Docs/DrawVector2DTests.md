# DrawVector2DTests — Especificação dos testes automatizados

| Campo | Valor |
|---|---|
| Solução / projeto | `DrawKit` / `DrawKit.Core.Tests` |
| Namespace dos testes | `DrawKit.Core.Tests.Geometry` |
| Tipo sob teste | `DrawKit.Core.Geometry.DrawVector2D` |
| Ficheiro de testes previsto | `Geometry/DrawVector2DTests.cs` — **não criado nesta entrega** |
| Framework | xUnit, .NET 10, conforme `DrawKit.Core.Tests.csproj` |
| Contrato de referência | `src/DrawKit.Core/Geometry/Docs/DrawVector2D.md`, secção 8; API de `DrawVector2D.cs` |
| Entrega documental | `24-DrawKit.Core.Tests-09.zip` — 2026-12-09 |
| Estado | Especificação concluída; implementação, compilação e execução pendentes |

## 1. Objetivo e âmbito

Definir os **17 cenários V2D-001 a V2D-017** previstos na especificação de produção, com entradas, resultados observáveis, limites de precisão, exceções e rastreabilidade. A presente entrega não cria nem executa testes. A especificação existente e a implementação são tratadas como fontes distintas: divergências identificadas posteriormente devem ser documentadas e corrigidas em entrega própria, sem alterar silenciosamente o contrato.

Os testes unitários verificarão a API pública sem aceder a detalhes internos, usar WPF ou depender de estado global. V2D-016 e V2D-017 são critérios de integração: não devem ser dados por aprovados apenas porque foi criado o ficheiro `DrawVector2DTests.cs`.

## 2. Convenções e preparação

- Classe prevista: `public sealed class DrawVector2DTests` no namespace `DrawKit.Core.Tests.Geometry`; métodos `[Fact]` para casos específicos e `[Theory]` / `[InlineData]` para matrizes de argumentos. Identificar cada cenário V2D no nome de teste ou em comentário imediatamente adjacente.
- Todos os exemplos C# devem declarar tipos explícitos; preferir `DrawVector2D vector = new(3.0, 4.0);`. `var` não deve ser utilizado sem necessidade estrita.
- Usar `Assert.Equal`, `Assert.True`, `Assert.False`, `Assert.Throws<T>` e verificar `ParamName` onde o contrato define o argumento rejeitado. Não comparar mensagens de exceção.
- Verificar valores representáveis exatamente quando a aritmética o permita; para valores extremos, especificar invariantes e tolerâncias **relativas** justificadas, sem prometer identidade bit a bit quando não garantida.
- Não fazer alterações globais de cultura durante testes paralelos; preferir comparar `ToString()` em culturas distintas usando uma cultura temporária restaurada num bloco `finally`, ou isolar o teste adequadamente.
- Um cenário pode gerar vários métodos ou vários casos xUnit: **17 IDs não significam 17 execuções**.
- Os comandos e relatórios locais seguem `Docs/ValidationWorkflow.md`: `Build.log`, `Build.binlog`, `Tests.trx` e `ValidationSummary.md`, produzidos pelo launcher `Scripts/RunValidation.bat` ou pelo PowerShell correspondente.
- Semântica de `double`: resultados escalares não finitos podem ser válidos em `Length`, `LengthSquared`, `Dot` e `Cross`; resultados **vetoriais** não finitos devem lançar `OverflowException`, quando indicado pelo contrato.

## 3. Matriz dos cenários e dos resultados esperados

| ID | Entradas e operação | Resultado esperado | Abordagem |
|---|---|---|---|
| **V2D-001** | `new(3,4)`; propriedades e imutabilidade | `X=3`, `Y=4`; sem setters públicos; valor original não mutável | `[Fact]` e inspeção da API |
| **V2D-002** | `default(DrawVector2D)`, `Zero`, `new(0,0)` | Todos têm componentes zero e igualdade exata | `[Fact]` |
| **V2D-003** | `NaN`, `+Infinity`, `-Infinity` em `x` e `y` | `ArgumentOutOfRangeException` e `ParamName` igual a `x` ou `y` | `[Theory]` |
| **V2D-004** | `Length()` de `(3,4)`, `(0,0)`, `(-5,0)` | `5`, `0`, `5`; nunca negativo | `[Fact]` |
| **V2D-005** | `Length()` de `(1e200,0)`, `(MaxValue,MaxValue)` e valor subnormal | Primeiro finito ~`1e200`; segundo `+Infinity` (norma real não representável); subnormal positivo preservado nos casos definidos | `[Fact]` |
| **V2D-006** | `LengthSquared()` de `(3,4)`, `(1e200,0)`, `(0,0)` | `25`, `+Infinity`, `0` | `[Fact]` |
| **V2D-007** | `Dot()` de `(1,0)` com `(0,1)`, `(3,4)` com `(1,2)` e extremos opostos | `0`, `11`; em produto extremo admite-se `Infinity`/`NaN` conforme operações IEEE 754 | `[Fact]` |
| **V2D-008** | `Cross()` de eixos ortogonais, inversão de operandos e paralelos | `1`, `-1`, `0`; antissimetria nos casos exatos | `[Fact]` |
| **V2D-009** | `Add` / `Subtract` de `(2,-1)` e `(4,5)` | Soma `(6,4)`, diferença `(-2,-6)`; operandos inalterados | `[Fact]` |
| **V2D-010** | `Negate()` e `Scale()` de `(2,-1)` por `2`, `-1`, `0` | `(-2,1)`, `(4,-2)`, `(-2,1)`, `(0,0)`; original intacto | `[Fact]` |
| **V2D-011** | `Add(MaxValue,0)+(MaxValue,0)`, `Subtract(MaxValue,0)-(-MaxValue,0)`, `Scale(MaxValue,1)` por `2`, fator não finito | `OverflowException` para resultado vetorial não finito; `ArgumentOutOfRangeException` com `ParamName=factor` para fator inválido | `[Fact]` + `[Theory]` |
| **V2D-012** | `Equals`, `Equals(object?)`, `==`, `!=` com iguais, distintos, `null`, outro tipo, zeros com sinal | Igualdade exata, simétrica e coerente; `null` e outro tipo são diferentes | `[Fact]` |
| **V2D-013** | `GetHashCode` de valores iguais, incluindo `+0.0` e `-0.0` | Mesmo hash para valores iguais; não exigir hashes diferentes para valores distintos | `[Fact]` |
| **V2D-014** | `AlmostEquals` com tolerância `0`, tolerâncias aceitáveis nas fronteiras, valores negativos e não finitos | Comparação absoluta **por componente**; tolerância inválida lança `ArgumentOutOfRangeException` (`absoluteTolerance`) | `[Fact]` + `[Theory]` |
| **V2D-015** | `Deconstruct()` de `(4,6)` e `ToString()` de `(1.5,-2.25)` em cultura com vírgula | Valores `4` e `6`; texto invariável `"(1.5, -2.25)"`, formato `G17` | `[Fact]` |
| **V2D-016** | Compilar solução .NET 10; verificar projeto e referências | Build concluído; biblioteca sem dependências UI/WPF | Validação de projeto + evidências externas |
| **V2D-017** | Exemplos §6.1–§6.6 de `DrawVector2D.md` | Operações, resultados e exceções reproduzidos; diferenças entre excertos e programas completos devidamente documentadas | Testes de conformidade + validação de integração |

## 4. Especificações detalhadas

### 4.1. Construção e invariantes — V2D-001 a V2D-003

Para `(3,4)` exigir componentes exatas. `default(DrawVector2D)` e `Zero` devem ser equivalentes a `new DrawVector2D(0,0)`; a representação por `readonly struct` exclui propriedades públicas de escrita. A rejeição de componentes não finitas será avaliada separadamente para `x` e `y`, mantendo a outra componente válida; testar os três valores inválidos em ambas as posições. Não inferir tratamento de dois argumentos inválidos simultaneamente além da ordem efetiva do construtor.

### 4.2. Norma e limite de representação — V2D-004 a V2D-006

A norma de `(3,4)` é `5.0` e a norma do zero é `0.0`. Para `(1e200,0)` exigir resultado finito e relação `Math.Abs(length / 1e200 - 1.0) <= 1e-14`; não aceitar `Infinity` por overflow intermédio evitável. Para `(double.MaxValue,double.MaxValue)`, admitir e esperar `PositiveInfinity`, visto que a norma matemática excede `double.MaxValue`. Para `new(double.Epsilon,0).Length()` exigir valor positivo e finito (o algoritmo escalado consegue preservá-lo neste caso). `LengthSquared()` devolve `25.0` para `(3,4)` e `PositiveInfinity` para `(1e200,0)`; não exigir ausência universal de underflow.

### 4.3. Produtos — V2D-007 e V2D-008

`Dot(new(1,0),new(0,1)) == 0.0`, `Dot(new(3,4),new(1,2)) == 11.0`. `Cross(new(1,0),new(0,1)) == 1.0`, em sentido inverso `-1.0`, vetores colineares com números pequenos inteiros `0.0`. Em extremos, `Dot` e `Cross` podem resultar em `Infinity` ou `NaN`: por exemplo, produtos de componentes finitas cujo valor intermédio provoca operações `Infinity - Infinity` ou `Infinity + (-Infinity)`. Não exigir exceção nem robustez numérica que o contrato não promete.

### 4.4. Aritmética e exceções — V2D-009 a V2D-011

Com `(2,-1)` e `(4,5)`, exigir `Add==(6,4)` e `Subtract==(-2,-6)`, bem como a imutabilidade de ambos. `Negate` de `(2,-1)` devolve `(-2,1)`; `Scale(2)`, `Scale(-1)` e `Scale(0)` devolvem os resultados documentados. `Scale(NaN)`, `Scale(±Infinity)` lança `ArgumentOutOfRangeException` com `ParamName` `factor`. `Add`, `Subtract` e `Scale` com overflow de componente devolvida devem lançar `OverflowException`, mesmo quando todos os argumentos são finitos; as consultas escalares estão excluídas desta regra.

### 4.5. Igualdade, hashes e tolerância — V2D-012 a V2D-014

Verificar reflexividade, simetria e consistência entre `Equals(DrawVector2D)`, `Equals(object?)`, `==` e `!=`. `Equals((object?)null)` deve devolver `false`; comparar com `object` de outro tipo também. Hashes de vetores iguais — incluindo zeros com sinais opostos — têm de coincidir; não testar valores absolutos de hash entre processos. `AlmostEquals(other,0)` corresponde à igualdade por componentes finitas. Verificar, por exemplo, `(1,2)` versus `(1.000001,2)` com tolerância `1e-5` (`true`) e zero (`false`). Fronteiras inclusivas: escolher incrementos exatamente representáveis, como `(1,2)` versus `(1.5,2.5)` com tolerância `0.5` (`true`); um incremento `0.5001` não passa. Tolerâncias negativas, `NaN` e infinidades são inválidas e devem indicar `absoluteTolerance`.

### 4.6. Desconstrução e formatação — V2D-015

Testar `vector.Deconstruct(out double x,out double y)` e a sintaxe `(double x,double y) = vector`. Para `ToString`, usar `(1.5,-2.25)`, que possui representação decimal simples e estável com `G17`; exigir `"(1.5, -2.25)"`. Comparar sob cultura diferente apenas com restauração garantida em `finally` e sem interferir com testes concorrentes; o método implementado usa `CultureInfo.InvariantCulture`.

### 4.7. Compilação e conformidade de exemplos — V2D-016 e V2D-017

**V2D-016:** compilar efetivamente a solução e o projeto `DrawKit.Core` com .NET 10; verificar sucesso no `Build.log`, o código de saída da compilação e a ausência de dependências WPF no `.csproj` e referências diretas. A existência de código-fonte não substitui evidência de compilação.

**V2D-017:** reproduzir os exemplos §6.1 a §6.6 da especificação: componentes, norma, aritmética, produtos, igualdade/desconstrução e argumentos inválidos/overflow. Os comentários e excertos ilustrativos não são por si mesmos programas completos; **não** afirmar que os blocos Markdown foram compilados literalmente se apenas as operações equivalentes foram testadas. Os exemplos §6 incluem chamadas comentadas para exceções e não exigem reprodução de uma interface gráfica.

A validação deverá indicar separadamente: (a) revisão de conformidade; (b) implementação dos testes dos exemplos; (c) compilação; (d) execução com resultados TRX. Seguir a separação de fases já adotada para `DrawPoint2D`.

## 5. Exemplos ilustrativos para a futura implementação de testes

Os blocos seguintes são exemplos de desenho dos testes e **não representam testes implementados nesta entrega**.

```csharp
DrawVector2D vector = new(3.0, 4.0);
Assert.Equal(5.0, vector.Length());
Assert.Equal(25.0, vector.LengthSquared());
```

```csharp
DrawVector2D first = new(2.0, -1.0);
DrawVector2D second = new(4.0, 5.0);
Assert.Equal(new DrawVector2D(6.0, 4.0), first.Add(second));
Assert.Equal(new DrawVector2D(-2.0, -6.0), first.Subtract(second));
```

```csharp
DrawVector2D vector = new(double.MaxValue, 0.0);
Assert.Throws<OverflowException>(() => vector.Scale(2.0));
Assert.Throws<ArgumentOutOfRangeException>(() => vector.Scale(double.NaN));
```

## 6. Rastreabilidade e critérios de aceitação

- Existe uma correspondência identificável entre cada um dos IDs V2D-001 a V2D-017 e um conjunto de entradas/resultados esperados.
- A futura implementação unitária de V2D-001 a V2D-015 será entregue em ficheiro C# **posterior** à presente especificação.
- As verificações de integração V2D-016 e V2D-017 serão registadas separadamente e apenas concluídas após evidência local adequada; P2D já validado não implica V2D validado.
- O namespace de testes permanece independente de UI/WPF, segundo `Geometry/Docs/README.md`.
- A presente entrega não modifica o contrato nem o código de `DrawVector2D`.
- A criação deste documento não representa aprovação arquitetural, compilação, execução ou sucesso de testes.

## 7. Sequência prevista

1. **Entrega 24 (`24-DrawKit.Core.Tests-09.zip`)**: presente especificação documental.
2. **Entrega posterior**: implementação dos testes unitários de V2D-001 a V2D-015.
3. **Entrega posterior**: revisão estática e planeamento de conformidade dos exemplos V2D-017.
4. **Entregas posteriores**: especificação e implementação dos testes dos exemplos, quando necessários, respeitando a pausa entre ficheiros.
5. **Validação local**: execução através de `Scripts/RunValidation.bat` e análise dos relatórios antes de concluir milestones de validação.
