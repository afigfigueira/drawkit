# DrawPoint2DTests — Especificação dos testes automatizados

| Campo | Valor |
|---|---|
| Solução / projeto | `DrawKit` / `DrawKit.Core.Tests` |
| Namespace de testes | `DrawKit.Core.Tests.Geometry` |
| Tipo sob teste | `DrawKit.Core.Geometry.DrawPoint2D` |
| Ficheiro de testes previsto | `Geometry/DrawPoint2DTests.cs` |
| Framework de testes | xUnit, conforme `DrawKit.Core.Tests.csproj` |
| Origem do contrato | `src/DrawKit.Core/Geometry/Docs/DrawPoint2D.md`, §8; API de `DrawPoint2D.cs` |
| Entrega | `11-DrawKit.Core.Tests-03.zip` — 2026-12-02 |
| Estado | Especificação concluída; testes não implementados nem executados |

## 1. Objetivo e limites

Definir os dados, as pré-condições, as operações, os resultados esperados e a rastreabilidade dos **17 cenários P2D-001 a P2D-017** previstos na especificação de produção. A presente entrega é exclusivamente documental: não cria `DrawPoint2DTests.cs`, não compila e não executa testes.

A documentação arquitetural de [`README.md`](README.md) estabelece isolamento, nomeação e metodologia geral. A presente especificação detalha o comportamento observável da API pública, sem depender de WPF ou de implementação interna. Não corrigir automaticamente divergências entre contrato e código: identificá-las na revisão e tratá-las num evento separado.

## 2. Ambiente, organização e critérios de execução

- Projeto `tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj`, com `net10.0`, xUnit, `Microsoft.NET.Test.Sdk` e adaptador do Visual Studio; a restauração das dependências permanece por confirmar.
- Classe `DrawPoint2DTests` no namespace `DrawKit.Core.Tests.Geometry`; métodos `public` e descritivos, marcados `[Fact]` ou `[Theory]` / `[InlineData]` quando adequado. Métodos auxiliares privados com tipos explícitos.
- Atribuir cada ID de cenário ao(s) método(s) correspondente(s), com comentário ou outro mecanismo documental simples de rastreabilidade. Um ID pode requerer diversos casos e variantes; **17 cenários não significa 17 execuções xUnit**.
- Usar `Assert.Equal`, `Assert.True`, `Assert.False`, `Assert.Throws<T>` e verificações explícitas de `ParamName`. Não verificar mensagens de exceção sensíveis à cultura ou à versão da plataforma.
- Não usar `var` nas declarações; preferir `DrawPoint2D point = new(3.0, 4.0);` e tipos explícitos também para valores auxiliares.
- Resultados `double` exatamente representáveis podem ser comparados com igualdade exata. Nos limites numéricos, usar critérios comprováveis (finitude, intervalo ou tolerância justificada), não uma precisão inventada.
- Evitar concorrência ou mudanças globais de cultura durante testes paralelos; se for necessário modificar `CultureInfo.CurrentCulture`, usar uma estratégia de isolamento e restaurar o valor em `finally`.
- O script global de validação e os relatórios de compilação/TRX serão preparados separadamente, antes de executar o conjunto no computador do utilizador.

## 3. Matriz de rastreabilidade e resultados esperados

