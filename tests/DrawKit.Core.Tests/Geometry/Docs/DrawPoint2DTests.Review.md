# DrawPoint2DTests — Revisão estática e preparação para validação local

**Data:** 2026-11-08  
**Entrega:** `13-DrawKit.Core.Tests-05.zip`  
**Base:** `12-DrawKit.Core.Tests-04.zip`  
**Estado:** revisão estática efetuada; compilação, restauro NuGet e execução **não realizados**.

## 1. Âmbito e evidências

Analisados por inspeção: `Geometry/DrawPoint2DTests.cs`, `Geometry/Docs/DrawPoint2DTests.md`, `DrawKit.Core.Tests.csproj`, `src/DrawKit.Core/Geometry/DrawPoint2D.cs` e respetivas dependências diretas. Não foi modificado código de produção ou de testes nesta entrega.

O projeto de testes declara `net10.0`, `Microsoft.NET.Test.Sdk` 17.14.1, `xunit` 2.9.3, `xunit.runner.visualstudio` 3.1.5 e referência a `DrawKit.Core`. As versões são as **declaradas**, não foram restauradas nem verificadas através de compilação.

## 2. Matriz de revisão

| Cenário | Verificação estática | Resultado |
|---|---|---|
| P2D-001–003 | Construtor, `default`, seis entradas não finitas e `ParamName` | Cobertura identificada |
| P2D-004–007 | Distâncias, triângulo 3-4-5, quadrado, `1e200`, overflow | Cobertura identificada |
| P2D-008–009 | Translação, imutabilidade, seis deslocamentos inválidos e overflow | Cobertura identificada |
| P2D-010–011 | Igualdade, operadores, objetos de outro tipo, hashes e zeros assinados | Cobertura identificada |
| P2D-012–013 | Tolerância absoluta por coordenada e quatro tolerâncias inválidas | Cobertura identificada |
| P2D-014–015 | Desconstrução, formatação invariante, reposição de cultura em `finally` | Cobertura identificada |
| P2D-016 | Compilação real, referências e ausência de WPF | **Pendente de evidências de build** |
| P2D-017 | Compilação dos exemplos da documentação de produção | **Pendente de evidência independente** |

### 2.1. Correspondência com o contrato

- `DrawPoint2D` implementa os membros exercitados pelos testes: construtor, `X`, `Y`, `DistanceTo`, `DistanceSquaredTo`, `Translate`, `AlmostEquals`, `Deconstruct`, igualdade, hash e `ToString()`.
- Testes de `DistanceTo` admitem infinito quando a distância matemática excede `double`, mas exigem resultado finito para `1e200`.
- Exceções esperadas e respetivos `ParamName` estão alinhados por inspeção com o código de produção.
- O teste de cultura restaura `CultureInfo.CurrentCulture` no bloco `finally` e a coleção xUnit tem `DisableParallelization = true`. A eficácia do isolamento só poderá ser comprovada executando o runner.
- A comparação aproximada usa diferenças de coordenadas e a igualdade com tolerância zero é avaliada sem alterar o contrato original.

## 3. Verificações estruturais

- Tipos locais declarados explicitamente (`DrawPoint2D point = new(...)`, `double distance = ...`); não foi encontrado `var`.
- Os testes são independentes de ficheiros, rede, relógio, UI e dados externos.
- Há 12 métodos `[Fact]` e 4 `[Theory]`; as teorias parametrizam casos adicionais. Esta contagem representa métodos de teste, **não** resultados de execução.
- A classe `DrawPoint2DTests` é pública e contém atributos xUnit esperados; a compatibilidade com os pacotes continua a exigir restauro/compilação reais.
- `DrawPoint2D.cs` e `DrawPoint2DTests.cs` mantêm-se inalterados relativamente à Entrega 12.

## 4. Riscos e pendências identificados

1. **Sem SDK neste ambiente de trabalho:** não há confirmação por compilador dos atributos xUnit, das APIs ou da restauração das versões NuGet declaradas.
2. **Resultados ainda não observados:** nenhuma asserção foi executada; não atribuir estado `Validated` aos cenários P2D-001 a P2D-015.
3. **P2D-016:** exige `dotnet build`/MSBuild real e inspeção das dependências do projeto; um build bem-sucedido não substitui a inspeção de dependências.
4. **P2D-017:** exige verificar os exemplos concretos da documentação e obter evidência de compilação dos que são executáveis. A execução dos testes unitários por si só não o conclui.
5. **Documentação de produção:** `src/DrawKit.Core/Geometry/Docs/DrawPoint2D.md` contém uma indicação de estado anterior à implementação; correção editorial a tratar num âmbito próprio, sem alterar retroativamente a Entrega 07.
6. **Segurança dos relatórios:** ficheiros `.binlog` podem conter caminhos absolutos e dados do ambiente de desenvolvimento; rever antes da partilha.

Nenhum destes pontos constitui uma falha de teste confirmada: são condições de validação e melhorias documentais pendentes.

## 5. Preparação da execução local

O processo previsto em `Docs/ValidationWorkflow.md` (raiz da solução) produzirá `TestReports/Build.log`, `Build.binlog`, `Tests.trx` e `ValidationSummary.md` através do futuro `Scripts/RunValidation.ps1`.

**Critérios mínimos antes da validação:**

1. Dispor de .NET SDK 10 e acesso às dependências NuGet declaradas.
2. Executar compilação da solução e guardar códigos de saída e logs.
3. Executar os testes de `DrawKit.Core.Tests` e preservar o TRX.
4. Verificar especificamente P2D-016 e P2D-017, com evidências para além da contagem de testes xUnit.
5. Devolver os relatórios para análise; atualizar os milestones de validação apenas mediante resultados observados.

**Próxima entrega proposta:** `14-DrawKit-05.zip` — criação e documentação do script global de validação. Nenhum script ou relatório de execução é criado nesta Entrega 13.

## 6. Conclusão da revisão

A inspeção estática do ficheiro de testes encontra cobertura identificável para P2D-001 a P2D-015 e não revelou uma incompatibilidade inequívoca com o contrato de produção. **Isto não equivale a comprovar compilação ou aprovação dos testes.** O milestone local M4 fica concluído estritamente pelo seu âmbito de revisão estática e preparação documental; o milestone global M5 permanece em curso e M6 não foi iniciado.
