# Integração de DrawPoint2D com DrawVector2D — Especificação técnica

| Campo | Valor |
|---|---|
| Solução / projeto | `DrawKit` / `DrawKit.Core` |
| Namespace | `DrawKit.Core.Geometry` |
| Tipo a ampliar | `DrawPoint2D` (`readonly struct`) |
| Tipo de argumento | `DrawVector2D` (`readonly struct`) |
| Documento | `Geometry/Docs/DrawPoint2DVectorIntegration.md` |
| Estado | **Especificado; implementação, testes e validação pendentes** |
| Milestones locais | M6 (especificação), M7 (implementação e validação) |
| Referências | [`DrawPoint2D.md`](DrawPoint2D.md), [`DrawVector2D.md`](DrawVector2D.md), [`README.md`](README.md) |

## 1. Objetivo

Integrar semanticamente **posição** e **deslocamento**, permitindo transladar um `DrawPoint2D` por um `DrawVector2D`. Esta integração deve preservar os contratos públicos e as evidências de validação já obtidas para ambos os tipos; a nova sobrecarga será objeto de testes e validação independentes.

## 2. Âmbito e exclusões

**Incluído:** uma sobrecarga de `DrawPoint2D.Translate` que recebe um vector e devolve um novo ponto. O vector é um deslocamento livre: as suas componentes são interpretadas nas mesmas unidades e no mesmo referencial do ponto, sem conversão implícita.

**Excluído nesta etapa:** subtração de pontos, criação de vectores entre pontos, operadores `+`/`-`, mutação de `DrawPoint2D` ou `DrawVector2D`, transformações afins, referenciais, renderização, WPF e alterações na assinatura da sobrecarga existente `Translate(double, double)`. Novas operações exigirão especificação própria antes de qualquer implementação.

## 3. Contrato público proposto

Acrescentar à estrutura `DrawPoint2D` o seguinte método de instância:

```csharp
/// <summary>Returns a new point translated by the given vector.</summary>
/// <param name="displacement">The translation in the point's coordinate frame.</param>
/// <returns>A translated point, leaving the point and vector unchanged.</returns>
/// <exception cref="OverflowException">
/// A resulting coordinate cannot be represented as a finite double.
/// </exception>
public DrawPoint2D Translate(DrawVector2D displacement);
```

Este bloco representa a **assinatura proposta**, não uma implementação compilável. A sobrecarga não será criada nesta entrega.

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

Estes exemplos são **propostos e não executados**. A conformidade dos blocos completos e dos resultados será verificada numa fase posterior.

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

## 7. Plano incremental de execução

1. **M6 — Esta entrega:** criar o presente documento de especificação; não alterar código C#.
2. **M7 — Implementação:** acrescentar a sobrecarga em `Geometry/DrawPoint2D.cs`, com documentação XML.
3. **Projeto de testes:** especificar, implementar e rever os testes PVI-001–PVI-008, por entregas autónomas.
4. **Validação local:** executar compilação e testes no computador do utilizador e receber relatórios para análise.
5. **Conclusão documental:** encerrar M7 apenas com evidência verificável dos critérios definidos, sem confundir conclusão técnica com aprovação arquitetural formal.

## 8. Compatibilidade e decisões pendentes

- A nova sobrecarga é aditiva; `Translate(double, double)` permanece inalterado.
- As APIs de igualdade e formatação dos dois tipos não são modificadas.
- Não são introduzidos operadores nem conversões implícitas entre ponto e vector.
- Uma futura operação `VectorTo(DrawPoint2D)` ou equivalente será analisada separadamente, incluindo política numérica para subtrações extremas.
- A especificação constitui uma proposta técnica rastreável; não equivale a aprovação arquitetural formal nem a validação funcional.