| ID | Cenário e entradas | Resultado esperado | Forma recomendada |
|---|---|---|---|
| **P2D-001** | Construtor `(3,4)` | `X == 3.0`, `Y == 4.0` | `[Fact]` |
| **P2D-002** | `default(DrawPoint2D)` | `X == 0.0`, `Y == 0.0`, igual a `new(0,0)` | `[Fact]` |
| **P2D-003** | `NaN`, `+Infinity`, `-Infinity` em `x` e em `y`, com a outra coordenada válida | `ArgumentOutOfRangeException` e `ParamName == "x"` ou `"y"` consoante o parâmetro inválido | `[Theory]` ou factos parametrizados |
| **P2D-004** | `(0,0).DistanceTo((3,4))` | `5.0` | `[Fact]` |
| **P2D-005** | Distância de `(3,4)` a si próprio | `0.0` | `[Fact]` |
| **P2D-006** | Extremos representáveis: `(0,0)` a `(1e200,0)`; contraste com `(MaxValue,0)` a `(-MaxValue,0)` | Primeiro resultado finito, aproximadamente `1e200`; segundo `PositiveInfinity` porque a distância excede `double.MaxValue` | `[Fact]` com duas variantes |
| **P2D-007** | Distância quadrática `(0,0)` a `(3,4)`; `(0,0)` a `(1e200,0)` | `25.0`; no extremo `PositiveInfinity` devido ao quadrado, mesmo se a distância normal é finita | `[Fact]` |
| **P2D-008** | `(2,3).Translate(5,-1)` | Novo valor `(7,2)`; origem permanece `(2,3)` | `[Fact]` |
| **P2D-009** | `NaN`/infinidades em `deltaX`/`deltaY`; `new(MaxValue,0).Translate(MaxValue,0)` | `ArgumentOutOfRangeException` com `ParamName` correspondente; `OverflowException` no resultado não finito | `[Theory]` e `[Fact]` |
| **P2D-010** | Pontos iguais e distintos; `Equals(DrawPoint2D)`, `Equals(object?)`, `==`, `!=` | Igualdade reflexiva, simétrica e coerente entre os membros; comparação com `null` e objeto de outro tipo devolve `false` | `[Fact]` |
| **P2D-011** | Valores idênticos e `(0.0,-0.0)` vs `(-0.0,0.0)` | Pontos iguais têm o mesmo hash; não exigir hashes diferentes para pontos distintos | `[Fact]` |
| **P2D-012** | `AlmostEquals`: pontos iguais com tolerância `0`; `(1,2)` vs `(1.000001,2)` com tolerâncias `1e-5` e `0` | `true`, `true` e `false`, respetivamente; tolerância aplicada por coordenada | `[Fact]` |
| **P2D-013** | Tolerâncias `-1`, `NaN`, `+Infinity`, `-Infinity` | `ArgumentOutOfRangeException`, `ParamName == "absoluteTolerance"` | `[Theory]` |
| **P2D-014** | Desconstrução de `(4,6)` | `x == 4.0`, `y == 6.0` | `[Fact]` |
| **P2D-015** | `ToString()` para `(1.5,-2.25)` com cultura decimal por vírgula e por ponto | Sempre `"(1.5, -2.25)"`, usando formato invariante; restaurar cultura após o teste | `[Fact]` isolado |
| **P2D-016** | Compilar `DrawKit.Core` em `net10.0` e inspecionar dependências gráficas | Build bem-sucedido e ausência de referências WPF; evidência de build/projeto, **não** exclusivamente assert unitário | Validação de projeto |
| **P2D-017** | Exemplos da especificação, §6.1–6.6 | Compilação dos exemplos pertinentes e resultados comentados: construção, distância, translação, aproximação, coleção/desconstrução e exceções | Revisão + testes associados + validação de build |

## 4. Casos detalhados e decisões de precisão

### 4.1. Construção, valores por omissão e argumentos — P2D-001 a P2D-003

- Verificar valores lidos nas propriedades sem conversões nem arredondamentos adicionais para inteiros exatos representáveis.
- Confirmar que `default(DrawPoint2D)` é uma instância válida de valor `(0,0)`.
- Para **cada** coordenada, testar separadamente `double.NaN`, `double.PositiveInfinity` e `double.NegativeInfinity`. A outra coordenada deve ser finita para que o nome do parâmetro em erro seja inequívoco. Não exigir texto específico da exceção.

### 4.2. Distâncias e extremos — P2D-004 a P2D-007

