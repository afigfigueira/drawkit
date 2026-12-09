# DrawPoint2D — Especificação técnica do objeto

| Campo | Valor |
|---|---|
| Solução / projeto | `DrawKit` / `DrawKit.Core` |
| Namespace | `DrawKit.Core.Geometry` |
| Tipo implementado | `public readonly struct DrawPoint2D : IEquatable<DrawPoint2D>` |
| Ficheiro de documentação | `src/DrawKit.Core/Geometry/Docs/DrawPoint2D.md` |
| Ficheiro de implementação | `src/DrawKit.Core/Geometry/DrawPoint2D.cs` |
| Estado | **Implementado e validado no âmbito dos critérios técnicos de M3; aprovação arquitetural formal não registada** |
| Entregas relevantes | Especificação: `06-DrawKit.Core-03.zip`; implementação: `07-DrawKit.Core-04.zip`; formalização da validação local: `21-DrawKit.Core-05.zip` — 2026-12-08 |
| Referências | [`Geometry/Docs/README.md`](README.md); [`Docs/CodingConventions.md`](../../../../Docs/CodingConventions.md) |

> **Âmbito desta entrega:** define o comportamento e a API pretendidos. Os exemplos seguintes são **propostas de utilização**, não representam código já implementado nem testado.

## 1. Propósito e motivação

`DrawPoint2D` representa **uma posição no plano euclidiano** através de duas coordenadas reais (`X` e `Y`). É um valor geométrico, não um elemento gráfico: não sabe desenhar-se, não possui cor, espessura ou tamanho visual, e não depende de WPF, Windows Forms, píxeis ou DPI.

A motivação inicial é dar uma representação estável às posições usadas na conversão da API `StdDraw.java` (`point(x,y)`, `line(x0,y0,x1,y1)` e outras), sem contaminar `DrawKit.Core` com os tipos da plataforma de apresentação. Também servirá componentes 2D futuros; o suporte 3D será implementado num tipo distinto.

## 2. Responsabilidades e exclusões

**Responsabilidades:** armazenar coordenadas; validar a construção; suportar igualdade exata; calcular distâncias; produzir pontos deslocados; expor uma representação textual estável; facilitar leitura e decomposição das coordenadas.

**Fora do âmbito:** operações de renderização; conversão direta para `System.Windows.Point` ou `System.Drawing.Point`; transformação de coordenadas de ecrã; noção de viewport, orientação do eixo Y, escala ou unidades; comparação aproximada implícita; gestão de objetos mutáveis; operações próprias de vectores (normalização, produto escalar, etc.).

As translações por componentes são conveniência geométrica inicial. Depois de especificar `DrawVector2D`, poderá ser acrescentada uma sobrecarga com vector, sem criar dependência do núcleo em tipos WPF.

## 3. Decisões de representação

- **Estrutura imutável de valor:** `readonly struct`, para permitir composição simples, sem alocações de objetos por ponto e sem herança de implementação. `default(DrawPoint2D)` representa legitimamente `(0,0)`.
- **Coordenadas:** `double`, **finitas** em toda a construção pública; rejeitar `double.NaN`, `double.PositiveInfinity` e `double.NegativeInfinity`.
- **Propriedades:** `X` e `Y` têm apenas `get`; não existem métodos de mutação.
- **Sem referenciais implícitos:** `(0,0)` não significa necessariamente canto inferior esquerdo do canvas. O significado do referencial é fornecido pelos consumidores.
- **Sem operador `+`/`-` entre pontos nesta primeira versão:** ponto e vector têm semânticas distintas; os operadores serão avaliados quando existir `DrawVector2D`.
- **Igualdade:** estrutural, componente a componente, com `double.Equals`, sem tolerância. Como os valores são finitos, não há casos `NaN`; `+0.0` e `-0.0` consideram-se iguais. `Equals`, `==` e `GetHashCode` devem ser coerentes.
- **Concorrência:** instâncias são imutáveis e podem ser partilhadas sem sincronização.

### 3.1. Invariantes

1. `double.IsFinite(X) && double.IsFinite(Y)` em instâncias criadas pelos construtores e operações públicas.
2. O conteúdo da instância nunca muda após construção.
3. `new DrawPoint2D(0.0, 0.0) == default(DrawPoint2D)`.
4. `a == b` implica `a.GetHashCode() == b.GetHashCode()`.
5. Nenhuma operação lê ou altera estado gráfico global.

## 4. Contrato público proposto

