# DrawPoint2DVectorIntegrationTests — Especificação dos testes automatizados

| Campo | Valor |
|---|---|
| Solução / projeto | `DrawKit` / `DrawKit.Core.Tests` |
| Namespace de testes | `DrawKit.Core.Tests.Geometry` |
| Tipos envolvidos | `DrawKit.Core.Geometry.DrawPoint2D` e `DrawVector2D` |
| API sob teste | `DrawPoint2D.Translate(DrawVector2D displacement)` |
| Ficheiro C# previsto | `Geometry/DrawPoint2DVectorIntegrationTests.cs` |
| Framework | xUnit (`net10.0`) |
| Contrato de origem | `src/DrawKit.Core/Geometry/Docs/DrawPoint2DVectorIntegration.md`, §3–§6 |
| Entrega | `34-DrawKit.Core.Tests-15.zip` — 2026-12-09 |
| Estado | Especificação documental concluída; testes ainda não implementados nem executados |

## 1. Objetivo

Definir testes rastreáveis para os oito cenários **PVI-001 a PVI-008**, relativos à nova sobrecarga de translação de um ponto por um vector. Os testes devem demonstrar o comportamento público observável sem depender da implementação interna, de WPF ou de tecnologia de renderização. A sobrecarga foi acrescentada na Entrega 33, mas esta entrega **não a compila nem a valida**.

Este documento complementa `Geometry/Docs/README.md` e **não** substitui os testes já aprovados de `DrawPoint2D` e `DrawVector2D`: estes continuam a cobrir os respetivos contratos individuais. A nova integração requer validação autónoma.

## 2. Convenções de implementação futura

- Criar a classe pública `DrawPoint2DVectorIntegrationTests`, no namespace `DrawKit.Core.Tests.Geometry`, com métodos `[Fact]` e, se útil, `[Theory]` / `[InlineData]`.
- Rastrear cada cenário com um comentário `// PVI-nnn` ou nome identificável no método. Um cenário pode ter diversas variantes: **oito cenários não implicam oito execuções xUnit**.
- Declarar sempre tipos C# explícitos. Preferir construção abreviada à direita quando o tipo é contextual: `DrawPoint2D point = new(3.0, 4.0);`. Não usar `var`.
- Utilizar exclusivamente a API pública e asserções xUnit; evitar reflexão e pressupostos sobre a delegação interna, salvo quando estritamente exigido por um critério.
- Usar números binários exatamente representáveis nos exemplos de comparação exata. Não exigir exatidão algébrica para resultados afetados pelo arredondamento de `double`.
- Não alterar cultura, ambiente global nem estado partilhado; cada teste cria os próprios valores e funciona independentemente dos demais.
- Distinguir os testes funcionais PVI-001–PVI-007 da verificação de integração PVI-008, que exige relatórios de compilação e inspeção de dependências.

## 3. Matriz de rastreabilidade

| ID | Operação e entradas | Resultado esperado | Estratégia |
|---|---|---|---|
| **PVI-001** | `new DrawPoint2D(3, 4).Translate(new DrawVector2D(2, -1))` | Novo ponto exatamente `(5, 3)` | `[Fact]` e `Assert.Equal` por coordenada e valor |
| **PVI-002** | `new DrawPoint2D(-2, 6).Translate(DrawVector2D.Zero)` | Igualdade exata com origem; coordenadas preservadas | `[Fact]` |
| **PVI-003** | Comparar `point.Translate(vector)` com `point.Translate(vector.X, vector.Y)` em casos representativos | Resultados iguais; mesmas coordenadas; mesma política de overflow quando ocorrer | `[Theory]` com entradas finitas / `[Fact]` para overflow |
| **PVI-004** | Guardar `point` e `vector` antes da operação; transladar | Ambos os operandos conservam coordenadas originais | `[Fact]` |
| **PVI-005** | `point = (-4.5, 2.25)`, `vector=(-1.25, 0.5)` | Resultado exato `(-5.75, 2.75)` | `[Fact]` |
| **PVI-006** | `point = (double.MaxValue,0)`, `vector = (double.MaxValue,0)`; variante com `Y` negativo | `OverflowException` para cada componente que exceda a representação finita | `[Theory]` ou `[Fact]` separados |
| **PVI-007** | `default(DrawPoint2D)` e `default(DrawVector2D)`; zero numa das posições | Origem válida; translação por vector default devolve o ponto original; origem + vector finito devolve vector como coordenadas | `[Fact]` |
| **PVI-008** | Compilar solução e executar testes em `net10.0`; inspecionar `.csproj` | Build e testes com código de saída 0; nenhuma dependência direta de UI/WPF no projeto Core | Evidência externa `Build.log`, `Tests.trx` e inspeção documental |

## 4. Critérios detalhados

### 4.1. Casos básicos — PVI-001 e PVI-002

Verificar separadamente `X` e `Y`, bem como a igualdade estrutural de `DrawPoint2D` com o valor esperado. Em PVI-002, comparar `point.Translate(DrawVector2D.Zero)` com `point` através de `Equals`; não exigir identidade de referência, já que `DrawPoint2D` é `readonly struct`. PVI-001 deve distinguir a componente negativa do deslocamento da origem positiva.

### 4.2. Equivalência das sobrecargas — PVI-003