- O caso pitagórico deve verificar `DistanceTo == 5.0` e `DistanceSquaredTo == 25.0`.
- Para pontos idênticos, `DistanceTo == 0.0`.
- Um deslocamento de `1e200` no eixo X tem distância representável apesar de o seu quadrado não ser; exigir `double.IsFinite(distance)` e precisão relativa compatível com `double`, por exemplo `Math.Abs(distance / 1e200 - 1.0) <= 1e-14`.
- Um deslocamento entre `double.MaxValue` e `-double.MaxValue` deve produzir distância `PositiveInfinity`. Não presumir que o algoritmo devolva um valor finito quando a resposta matemática excede a representação disponível.
- Para o caso extremo, `DistanceSquaredTo` pode ser infinito por overflow: este comportamento é explicitamente admitido pelo contrato.
- **Observação numérica:** diferenças de coordenadas calculadas em ponto flutuante podem já sofrer overflow; a expectativa é limitada aos casos definidos, sem impor uma propriedade universal para todos os pares finitos.

### 4.3. Translação, imutabilidade e erros — P2D-008 e P2D-009

- Comparar tanto o resultado quanto as coordenadas da instância original após a translação.
- Testar cada componente de deslocamento inválida separadamente, preservando uma componente válida.
- Testar `OverflowException` quando um deslocamento finito conduz a coordenada não finita.
- A estrutura é um tipo de valor imutável; não exigir identidade de referência para distinguir a nova instância.

### 4.4. Igualdade e hashes — P2D-010 e P2D-011

- Exercitar `Equals(DrawPoint2D)`, `Equals(object?)`, `==` e `!=` com valores iguais/diferentes; verificar reflexividade e simetria.
- Confirmar que o hash de pontos iguais é igual, nomeadamente para zeros com sinais diferentes.
- Não comparar valores absolutos de hash entre processos nem exigir unicidade para pontos distintos.

### 4.5. Tolerância — P2D-012 e P2D-013

- `AlmostEquals` utiliza tolerância **absoluta por coordenada**, não a distância euclidiana total.
- A tolerância zero reproduz igualdade das coordenadas finitas nos casos propostos.
- Tolerâncias negativas ou não finitas devem ser rejeitadas com `ArgumentOutOfRangeException` e `ParamName == "absoluteTolerance"`.
- Não pressupor transitividade da comparação aproximada.

### 4.6. Desconstrução e cultura — P2D-014 e P2D-015

- Confirmar o par devolvido por `Deconstruct(out double x, out double y)` e a sintaxe de desconstrução `(double x, double y) = point;`.
- `ToString()` usa `CultureInfo.InvariantCulture` e formato `G17`, de acordo com o contrato; nos valores escolhidos, verificar literalmente `"(1.5, -2.25)"`.
- Um teste que altere a cultura corrente deve restaurá-la em `finally`. Se o framework executar testes paralelamente, isolar adequadamente esta verificação; não deixar estado mutável global afetar outras verificações.

### 4.7. Compilação e exemplos — P2D-016 e P2D-017

Estes cenários são **critérios de aceitação integrados**, não simples métodos `[Fact]` suficientes por si só:

- **P2D-016:** a compilação efetiva de `DrawKit.Core.csproj` e da solução com .NET 10 deve ser comprovada por `Build.log` e pelo código de saída; verificar em paralelo que o projeto e as referências não introduzem dependências de WPF.
- **P2D-017:** os exemplos de `DrawPoint2D.md`, §6, devem ser confrontados com a API real. As operações relevantes são cobertas pelos testes unitários; a compilação dos exemplos, quando extraídos para um projeto executável, exige evidência própria. Comentários meramente conceptuais (por exemplo, futura API de desenho) não contam como código executável.
- Não assinalar P2D-016/017 como aprovados só porque os testes unitários passaram. A verificação documental/integrada será concretizada na fase de validação posterior.

## 5. Correspondência sugerida entre IDs e métodos