```csharp
namespace DrawKit.Core.Geometry;

public readonly struct DrawPoint2D : IEquatable<DrawPoint2D>
{
    public double X { get; }
    public double Y { get; }

    public DrawPoint2D(double x, double y);

    public double DistanceTo(DrawPoint2D other);
    public double DistanceSquaredTo(DrawPoint2D other);
    public DrawPoint2D Translate(double deltaX, double deltaY);
    public bool AlmostEquals(DrawPoint2D other, double absoluteTolerance);
    public void Deconstruct(out double x, out double y);

    public bool Equals(DrawPoint2D other);
    public override bool Equals(object? obj);
    public override int GetHashCode();
    public override string ToString();
    public static bool operator ==(DrawPoint2D left, DrawPoint2D right);
    public static bool operator !=(DrawPoint2D left, DrawPoint2D right);
}
```

**Nota:** o bloco acima é a lista de assinaturas pretendidas, não um ficheiro C# compilável (a implementação dos membros foi deliberadamente omitida).

### 4.1. Membros e contratos detalhados

| Membro | Pré-condições | Resultado / pós-condições | Erros |
|---|---|---|---|
| `DrawPoint2D(double x, double y)` | `x`, `y` finitos | Instância imutável com as duas coordenadas | `ArgumentOutOfRangeException` para o argumento não finito |
| `X`, `Y` | Nenhuma | Valores fornecidos na construção; só leitura | Nenhum |
| `DistanceTo(other)` | `other` é um ponto válido | Distância euclidiana não negativa, calculada de modo numericamente estável quando representável | Sem exceção por overflow aritmético; pode resultar `+Infinity` |
| `DistanceSquaredTo(other)` | `other` válido | $(X - other.X)^{2} + (Y - other.Y)^{2}$, sem alterar instâncias | Sem exceção por overflow aritmético; pode resultar `+Infinity` |
| `Translate(deltaX,deltaY)` | Deslocamentos finitos | Novo ponto com coordenadas somadas | `ArgumentOutOfRangeException` para deslocamento não finito; `OverflowException` se a nova coordenada não for finita |
| `AlmostEquals(other, absoluteTolerance)` | Tolerância finita e `>= 0` | `|X-other.X| <= tol && |Y-other.Y| <= tol` | `ArgumentOutOfRangeException` se tolerância inválida |
| `Deconstruct(out x,out y)` | Nenhuma | Devolve as coordenadas originais | Nenhum |
| `Equals`, `==`, `!=` | Nenhuma | Igualdade exata de valores, reflexiva e simétrica | Nenhum |
| `GetHashCode()` | Nenhuma | Igualdade implica mesmo hash; hashes não são identificadores persistentes | Nenhum |
| `ToString()` | Nenhuma | Texto `"(X, Y)"` com representação `G17`, cultura invariável | Nenhum |

### 4.2. Precisão e valores extremos

- A fórmula matemática de distância é $\sqrt{(\Delta X)^{2} + (\Delta Y)^{2}}$. A implementação **não deve** fazer a soma ingénua de quadrados quando isso produzir overflow evitável; deverá recorrer a cálculo escalado ou equivalente.
- O resultado de uma distância pode ser `+Infinity` quando a distância real não cabe em `double`; isso não invalida os pontos de entrada. A documentação do método deve explicitar este caso.
- `DistanceSquaredTo` existe para algoritmos de comparação que evitam a raiz quadrada, mas **pode sofrer overflow mesmo quando `DistanceTo` é finita**. Não pode ser usado indiscriminadamente como substituto de distância em conjuntos com valores extremos.
- `AlmostEquals` é uma **comparação absoluta por componente**, não uma tolerância relativa nem uma distância radial. Para distância euclidiana com tolerância, a API poderá ganhar outro método explícito após avaliação.
- O valor de `absoluteTolerance` igual a zero coincide com a igualdade numérica por componentes para os pontos finitos aqui admitidos.
- O formato `ToString()` não constitui contrato de serialização versionado; serialização estruturada poderá ser especificada posteriormente.

## 5. Dependências

**Permitidas:** `System`, `System.Globalization` (para o formato textual) e APIs base de `net10.0`.

**Proibidas:** `System.Windows`, `System.Drawing`, WPF, Windows Forms, bibliotecas gráficas externas, `DrawKit.Rendering.Wpf`, `DrawKit.Drawing2D` e `DrawKit.Compatibility`.

As traduções entre `DrawPoint2D` e tipos de backends serão feitas nas camadas de adaptação, não por métodos deste objeto.

## 6. Exemplos de utilização (API proposta)

Todos os exemplos obedecem à convenção DrawKit: **tipo explícito à esquerda**, preferencialmente `new(...)` à direita e `var` só quando inevitável.

### 6.1. Construção e consulta

