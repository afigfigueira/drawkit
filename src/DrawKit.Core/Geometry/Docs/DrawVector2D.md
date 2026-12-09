# DrawVector2D — Especificação técnica do objeto

| Campo | Valor |
|---|---|
| Solução / projeto | `DrawKit` / `DrawKit.Core` |
| Namespace | `DrawKit.Core.Geometry` |
| Tipo proposto | `public readonly struct DrawVector2D : IEquatable<DrawVector2D>` |
| Documento | `src/DrawKit.Core/Geometry/Docs/DrawVector2D.md` |
| Implementação | `src/DrawKit.Core/Geometry/DrawVector2D.cs` — criada na Entrega 23 e validada tecnicamente |
| Estado | **Implementação concluída e validada tecnicamente; aprovação arquitetural formal pendente** |
| Milestones | `DrawKit.Core/ArchitecturalMilestones.md`, M4 (especificação) e M5 (implementação e validação) |
| Referências | [`README.md`](README.md), [`DrawPoint2D.md`](DrawPoint2D.md), [`CodingConventions.md`](../../../../Docs/CodingConventions.md) |

## 1. Propósito e motivação

`DrawVector2D` representa um **deslocamento ou uma grandeza vectorial livre** no plano euclidiano, com duas componentes `X` e `Y` expressas em `double`. Um vector não é uma posição: não possui origem espacial fixa nem representa um elemento visual. A sua finalidade é suportar cálculos geométricos e, no futuro, compor deslocamentos de pontos e operações de desenho sem dependências de WPF, pixels, DPI ou janelas.

## 2. Responsabilidades e exclusões

**Responsabilidades:** expor componentes finitas, obter norma e norma ao quadrado, somar/subtrair vectores, obter o oposto, multiplicar por escalar, calcular produtos escalar e determinante 2D, comparar igualdade exata ou aproximada, decompor e formatar o valor.

**Fora do âmbito:** representar uma posição (`DrawPoint2D`), normalizar implicitamente todos os vectores, efetuar renderização, lidar com unidades físicas, transformar coordenadas de ecrã, armazenar um ponto de aplicação ou garantir uma orientação do eixo Y.

## 3. Decisões de representação e invariantes

1. Tipo de valor **`readonly struct`** com `IEquatable<DrawVector2D>` e propriedades públicas de leitura `X`, `Y`.
2. O construtor público recebe `double x, double y` e rejeita `NaN`, `+Infinity` e `-Infinity` com `ArgumentOutOfRangeException` identificando o parâmetro inválido.
3. `default(DrawVector2D)` é válido e equivale ao vector zero `(0, 0)`; uma propriedade estática `Zero` é uma conveniência para esse valor.
4. Os métodos que **produzem um novo vector** não podem devolver componentes não finitas: quando uma operação produz overflow, é lançada `OverflowException`.
5. A instância é imutável; operações retornam novos valores.
6. Igualdade exata baseada em `double.Equals` de ambas as componentes, em consonância com `DrawPoint2D`; `+0.0` e `-0.0` são iguais e geram códigos hash coerentes. `AlmostEquals` não altera `Equals` nem `GetHashCode`.
7. Não existem estado global, referência a renderizadores ou convenções de unidades/píxeis implícitas.

## 4. Contrato público proposto

O seguinte bloco sintetiza as **assinaturas públicas implementadas**, mas constitui apenas documentação e não um ficheiro C# compilável:

```csharp
namespace DrawKit.Core.Geometry;

public readonly struct DrawVector2D : IEquatable<DrawVector2D>
{
    public double X { get; }
    public double Y { get; }
    public static DrawVector2D Zero { get; }

    public DrawVector2D(double x, double y);

    public double Length();
    public double LengthSquared();
    public double Dot(DrawVector2D other);
    public double Cross(DrawVector2D other);
    public DrawVector2D Add(DrawVector2D other);
    public DrawVector2D Subtract(DrawVector2D other);
    public DrawVector2D Negate();
    public DrawVector2D Scale(double factor);
    public bool AlmostEquals(DrawVector2D other, double absoluteTolerance);
    public void Deconstruct(out double x, out double y);

    public bool Equals(DrawVector2D other);
    public override bool Equals(object? obj);
    public override int GetHashCode();
    public override string ToString();
    public static bool operator ==(DrawVector2D left, DrawVector2D right);
    public static bool operator !=(DrawVector2D left, DrawVector2D right);
}
```