| ID | Método(s) descritivo(s) propostos |
|---|---|
| P2D-001 | `Constructor_WithFiniteCoordinates_StoresValues` |
| P2D-002 | `DefaultValue_IsValidOrigin` |
| P2D-003 | `Constructor_WithNonFiniteCoordinate_ThrowsWithCorrectParameter` |
| P2D-004 | `DistanceTo_ForThreeFourFiveTriangle_ReturnsFive` |
| P2D-005 | `DistanceTo_SamePoint_ReturnsZero` |
| P2D-006 | `DistanceTo_WithExtremeCoordinates_HandlesRepresentableAndOverflowResults` |
| P2D-007 | `DistanceSquaredTo_ForBasicAndExtremeValues_ReturnsExpectedResults` |
| P2D-008 | `Translate_WithValidDisplacement_ReturnsExpectedPointWithoutMutation` |
| P2D-009 | `Translate_WithInvalidDisplacementOrOverflow_ThrowsExpectedException` |
| P2D-010 | `EqualityMembers_WithEqualAndDifferentPoints_Agree` |
| P2D-011 | `GetHashCode_ForEqualPointsAndSignedZeros_IsEqual` |
| P2D-012 | `AlmostEquals_WithZeroAndPositiveTolerance_UsesComponentDifferences` |
| P2D-013 | `AlmostEquals_WithInvalidTolerance_ThrowsWithCorrectParameter` |
| P2D-014 | `Deconstruct_ReturnsCoordinates` |
| P2D-015 | `ToString_WithDifferentCultures_UsesInvariantFormatting` |
| P2D-016 | Evidência externa: compilação e inspeção do projeto |
| P2D-017 | Cobertura dos exemplos em testes e evidência de compilação independente |

Os nomes são propostas para a entrega de implementação. Agrupar variantes em `[Theory]` é permitido, desde que as falhas sejam identificáveis e a rastreabilidade documental não se perca.

## 6. Critérios de aceitação da implementação futura

1. A classe `DrawPoint2DTests` tem cobertura explícita dos cenários unitários **P2D-001 a P2D-015** e resultados esperados conformes a esta especificação.
2. Casos inválidos, extremos e de imutabilidade estão cobertos, sem confundir resultado finito com o quadrado finito da distância.
3. P2D-016 e P2D-017 permanecem identificados como verificações de compilação/integração documental, com evidências exigidas antes de os considerar aprovados.
4. Os testes utilizam apenas dependências declaradas no projeto de testes e a API pública de `DrawKit.Core`.
5. A revisão estática confirma que o código de teste preserva convenções C#, isolamento e determinismo.
6. A execução local posterior disponibiliza resultados TRX e relatórios de compilação, analisáveis em caso de falha.

## 7. Limitações, riscos e melhorias futuras

- A implementação atual de `AlmostEquals` calcula diferenças em `double`; em coordenadas extremamente afastadas, a subtração pode atingir infinito. Não acrescentar sem revisão contratual uma exigência de robustez adicional a este método.
- A implementação de `DistanceTo` usa escalamento, mas a subtração das coordenadas ocorre previamente; só se exigem garantias de limites coerentes com os exemplos testados.
- A documentação de produção foi criada antes do código e ainda contém referências ao estado “não implementado”; isto é uma **desatualização documental a corrigir separadamente**, não uma alteração a introduzir nesta entrega exclusivamente de testes.
- Repetir os cenários após futuras alterações aos contratos; testes adicionais (propriedades algébricas, fuzzing, desempenho, outras culturas) não estão abrangidos pela matriz inicial.

## 8. Milestones e sequência

- **M2, DrawKit.Core.Tests:** concluir a especificação individual `Geometry/Docs/DrawPoint2DTests.md` nesta entrega; a conclusão documental não representa execução dos testes.
- **M3, DrawKit.Core.Tests:** implementar `Geometry/DrawPoint2DTests.cs` numa entrega posterior, segundo os critérios desta especificação.
- **M4, DrawKit.Core.Tests:** proceder à revisão estática e preparação da validação local.
- **M5 global, DrawKit:** manter `In Progress` até estarem preparados os testes e o script previsto.
- **M6 global, DrawKit:** permanece `Not Started` até haver execução e avaliação das evidências no computador do utilizador.

**Pausa:** não criar ainda `DrawPoint2DTests.cs`; a entrega seguinte será dedicada à sua implementação, mantendo os registos cronológicos separados.