```csharp
using DrawKit.Core.Geometry;

DrawPoint2D point = new(10.0, 20.0);
Console.WriteLine(point.X); // 10
Console.WriteLine(point.Y); // 20

DrawPoint2D origin = new(0.0, 0.0);
Console.WriteLine(origin == default(DrawPoint2D)); // True
```

### 6.2. Distância entre pontos

```csharp
using DrawKit.Core.Geometry;

DrawPoint2D start = new(0.0, 0.0);
DrawPoint2D end = new(3.0, 4.0);

double distance = start.DistanceTo(end);
double squaredDistance = start.DistanceSquaredTo(end);

Console.WriteLine(distance);        // 5
Console.WriteLine(squaredDistance); // 25
```

### 6.3. Deslocamento sem mutação

```csharp
using DrawKit.Core.Geometry;

DrawPoint2D original = new(2.0, 3.0);
DrawPoint2D translated = original.Translate(5.0, -1.0);

Console.WriteLine(original);   // (2, 3)
Console.WriteLine(translated); // (7, 2)
```

### 6.4. Comparação exata e aproximada

```csharp
using DrawKit.Core.Geometry;

DrawPoint2D expected = new(1.0, 2.0);
DrawPoint2D actual = new(1.000001, 2.0);

bool exact = expected == actual;
bool approximate = expected.AlmostEquals(actual, 0.00001);

Console.WriteLine(exact);       // False
Console.WriteLine(approximate); // True
```

### 6.5. Desconstrução e coleções

```csharp
using DrawKit.Core.Geometry;

DrawPoint2D point = new(4.0, 6.0);
(double x, double y) = point;

HashSet<DrawPoint2D> visited = new();
visited.Add(point);

bool alreadyVisited = visited.Contains(new(x, y));
Console.WriteLine(alreadyVisited); // True
```

### 6.6. Tratamento de erros

```csharp
using DrawKit.Core.Geometry;

try
{
    DrawPoint2D invalid = new(double.NaN, 0.0);
}
catch (ArgumentOutOfRangeException exception)
{
    Console.WriteLine(exception.ParamName); // x
}

DrawPoint2D point = new(double.MaxValue, 0.0);
try
{
    DrawPoint2D invalidTranslation = point.Translate(double.MaxValue, 0.0);
}
catch (OverflowException)
{
    Console.WriteLine("O deslocamento excede o intervalo de double.");
}
```

### 6.7. Utilização conceptual com desenho 2D

```csharp
using DrawKit.Core.Geometry;

// A futura API de desenho poderá receber pontos imutáveis,
// mas DrawPoint2D não contém qualquer operação de renderização.
DrawPoint2D center = new(0.5, 0.5);
double radius = 0.25;

// Exemplo conceptual (não implementar aqui):
// drawing.Circle(center, radius);
```

## 7. Modelo de implementação sugerido

1. Construtor com validação por argumento antes da atribuição das propriedades.
2. Métodos sem dependência de estado externo; não há `IDisposable`, eventos nem sincronização.
3. Distância implementada com técnica estável (por exemplo, escalamento das diferenças), com testes para coordenadas muito grandes e muito pequenas.
4. `Equals(object?)` e `IEquatable<DrawPoint2D>` coerentes com os operadores.
5. `HashCode.Combine(X, Y)` ou mecanismo equivalente que respeite a igualdade de zero positivo/negativo.
6. Representação textual com `CultureInfo.InvariantCulture` e formatação `G17`; preservar a convenção acordada de `ToString()`.
7. Documentação XML em todos os membros públicos, mencionando invariantes e exceções.
8. Não introduzir conversões implícitas para coordenadas gráficas específicas.

## 8. Testes e critérios de aceitação

| ID | Cenário | Resultado esperado |
|---|---|---|
| P2D-001 | `new(3,4)` | `X=3`, `Y=4` |
| P2D-002 | `default(DrawPoint2D)` | `(0,0)` válido |
| P2D-003 | `NaN` / infinito em cada coordenada | `ArgumentOutOfRangeException` com `ParamName` correto |
| P2D-004 | Distância `(0,0)` → `(3,4)` | `5` |
| P2D-005 | Distância de ponto a si próprio | `0` |
| P2D-006 | Distância em valores extremos | Não devolver infinito quando resultado matemático for representável |
| P2D-007 | Distância quadrática | `25` no exemplo básico; overflow documentado |
| P2D-008 | Translação | Nova instância com coordenadas esperadas; origem inalterada |
| P2D-009 | Translação inválida e overflow | Exceções especificadas |
| P2D-010 | `Equals`, `==`, `!=` | Relações coerentes e reflexivas |
| P2D-011 | Hash com pontos iguais, incluindo `+0`/`-0` | Hash igual |
| P2D-012 | `AlmostEquals` tolerância 0 / positiva | Comportamento por componente |
| P2D-013 | `AlmostEquals` tolerância negativa ou não finita | `ArgumentOutOfRangeException` |
| P2D-014 | Desconstrução | `x` e `y` iguais às propriedades |
| P2D-015 | `ToString` com cultura do processo variável | Resultado invariável |
| P2D-016 | Projeto `DrawKit.Core` | Compila em `net10.0` sem WPF |
| P2D-017 | Exemplos da especificação | Compilam e comportam-se conforme os comentários após implementação |

