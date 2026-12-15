# Integração de DrawPoint2D com DrawVector2D — Especificação técnica

| Campo | Valor |
|---|---|
| Solução / projeto | `DrawKit` / `DrawKit.Core` |
| Namespace | `DrawKit.Core.Geometry` |
| Tipo a ampliar | `DrawPoint2D` (`readonly struct`) |
| Tipo de argumento | `DrawVector2D` (`readonly struct`) |
| Documento | [DrawPoint2DVectorIntegration.md](Geometry/Docs/DrawPoint2DVectorIntegration.md) |
| Estado | **Implementado e validado tecnicamente** — evidência da execução local da Entrega 36, formalizada na Entrega 37; aprovação arquitetural formal independente |
| Milestones locais | M6 (especificação), M7 (implementação e validação) |
| Referências | [DrawPoint2D.md](DrawPoint2D.md), [DrawVector2D.md](DrawVector2D.md), [README.md](README.md) |

## 1. Objetivo

Integrar semanticamente **posição** e **deslocamento**, permitindo transladar um `DrawPoint2D` por um `DrawVector2D`. Esta integração deve preservar os contratos públicos e as evidências de validação já obtidas para ambos os tipos; a nova sobrecarga será objeto de testes e validação independentes.

## 2. Âmbito e exclusões

**Incluído:** uma sobrecarga de `DrawPoint2D.Translate` que recebe um vector e devolve um novo ponto. O vector é um deslocamento livre: as suas componentes são interpretadas nas mesmas unidades e no mesmo referencial do ponto, sem conversão implícita.

**Excluído nesta etapa:** subtração de pontos, criação de vectores entre pontos, operadores `+`/`-`, mutação de `DrawPoint2D` ou `DrawVector2D`, transformações afins, referenciais, renderização, WPF e alterações na assinatura da sobrecarga existente `Translate(double, double)`. Novas operações exigirão especificação própria antes de qualquer implementação.

## 3. Contrato público proposto

A estrutura `DrawPoint2D` disponibiliza o seguinte método de instância:

```csharp
/// <summary>Returns a new point translated by the given vector.</summary>
/// <param name="displacement">The translation in the point's coordinate frame.</param>
/// <returns>A translated point, leaving the point and vector unchanged.</returns>
/// <exception cref="OverflowException">
/// A resulting coordinate cannot be represented as a finite double.
/// </exception>
public DrawPoint2D Translate(DrawVector2D displacement);
```

Este bloco apresenta a assinatura e a documentação XML da sobrecarga implementada na Entrega 33; não é, isoladamente, uma declaração C# compilável. A implementação efetiva delega em `Translate(displacement.X, displacement.Y)`.

### 3.1. Semântica e equivalência

Para `DrawPoint2D point` e `DrawVector2D displacement`, o resultado deve ser equivalente a:

```csharp
DrawPoint2D result = point.Translate(displacement.X, displacement.Y);
```

A implementação preferencial delega diretamente na sobrecarga existente, evitando duplicação de regras numéricas e de tratamento de erros. A assinatura não recebe `null`: `DrawVector2D` é um tipo de valor não anulável.

### 3.2. Invariantes

1. O ponto original e o vector original não sofrem mutação.
2. O ponto resultante conserva a representação `double` e contém apenas coordenadas finitas.
3. `DrawVector2D.Zero` produz um ponto igual ao de origem (`Equals`); não é exigida identidade de referência, pois os pontos são valores.
4. A soma em cada componente segue a aritmética `double` existente, sem arredondamentos ou tolerâncias ocultas.
5. Um resultado não finito causa `OverflowException`, com a mesma semântica de `Translate(double, double)`.
6. Os componentes do vector são sempre finitos pelo contrato de `DrawVector2D`, incluindo `default(DrawVector2D)`; não é necessária nova validação dos argumentos do vector.
7. Não são introduzidas dependências de WPF, Windows Forms ou de outros sistemas de desenho.

## 4. Exceções e limites numéricos

| Situação | Comportamento esperado |
|---|---|
| Componentes usuais e resultado finito | Novo `DrawPoint2D` transladado |
| Vector zero | Novo valor igual ao ponto inicial |
| Aritmética com resultado finito, mas arredondado por `double` | Resultado conforme a sobrecarga existente |
| Soma que produz `+Infinity` ou `-Infinity` | `OverflowException` |
| Tentativa de construir vector com `NaN` ou infinito | `ArgumentOutOfRangeException` no construtor **do vector**, antes de invocar a sobrecarga |

A operação não garante aritmética exata em números reais; respeita as limitações de `double`. Não se deve declarar que `Translate` lança exceções para componentes não finitas do argumento `displacement`, pois tais valores não são representáveis por uma instância válida de `DrawVector2D`.

## 5. Exemplos propostos

### 5.1. Translação usual