Para os valores $(3, 4) + (2, -1)$, $(-4.5, 2.25) + (-1.25, 0.5)$ e $(0, 0) + (1, -2)$, exigir que ambas as sobrecargas devolvam resultados idênticos. Um caso de overflow deve produzir `OverflowException` em ambas. **Não** exigir introspeção da implementação para provar a chamada delegada: a equivalência comportamental é o contrato testável.

### 4.3. Imutabilidade e precisão — PVI-004 e PVI-005

Guardar cópias dos operandos (`DrawPoint2D originalPoint = point; DrawVector2D originalVector = vector;`) antes da chamada. Confirmar igualdade e coordenadas inalteradas depois. Em PVI-005 usar frações exatas em base 2 (metades/quartos), evitando diferenças de arredondamento nas asserções de igualdade exata. Não estabelecer tolerâncias implícitas na API.

### 4.4. Limites numéricos — PVI-006

Confirmar `OverflowException` quando a soma das componentes finitas de ponto e vector resulta em infinito positivo ou negativo. Propor as variantes:

- X: `point = (double.MaxValue, 0.0)`, `vector = (double.MaxValue, 0.0)`.
- Y: `point = (0.0, -double.MaxValue)`, `vector = (0.0, -double.MaxValue)`.

A exceção verifica o resultado da operação, não a validade dos argumentos: ambos foram construídos com componentes finitas. Não impor conteúdo literal da mensagem de exceção ou uma classe de exceção derivada além do contrato.

### 4.5. Tipos por omissão — PVI-007

`default(DrawPoint2D)` e `default(DrawVector2D)` são valores zero e válidos. A translação do ponto por defeito pelo vector por defeito devolve `(0, 0)`; a translação de um ponto não nulo por vector por defeito devolve um valor igual ao original. Opcionalmente, `default(DrawPoint2D).Translate(new DrawVector2D(1, -2))` devolve `(1, -2)`. Não introduzir a hipótese de vectores `null` ou com NaN na instância válida, pois o contrato de `DrawVector2D` exclui esses estados.

### 4.6. Compilação e independência gráfica — PVI-008

PVI-008 **não** deve ser considerado aprovado apenas pela existência de métodos de teste ou por revisão estática. Exige execução de `Scripts/RunValidation.bat` no computador do utilizador, resultados consistentes de `Build.log`, `Build.binlog`, `Tests.trx` e `ValidationSummary.md`, e verificação do projeto `src/DrawKit.Core/DrawKit.Core.csproj` quanto à ausência de referências WPF/Windows Forms. A validação deve indicar SDK, configuração, identificador da entrega, códigos de saída e contagem de testes. Os resultados de validações anteriores não se aplicam automaticamente à nova sobrecarga.

## 5. Exemplos de futuros testes (ilustrativos; não implementados nesta entrega)

```csharp
// PVI-001
DrawPoint2D point = new(3.0, 4.0);
DrawVector2D displacement = new(2.0, -1.0);
DrawPoint2D moved = point.Translate(displacement);
Assert.Equal(new DrawPoint2D(5.0, 3.0), moved);
```

```csharp
// PVI-006
DrawPoint2D point = new(double.MaxValue, 0.0);
DrawVector2D displacement = new(double.MaxValue, 0.0);
Assert.Throws<OverflowException>(() => point.Translate(displacement));
```

## 6. Critérios de aceitação da implementação dos testes

1. A classe prevista implementa todos os cenários funcionais PVI-001–PVI-007, com identificação inequívoca, variantes adequadas e sem dependências gráficas.
2. Asserções demonstram tanto coordenadas resultantes como imutabilidade dos operandos; casos extremos verificam exceções e ausência de resultados vectoriais não finitos.
3. PVI-003 compara resultados e comportamento, não detalhes de implementação.
4. PVI-008 permanece pendente até existirem evidências locais; o relatório de revisão estática não substitui compilação ou execução.
5. O projeto de testes segue as convenções C# de tipos explícitos, isolamento, determinismo e dependências declaradas.
6. O registo da execução usa os relatórios e os identificadores de entrega estabelecidos em `Docs/ValidationWorkflow.md`.

## 7. Limitações e trabalho posterior

- Esta especificação não inclui operações de subtração entre pontos, `VectorTo`, operadores aritméticos sobre pontos, referenciais nem renderização.
- Os exemplos ilustrativos são fragmentos de teste, não programas independentes compilados.
- Os testes funcionais propostos não substituem verificações futuras com propriedades algébricas ou testes aleatórios adicionais.
- As verificações sobre dependências WPF são uma inspeção arquitetural complementar à compilação, não uma prova universal da ausência de todo código dependente de plataforma.
- A presente entrega não cria código C#, não altera os contratos de produção e não reivindica validação funcional nem aprovação arquitetural.

## 8. Sequência de execução

1. **Entrega 34 (`34-DrawKit.Core.Tests-15.zip`):** especificação documental e planeamento de M11/M12.
2. **Entrega seguinte:** implementação de `Geometry/DrawPoint2DVectorIntegrationTests.cs`, de acordo com PVI-001–PVI-007.
3. **Entrega posterior:** revisão estática documentada dos testes, separada da implementação.
4. **Validação local:** executar compilação e testes através de `Scripts/RunValidation.bat` e analisar os relatórios para avaliar PVI-008.
5. **Encerramento:** atualizar os milestones de `DrawKit.Core` somente após evidências verificáveis, em entrega própria do respetivo âmbito.

**Pausa:** nenhuma implementação de teste, revisão ou validação é efetuada nesta entrega.