Nesta versão, **não são disponibilizados** operadores aritméticos `+`, `-`, `*` nem `/`; as operações são nomeadas para tornar explícitas as validações e a semântica. Operadores poderão ser ponderados após existir evidência de uso.

### 4.1. Construção e propriedades

| Membro | Contrato | Erros |
|---|---|---|
| `DrawVector2D(double x, double y)` | Guarda componentes finitas, preservando os valores representáveis | `ArgumentOutOfRangeException` se uma componente não for finita |
| `X`, `Y` | Leitura, sem mutação | Nenhum |
| `Zero` | Devolve o vector `(0, 0)` | Nenhum |

### 4.2. Comprimentos

- `Length()` devolve $\sqrt{X^{2} + Y^{2}}$ **não negativo**, utilizando cálculo escalado (`Math.Hypot` se suportado e adequado no ambiente alvo, ou algoritmo equivalente) para evitar overflow evitável durante o quadrado das componentes. Mesmo para componentes finitas, a norma pode ser `+Infinity` se não couber num `double`. O vector zero devolve `0`.
- `LengthSquared()` devolve $X^{2} + Y^{2}$, permitindo `+Infinity` quando o quadrado exceder a gama representável, sem lançar exceção. Não promete evitar underflow de números muito pequenos.
- Estas duas operações são **consultas escalares**, pelo que a regra de componentes finitas do vector resultante não se aplica aos seus resultados.

### 4.3. Produtos

- `Dot(other)` devolve $X * other.X + Y * other.Y$ (produto escalar).
- `Cross(other)` devolve $X * other.Y - Y * other.X$ (determinante escalar 2D, positivo para rotação anti-horária no referencial cartesiano usual).
- Ambos os produtos podem, em casos extremos, devolver resultados não finitos devido a overflow ou cancelamento numérico, incluindo `NaN` se operações intermediárias envolverem infinitos opostos. **Não garantem aritmética robusta para extremos** nesta versão. Os testes deverão cobrir explicitamente essa limitação.

### 4.4. Operações que devolvem vectores

| Membro | Resultado | Erros |
|---|---|---|
| `Add(other)` | $(X + other.X, Y + other.Y)$ | `OverflowException` quando qualquer componente resultante não for finita |
| `Subtract(other)` | $(X - other.X, Y - other.Y)$ | `OverflowException` quando qualquer componente resultante não for finita |
| `Negate()` | $(-X, -Y)$ | Nenhum para componentes finitas |
| `Scale(double factor)` | $(X * factor, Y * factor)$ | `ArgumentOutOfRangeException` se o fator não for finito; `OverflowException` se o produto produzir componente não finita |

A escala por zero resulta sempre no vector zero. A multiplicação pode perder precisão ou produzir subfluxo para zero, como é normal com `double`.

### 4.5. Igualdade e comparação aproximada

- `Equals(DrawVector2D)`, `Equals(object?)`, `==`, `!=` utilizam igualdade **exata** componente a componente.
- `GetHashCode()` é coerente com a igualdade, não é um identificador persistente e não promete estabilidade entre processos.
- `AlmostEquals(other, absoluteTolerance)` devolve `true` quando $\lvert X - other.X \rvert$ e $\lvert Y - other.Y \rvert$ são cada uma menores ou iguais à tolerância. A tolerância é **absoluta, finita e não negativa**; caso contrário, `ArgumentOutOfRangeException`.
- Diferenças entre componentes finitas podem sofrer overflow para `Infinity`, produzindo naturalmente `false` para uma tolerância finita.

### 4.6. Desconstrução e apresentação

- `Deconstruct(out double x, out double y)` devolve as componentes sem alterar o vector.
- `ToString()` devolve "$(X, Y)$" em cultura invariável e formato `G17`, reproduzindo a convenção de `DrawPoint2D`. Não se promete serialização JSON, CSV ou contrato de interoperabilidade.

## 5. Relação com DrawPoint2D

`DrawPoint2D` representa posição e `DrawVector2D` representa deslocamento. A API existente `DrawPoint2D.Translate(double deltaX, double deltaY)` permanece **inalterada nesta entrega**.

