# DrawPoint2D — Especificação de conformidade dos exemplos (P2D-017)

**Estado:** especificação documental criada; testes ainda não implementados nem executados.  
**Data:** 2026-12-02.  
**Namespace de testes:** `DrawKit.Core.Tests.Geometry`.  
**Fontes normativas:** `src/DrawKit.Core/Geometry/Docs/DrawPoint2D.md`, §6.1–6.7; `tests/DrawKit.Core.Tests/Geometry/Docs/DrawPoint2DTests.md`, P2D-017.  
**Revisão prévia:** `Docs/ValidationEvidence/2026-12-02-P2D-017-ExamplesReview.md`.

## 1. Propósito e âmbito

Especificar verificações **executáveis e rastreáveis** dos exemplos da secção 6 de `DrawPoint2D.md`, sem reproduzir as responsabilidades dos testes unitários P2D-001 a P2D-015. A verificação deve provar que os excertos utilizáveis são compatíveis com a API pública de `DrawPoint2D` e produzem as saídas/documentação esperadas.

Cada exemplo será representado por um método de teste isolado, associado a `EX-P2D-6.1` até `EX-P2D-6.7`. O critério agregado **P2D-017** não ficará concluído apenas pela criação dos métodos: requer compilação e execução locais e evidência TRX analisada.

## 2. Estratégia de implementação prevista

- Criar, **numa entrega posterior**, `tests/DrawKit.Core.Tests/Geometry/DrawPoint2DExamplesTests.cs`, em xUnit, com um método `[Fact]` por exemplo (sete métodos no total), preservando os identificadores nos nomes e/ou na documentação do teste.
- Reproduzir dentro do método a sequência de operações do excerto com tipos explícitos à esquerda e `new(...)` quando aplicável. Importar explicitamente `System`, `System.Collections.Generic` e `DrawKit.Core.Geometry` conforme necessário.
- Capturar a saída através de `StringWriter` e `Console.SetOut` **apenas com isolamento adequado**, restaurando `Console.Out` em `finally`; preferir, quando possível, construir o texto esperado com as operações equivalentes, sem mutar a saída global. Se a captura real do `Console.WriteLine` for usada, desativar a paralelização dos testes da coleção relevante.
- Verificar saídas exatas com quebras de linha normalizadas (`\r\n` → `\n`) ou linhas individuais, sem dependência da cultura do sistema. Em `ToString()`, respeitar o formato invariável `G17`.
- Para P2D-017, exigir evidência de **compilação dos excertos efetivamente incluídos nos testes** e sua execução; a simples chamada equivalente a partir de testes já existentes não basta para declarar os exemplos demonstrados.
- O exemplo 6.7 inclui uma chamada **comentada** à futura API de desenho: testar apenas a criação de `center` e `radius`; não inventar `drawing.Circle`, nem afirmar integração gráfica.
- Não modificar `DrawPoint2D.cs` nem a documentação de produção nesta etapa de especificação.

## 3. Matriz de casos e resultados esperados

| ID | Exemplo de origem | Operações a reproduzir | Saídas/asserções esperadas |
|---|---|---|---|
| EX-P2D-6.1 | 6.1 — Construção e consulta | `new(10.0,20.0)`, `X`, `Y`, comparação de origem com `default` | Linhas `10`, `20`, `True` |
| EX-P2D-6.2 | 6.2 — Distância entre pontos | Origem, ponto `(3,4)`, `DistanceTo`, `DistanceSquaredTo` | Linhas `5`, `25` |
| EX-P2D-6.3 | 6.3 — Deslocamento sem mutação | `(2,3)`, `Translate(5,-1)`, `ToString()` do original e resultado | Linhas `(2, 3)`, `(7, 2)`; original intacto |
| EX-P2D-6.4 | 6.4 — Igualdade exata e aproximada | `(1,2)` vs `(1.000001,2)`; `==`, `AlmostEquals(...,0.00001)` | Linhas `False`, `True` |
| EX-P2D-6.5 | 6.5 — Desconstrução e coleções | Desconstruir `(4,6)`, adicionar a `HashSet<DrawPoint2D>`, consultar `new(x,y)` | Linha `True`; valores `x=4`, `y=6` |
| EX-P2D-6.6 | 6.6 — Tratamento de erros | Construtor `double.NaN`; translação de `double.MaxValue` por `double.MaxValue` | Linhas `x`, `O deslocamento excede o intervalo de double.`; tipos de exceção correspondentes |
| EX-P2D-6.7 | 6.7 — Conceito de desenho 2D | Criar `center = (0.5,0.5)` e `radius = 0.25` | Construção sem exceção, coordenadas e raio corretos; nenhum teste de desenho/renderização |

As strings de saída correspondem aos comentários dos exemplos originais. `Console.WriteLine(double)` deverá ser verificado sob cultura controlada/invariável para não depender de definições regionais; os exemplos com números inteiros exibidos a partir de `double` são estáveis neste contexto.

## 4. Critérios de aceitação do ficheiro de testes (entrega futura)

1. Sete verificações identificáveis para EX-P2D-6.1–6.7, cada uma cobrindo o excerto documental indicado, incluindo o tratamento dos caminhos de exceção.
2. Nenhuma dependência de WPF, classes gráficas futuras ou APIs inventadas.
3. Convenções DrawKit cumpridas: tipos explícitos, `new(...)`, mensagens e asserts determinísticos.
4. Sem fugas de `Console.Out`, de cultura ou de qualquer outro estado global entre testes; paralelismo adequadamente tratado.
5. Identificação de P2D-017 na documentação dos testes e nos resultados da execução; não confundir a quantidade de testes com a quantidade de cenários normativos.
6. Revisão estática documentada antes da validação local; testes não considerados aprovados sem relatório TRX.

## 5. Critérios de aceitação de P2D-017 (validação posterior)

- Compilação da solução e dos testes bem-sucedida, demonstrada por `Build.log` e exit code 0.
- Os sete testes de exemplos executados e aprovados, identificáveis em `Tests.trx` e no resumo de validação, sem falhas ou exclusões desses sete testes.
- Revisão da correspondência entre a matriz desta especificação, o ficheiro C# e os resultados recebidos.
- O exemplo 6.7 é aceito **somente quanto à parte executável**; a integração com uma API gráfica é expressamente fora de âmbito.
- A execução do BAT (`Scripts/RunValidation.bat`) poderá ser evidenciada na nova execução local, mas a verificação do launcher é independente dos resultados funcionais de P2D-017.

## 6. Riscos, limitações e sequência

- Os exemplos são fragmentos e não unidades de compilação autónomas; o projeto de testes funcionará como contexto de compilação com as dependências adequadas. Caso se exija futuramente compilação separada de programas completos, essa exigência terá milestone próprio.
- Capturar a saída real de `Console` introduz estado global, pelo que os testes devem impedir interferências em execução paralela.
- A documentação `DrawPoint2D.md` ainda contém referências históricas a um tipo não implementado. A correção pertence a entrega separada de `DrawKit.Core`.
- Esta entrega contém **apenas a presente especificação**. O próximo passo é implementar `DrawPoint2DExamplesTests.cs` numa entrega distinta; só depois executar os testes no computador local e atualizar as evidências.

**Estado de P2D-017 após esta entrega: pendente (especificação concluída; implementação e execução por realizar).**