```csharp
using DrawKit.Core.Geometry;

DrawPoint2D point = new(3.0, 4.0);
DrawVector2D displacement = new(2.0, -1.0);
DrawPoint2D moved = point.Translate(displacement);

// moved.X == 5.0; moved.Y == 3.0
// point.X == 3.0; point.Y == 4.0
```

### 5.2. Vector zero

```csharp
DrawPoint2D point = new(-2.0, 6.0);
DrawPoint2D unchanged = point.Translate(DrawVector2D.Zero);

// unchanged.Equals(point) == true
```

### 5.3. Exceção por overflow

```csharp
DrawPoint2D point = new(double.MaxValue, 0.0);
DrawVector2D displacement = new(double.MaxValue, 0.0);

// point.Translate(displacement) lança OverflowException
```

Estes exemplos apresentam o comportamento da API implementada. A validação local comprovou os cenários PVI através de testes automatizados; não foi realizada compilação literal dos blocos Markdown como programas autónomos.

## 6. Plano de testes (PVI-001 a PVI-008)

| ID | Cenário | Resultado esperado |
|---|---|---|
| PVI-001 | Translação de `(3, 4)` por `(2, -1)` | `(5, 3)` |
| PVI-002 | Translação por `DrawVector2D.Zero` | Igualdade exata com o ponto original |
| PVI-003 | Comparação com `Translate(dx, dy)` | Resultado igual para entradas representativas |
| PVI-004 | Imutabilidade dos dois operandos | Propriedades originais inalteradas |
| PVI-005 | Translação com componentes negativas e valores fracionários | Resultado coerente com a aritmética `double` |
| PVI-006 | Overflow num dos componentes resultantes | `OverflowException` |
| PVI-007 | `default(DrawPoint2D)` e `default(DrawVector2D)` | Ponto zero válido e operação sem exceção |
| PVI-008 | Independência de renderização e compilação no projeto `net10.0` | Compilação sem dependências gráficas e testes executados |

A criação dos testes será precedida pela respetiva especificação no projeto `DrawKit.Core.Tests`. As evidências de execução serão recolhidas por `Scripts/RunValidation.bat` e pelos relatórios definidos em `Docs/ValidationWorkflow.md`. A revisão estática não substitui testes executados.

## 7. Histórico de execução e validação

1. **Entrega 32 — M6:** especificação da integração criada.
2. **Entrega 33 — M7 iniciado:** sobrecarga implementada com documentação XML.
3. **Entregas 34–36:** testes PVI especificados, implementados e revistos estaticamente.
4. **Execução local da Entrega 36:** compilação `net10.0` bem-sucedida (0 erros, 0 avisos), 81 testes aprovados no total, dos quais 11 testes PVI; SDK .NET `10.0.403`.
5. **Entrega 37:** evidência registada no relatório global [2026-12-14-Delivery36.md](Docs/ValidationEvidence/2026-12-14-Delivery36.md), incluindo a verificação por inspeção da ausência de dependências WPF/Windows Forms nos ficheiros relevantes. A previsão anterior de 12 execuções PVI foi corrigida para 11 efetivas.
6. **Entrega 38 — M7 concluído:** encerramento documental da validação técnica, sem afirmar aprovação arquitetural formal nem certificação universal de portabilidade.

## 8. Compatibilidade e decisões pendentes

- A nova sobrecarga é aditiva; `Translate(double, double)` permanece inalterado.
- As APIs de igualdade e formatação dos dois tipos não são modificadas.
- Não são introduzidos operadores nem conversões implícitas entre ponto e vetor.
- Uma futura operação `VectorTo(DrawPoint2D)` ou equivalente será analisada separadamente, incluindo política numérica para subtrações extremas.
- A especificação está implementada e validada tecnicamente no âmbito dos cenários PVI e da evidência local; a aprovação arquitetural formal permanece independente. A inspeção das dependências não prova portabilidade em todos os ambientes.

## 9. Resultado de validação e limites de evidência

**PVI-001–PVI-007:** os casos implementados foram executados com sucesso; **PVI-008:** compilação `net10.0` bem-sucedida e ausência de dependências de renderização identificadas nos ficheiros relevantes examinados. Na execução local de 2026-12-14 (Entrega 36), o relatório TRX regista **81/81 testes aprovados**, incluindo **11/11 testes PVI**; a compilação registou **0 erros e 0 avisos**.

**Fontes:** [2026-12-14-Delivery36.md](Docs/ValidationEvidence/2026-12-14-Delivery36.md) (Entrega 37) e os relatórios brutos conservados em `36-DrawKit.Core.Tests-17-RunValidation-Out.zip`, devolvido pelo utilizador. Os relatórios brutos não são incorporados no ZIP oficial. Esta validação não comprova ausência de defeitos, compatibilidade com todos os backends nem aprovação arquitetural formal.
