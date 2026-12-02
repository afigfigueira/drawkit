# DrawKit — Revisão de conformidade dos exemplos de DrawPoint2D (P2D-017)

**Data da revisão:** 2026-12-02.  
**Base documental:** `src/DrawKit.Core/Geometry/Docs/DrawPoint2D.md`, secção 6 (Entrega 15).  
**Base de implementação:** `src/DrawKit.Core/Geometry/DrawPoint2D.cs` (código implementado na Entrega 07).  
**Evidência de execução existente:** `Docs/ValidationEvidence/2026-12-02-Delivery14.md` (build aprovado, 30/30 testes xUnit aprovados no computador do utilizador).  
**Método desta revisão:** confronto estático entre excertos documentais, assinaturas e semântica da implementação. **Nenhum exemplo foi compilado ou executado autonomamente nesta revisão.**

## 1. Matriz de avaliação dos exemplos

| Exemplo | Elementos verificados por inspeção | Avaliação estática | Evidência individual de compilação/execução |
|---|---|---|---|
| 6.1 — Construção e consulta | `DrawPoint2D(double,double)`, `X`, `Y`, `default`, `==`; saídas 10, 20 e True | Coerente | Pendente |
| 6.2 — Distância | `DistanceTo` e `DistanceSquaredTo` com triângulo 3-4-5; saídas 5 e 25 | Coerente | Pendente |
| 6.3 — Deslocamento | `Translate(5,-1)`, imutabilidade; saídas `(2, 3)` e `(7, 2)` pelo `ToString()` | Coerente | Pendente |
| 6.4 — Igualdade | `==` exato e `AlmostEquals` com tolerância `0.00001`; False e True | Coerente | Pendente |
| 6.5 — Desconstrução e conjunto | `Deconstruct`, `HashSet<DrawPoint2D>`, `Equals` e `GetHashCode`; True | Coerente | Pendente |
| 6.6 — Tratamento de erros | Exceção `ArgumentOutOfRangeException` com `ParamName=x`; translação com overflow e `OverflowException` | Coerente | Pendente |
| 6.7 — Exemplo conceptual de desenho | Construção de ponto e valor de raio; a chamada `drawing.Circle` está comentada e não representa uma API implementada | Coerente enquanto exemplo conceptual; não prova integração gráfica | Pendente para os trechos efetivamente executáveis; a chamada conceptual não deve ser executada |

## 2. Condições para transformar os excertos em verificações compiláveis

Os excertos 6.1–6.7 são **fragmentos de código**, não unidades de compilação autónomas. Para verificação independente devem ser colocados num programa de ensaio ou numa infraestrutura de testes com os `using` necessários (`System`, `System.Collections.Generic`, `DrawKit.Core.Geometry`) e referências adequadas ao projeto `DrawKit.Core`. A configuração do projeto de ensaio deve ser explícita, não presumida a partir das definições do projeto xUnit.

O exemplo 6.7 contém apenas uma chamada conceptual comentada à futura API de desenho, pelo que **não** se deve interpretar como integração com um motor gráfico já implementado. A comparação das mensagens de saída deve considerar o formato invariável `G17` definido para `ToString()`.

## 3. Evidências e limites

1. A Entrega 14 foi compilada no computador local com 0 erros, 0 avisos e 30 testes xUnit aprovados. Essa evidência satisfaz a parte de compilação de **P2D-016**, mas não equivale à execução independente dos excertos da secção 6.
2. A inspeção atual não encontrou discrepâncias nos resultados esperados para os exemplos 6.1–6.6. O exemplo 6.7 é explicitamente conceptual.
3. **P2D-017 permanece pendente** até existir uma verificação compilável e executada dos exemplos utilizáveis, com resultados recolhidos e analisados.
4. A documentação original continua a afirmar que `DrawPoint2D` não está implementado; trata-se de uma desatualização documental que requer atualização numa entrega separada do âmbito `DrawKit.Core`. A revisão atual não altera esse ficheiro.
5. A execução de `Scripts/RunValidation.bat` ainda não foi evidenciada; o sucesso anterior diz respeito ao script PowerShell.

## 4. Passos para conclusão

- Preparar uma especificação de testes de conformidade dos exemplos documentais (um caso verificável por exemplo, distinguindo o conceptual).
- Implementar os verificadores em `DrawKit.Core.Tests` numa entrega própria, sem alterar o código de produção.
- Executar o script de validação no computador do utilizador, recolher novo `Tests.trx` e relatórios, e confrontar resultados com as expectativas.
- Só após evidência suficiente concluir P2D-017, o milestone global M6 e, se todos os critérios locais estiverem satisfeitos, M3 de `DrawKit.Core`.

**Conclusão desta entrega:** revisão estática de P2D-017 concluída; **validação funcional P2D-017 não concluída**.