**Critério técnico de conclusão de M3:** classe implementada, compilação `net10.0` bem-sucedida, cenários P2D-001 a P2D-017 comprovados no âmbito definido e nenhuma dependência de tecnologia de apresentação. **A aprovação arquitetural formal do contrato é uma decisão independente**, não inferida dos testes.

**Evidência obtida:** o relatório global [`2026-12-08-Delivery19.md`](../../../../Docs/ValidationEvidence/2026-12-08-Delivery19.md) documenta a compilação sem erros ou avisos e 37 testes aprovados (incluindo sete testes dos exemplos). A compilação literal dos blocos Markdown como programas autónomos não foi realizada; o exemplo 6.7 não constitui validação de renderização.

## 9. Limitações

- `double` não suporta aritmética exata para todos os números reais.
- O objeto não modela unidades físicas, referenciais geográficos ou precisão arbitrária.
- A igualdade exata é adequada a identidade por valores, mas pode ser inadequada para resultados de cálculos sujeitos a erro de arredondamento; utilizar `AlmostEquals` quando apropriado.
- A comparação aproximada por componente não é transitiva; **não** deve servir de regra de igualdade para dicionários ou conjuntos.
- O objeto não fornece transformações matriciais nem contém lógica de apresentação.

## 10. Extensões possíveis

- Operadores e métodos envolvendo `DrawVector2D` após especificação do tipo.
- Integração explícita com `DrawKit.Core.Transformations`.
- Comparações relativas ou combinadas em algoritmos numéricos dedicados.
- Serialização estruturada e conversores tipados em módulos apropriados.
- `DrawPoint3D`, coordenadas homogéneas e modelos 3D separados, sem alterar a semântica de `DrawPoint2D`.
- Interoperabilidade com bibliotecas gráficas através de adaptadores externos.

Nenhuma destas extensões está incluída no contrato atual.

## 11. Decisões implementadas e aprovação arquitetural

| Tema | Decisão técnica | Estado |
|---|---|---|
| Tipo | `readonly struct` | Implementada e validada tecnicamente; aprovação formal pendente |
| Valores | `double` finitos | Implementada e validada tecnicamente; aprovação formal pendente |
| Igualdade | Exata por coordenadas | Implementada e validada tecnicamente; aprovação formal pendente |
| Comparação aproximada | Tolerância absoluta por coordenada | Implementada e validada tecnicamente; aprovação formal pendente |
| Distância | Algoritmo estável, `+Infinity` se irrepresentável | Implementada e validada tecnicamente; aprovação formal pendente |
| Distância quadrática | Disponível, overflow documentado | Implementada e validada tecnicamente; aprovação formal pendente |
| Translação | Componentes `double` e novo ponto | Implementada e validada tecnicamente; aprovação formal pendente |
| Texto | `ToString()` invariável com `G17` | Implementada e validada tecnicamente; aprovação formal pendente |
| Dependência de WPF | Proibida | Já definido no namespace |
| Estilo C# | Tipos explícitos, `new(...)` preferido | Convenção aprovada |

## 12. Estado e sequência

1. **M1:** `Geometry/Docs/README.md` — criado na entrega `05-DrawKit.Core-02.zip`; a aprovação arquitetural permanece independente.
2. **M2:** `Geometry/Docs/DrawPoint2D.md` — criado na entrega `06-DrawKit.Core-03.zip`; contrato proposto, ainda por aprovar.
3. **M3:** `Geometry/DrawPoint2D.cs` — implementado na entrega `07-DrawKit.Core-04.zip`; compilação e testes locais concluídos e registados nas Entregas 14 e 19; conclusão documental formalizada na Entrega `21-DrawKit.Core-05.zip`.

**Nota de validação:** P2D-001 a P2D-016 foram cobertos por testes e compilação; P2D-017 foi verificado mediante sete testes xUnit que reproduzem o comportamento dos exemplos. Não houve compilação literal dos blocos Markdown nem validação gráfica de renderização. Não foi registada uma aprovação arquitetural formal autónoma.