Possíveis integrações futuras, após **documentação e entrega própria**:

- `DrawPoint2D.Translate(DrawVector2D displacement)` para devolver um ponto transladado;
- `DrawPoint2D` menos `DrawPoint2D` para obter um vector;
- operações de soma ponto + vector, caso se justifiquem operadores tipados.

A criação da especificação de vector **não implica aprovação** destas assinaturas nem exige alterar o tipo de ponto já validado.

## 6. Exemplos de utilização da API implementada

> **Estado:** a API está implementada e os seis testes de conformidade EX-V2D-6.1–6.6 foram executados e aprovados na validação local da Entrega 29. Esses testes reproduzem operações e resultados; não compilam literalmente os blocos Markdown como programas autónomos.

### 6.1. Construção e componentes

```csharp
using DrawKit.Core.Geometry;

DrawVector2D displacement = new(3.0, 4.0);
double x = displacement.X;
double y = displacement.Y;
```

### 6.2. Norma e norma ao quadrado

```csharp
DrawVector2D vector = new(3.0, 4.0);
double length = vector.Length();           // 5
double squared = vector.LengthSquared();   // 25
```

### 6.3. Operações aritméticas sem mutação

```csharp
DrawVector2D first = new(2.0, -1.0);
DrawVector2D second = new(4.0, 5.0);
DrawVector2D sum = first.Add(second);       // (6, 4)
DrawVector2D difference = first.Subtract(second); // (-2, -6)
DrawVector2D scaled = first.Scale(2.0);     // (4, -2)
DrawVector2D opposite = first.Negate();     // (-2, 1)
```

### 6.4. Produtos escalar e vectorial 2D

```csharp
DrawVector2D east = new(1.0, 0.0);
DrawVector2D north = new(0.0, 1.0);
double dot = east.Dot(north);     // 0
double cross = east.Cross(north); // 1
```

### 6.5. Igualdade e desconstrução

```csharp
DrawVector2D vector = new(1.0, 2.0);
DrawVector2D same = new(1.0, 2.0);
bool equal = vector == same;                   // true
bool close = vector.AlmostEquals(same, 0.0);  // true
(double x, double y) = vector;
```

### 6.6. Tratamento de argumentos e overflow

```csharp
DrawVector2D vector = new(1.0, 2.0);
// Os exemplos seguintes lançam as exceções indicadas:
// new DrawVector2D(double.NaN, 0.0);             // ArgumentOutOfRangeException
// vector.Scale(double.PositiveInfinity);          // ArgumentOutOfRangeException
// new DrawVector2D(double.MaxValue, 1.0)
//     .Scale(2.0);                                // OverflowException
```

## 7. Política numérica, limitações e decisões abertas

- A precisão e as exceções são definidas por membro; o uso de `double` não representa aritmética exata.
- Um `readonly struct` não pode impedir que o resultado de operações escalares exceda `double.MaxValue`; os contratos de `Length`, `LengthSquared`, `Dot` e `Cross` distinguem explicitamente estes resultados.
- `Cross` em 2D devolve **escalar**, não um vector 3D.
- Não há normalização (`Normalize`, `Normalized`, `TryNormalize`) nesta versão: é preciso decidir separadamente o comportamento de vector zero, números subnormais, valores extremos e precisão.
- Não há divisão por escalar, rotação, ângulo, projeção ou transformações de matrizes nesta versão.
- A semântica geométrica de referencial, unidade e orientação dos eixos pertence ao consumidor.
- Os produtos `Dot` e `Cross` não oferecem garantias de resultado finito ou de robustez numérica em casos extremos; melhorias exigem novo contrato e testes.
- `Equals` é exato; uma comparação com tolerância não deve ser usada para chaves de dicionários por omissão.

## 8. Estratégia de testes e evidências obtidas

Os cenários V2D-001–V2D-015 foram cobertos por testes automatizados em `DrawKit.Core.Tests`, executados na validação da Entrega 29. V2D-016 foi verificado pela compilação .NET 10 e inspeção das dependências; V2D-017 foi verificado pela execução dos seis testes de conformidade dos exemplos. A tabela conserva a definição original dos critérios.

| ID | Cobertura | Critério principal |
|---|---|---|
| V2D-001 | Construção válida, coordenadas e imutabilidade | `X`, `Y` corretos; sem setters |
| V2D-002 | `default` e `Zero` | Ambos iguais ao vector zero |
| V2D-003 | Componentes `NaN` e infinitas | `ArgumentOutOfRangeException` com parâmetro correto |
| V2D-004 | `Length` em valores regulares e zero | Normas esperadas; resultado não negativo |
| V2D-005 | `Length` com componentes extremas | Evita overflow intermediário desnecessário |
| V2D-006 | `LengthSquared` e overflow | Valor regular e `+Infinity` quando apropriado |
| V2D-007 | `Dot` | Casos ortogonais, paralelos e sinais |
| V2D-008 | `Cross` | Orientação, antissimetria e casos colineares |
| V2D-009 | `Add` e `Subtract` | Componentes corretas e imutabilidade |
| V2D-010 | `Negate` e `Scale` | Oposto, fatores negativos e zero |
| V2D-011 | Overflow vectorial e escala inválida | Exceções previstas |
| V2D-012 | Igualdade exata e operadores | Igualdade estrutural e simetria |
| V2D-013 | `GetHashCode` | Valores iguais produzem hash igual |
| V2D-014 | `AlmostEquals` | Tolerância válida, fronteiras e rejeição inválida |
| V2D-015 | `Deconstruct` e `ToString` | Componentes e representação invariável G17 |
| V2D-016 | Compilação / independência | .NET 10 sem UI nem backend |
| V2D-017 | Conformidade dos exemplos | Reproduzir operações e resultados da secção 6 |

## 9. Critérios de aceitação por fase

### 9.1. Especificação (M4)

- Este documento existe e descreve propósito, contrato, invariantes, erros, exemplos, limitações e testes previstos.
- A sua criação está registada em `CHANGELOG.md` e `ArchitecturalMilestones.md` do projeto.
- **Não** se presume aprovação arquitetural, implementação ou validação funcional.

### 9.2. Implementação e validação técnica (M5 — Completed)

- `Geometry/DrawVector2D.cs` foi implementado na Entrega 23 com documentação XML e contratos previstos em M4.
- Os testes automatizados e respetivos exemplos foram documentados, implementados e revistos em entregas próprias.
- A compilação local da Entrega 29 confirmou 0 erros e 0 avisos; os 70 testes da solução foram aprovados, incluindo 27 testes unitários e seis testes dos exemplos de `DrawVector2D`.
- As invariantes de componentes finitas e as convenções C# são verificadas no âmbito dos testes e da revisão estática; a aprovação arquitetural formal é independente.

### 9.3. Evidência e limitações da validação

- A validação local da Entrega 29, registada na Entrega 30, utilizou o SDK .NET **10.0.403**, configuração **Debug**, com **0 erros**, **0 avisos** e **70/70 testes aprovados** na solução.
- Desses 70 resultados, **33** pertencem a `DrawVector2D`: 27 testes unitários e seis testes de conformidade dos exemplos.
- Evidência documental: [`2026-12-09-Delivery29.md`](../../../../Docs/ValidationEvidence/2026-12-09-Delivery29.md). Os relatórios brutos foram devolvidos pelo utilizador e não foram incorporados no arquivo oficial.
- **Limitação:** os testes dos exemplos reproduzem as operações e resultados da secção 6, mas não compilam literalmente os blocos Markdown como programas autónomos.
- A conclusão técnica de M5 não constitui aprovação arquitetural formal.

## 10. Sequência realizada e estado final

1. **Entrega 22 — `22-DrawKit.Core-06.zip`:** especificação individual; M4 concluído quanto à criação documental.
2. **Entrega 23 — `23-DrawKit.Core-07.zip`:** implementação `DrawVector2D.cs`; M5 iniciado.
3. **Entregas 24–29:** especificação, implementação e revisão estática dos testes V2D e dos seis exemplos.
4. **Execução local da Entrega 29:** compilação .NET 10 e 70 testes aprovados na solução; evidência formalizada globalmente na Entrega 30.
5. **Entrega 31 — `31-DrawKit.Core-08.zip`:** atualização do estado deste documento e conclusão formal de M5 (`S → C`).

**Estado final:** `DrawVector2D` está implementado e validado tecnicamente no âmbito dos critérios V2D-001–V2D-017 e das evidências disponíveis. A aprovação arquitetural formal permanece uma decisão independente.
