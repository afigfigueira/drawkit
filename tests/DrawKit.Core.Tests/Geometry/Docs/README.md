# Geometry — Arquitetura dos testes de DrawKit.Core

| Campo | Valor |
|---|---|
| Solução | `DrawKit` |
| Projeto | `DrawKit.Core.Tests` |
| Namespace de testes | `DrawKit.Core.Tests.Geometry` |
| Namespace de produção em observação | `DrawKit.Core.Geometry` |
| Documento | `tests/DrawKit.Core.Tests/Geometry/Docs/README.md` |
| Entrega de criação | `10-DrawKit.Core.Tests-02.zip` |
| Estado | Documentação arquitetural criada; testes ainda não especificados individualmente nem implementados |

## 1. Objetivo

Estabelecer o âmbito, a organização, as convenções e os critérios de aceitação dos testes automatizados dos tipos geométricos da biblioteca `DrawKit.Core`. Este namespace de testes confirma comportamentos publicamente observáveis definidos pelas especificações de produção; não introduz regras geométricas independentes dessas especificações.

A presente entrega contém **somente esta documentação** e a atualização dos registos. Não foram executados restauro NuGet, compilação ou testes.

## 2. Responsabilidades

- Verificar os contratos públicos de construção, propriedades, operações geométricas, igualdade e representação textual.
- Verificar pré-condições, exceções, invariantes e comportamentos com valores-limite.
- Exercitar casos usuais, casos degenerados e casos numericamente extremos, quando previstos pelo contrato individual.
- Manter identificação estável dos cenários de aceitação e rastreabilidade entre especificação e código de teste.
- Produzir resultados executáveis pelo sistema de testes .NET, recolhidos mais tarde pelo processo de validação local.
- Detetar regressões de comportamento sem depender de backend de desenho, de janelas ou de estado gráfico global.

## 3. Limites e exclusões

- Este namespace **não** testa WPF, renderização, píxeis, eventos de interface, interação com dispositivos nem integração de backends.
- Não testa implementações privadas por reflexão nem estabelece obrigações que não constem do contrato público.
- Não substitui testes de integração, desempenho, concorrência ou plataforma, caso estes venham a revelar-se necessários.
- A configuração atual usa `net10.0`, xUnit, `Microsoft.NET.Test.Sdk` e o adaptador xUnit do Visual Studio; a sua funcionalidade permanece por validar no ambiente local.
- Testes não podem ser classificados como aprovados apenas por terem sido escritos ou revistos estaticamente.

## 4. Dependências e isolamento

O projeto `tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj` referencia diretamente `src/DrawKit.Core/DrawKit.Core.csproj`. A dependência é unidirecional: a biblioteca de produção não referencia o projeto de testes.

O código de teste deve utilizar a API pública de `DrawKit.Core.Geometry`; dependências e configurações do framework de testes pertencem apenas ao projeto de testes. Não introduzir dependências de apresentação (`PresentationFramework`, WPF, Windows Forms) neste namespace.

Cada caso deve ser determinístico e independente da ordem de execução, de ficheiros externos, de acesso à rede, do relógio do sistema e do estado partilhado. Quando forem necessários dados repetidos, empregar mecanismos de parametrização do xUnit sem obscurecer a identidade dos cenários.

## 5. Estrutura e convenções de nomes

```text
DrawKit/
├── src/DrawKit.Core/Geometry/
│   ├── DrawPoint2D.cs
│   └── Docs/DrawPoint2D.md
└── tests/DrawKit.Core.Tests/
    ├── DrawKit.Core.Tests.csproj
    ├── CHANGELOG.md
    ├── ArchitecturalMilestones.md
    └── Geometry/
        ├── DrawPoint2DTests.cs               # previsto, não criado
        └── Docs/
            ├── README.md                     # criado nesta entrega
            └── DrawPoint2DTests.md           # previsto, não criado
```

A classe de teste para cada tipo deve usar o padrão `<Tipo>Tests`, no namespace `DrawKit.Core.Tests.Geometry`. O documento de especificação individual usa o mesmo nome (`Docs/<Tipo>Tests.md`) e é criado numa entrega anterior à implementação da classe.

Os métodos de teste devem ter nomes descritivos que evidenciem **ação, condição e resultado esperado**, por exemplo `Constructor_WithNonFiniteX_ThrowsArgumentOutOfRangeException`. Identificadores como `P2D-001` são usados na matriz documental de rastreabilidade, não exigem nomes C# inválidos nem substituem descrições significativas.

## 6. Estratégia de teste

### 6.1. Classes de cenários

| Grupo | Objetivo | Observações |
|---|---|---|
| Construção e propriedades | Verificar valores aceites, imutabilidade observável e `default` | Distinguir construção explícita de valor por omissão |
| Entradas inválidas | Confirmar validação dos argumentos e tipos de exceção | Incluir `NaN` e infinidades quando relevante |
| Operações geométricas | Verificar distância, quadrado da distância e translação | Usar resultados matematicamente fundamentados |
| Precisão e limites | Cobrir overflow representável, casos extremos e tolerâncias | Evitar expectativas irrealistas de igualdade aproximada |
| Igualdade e hashing | Exercitar `Equals`, operadores e consistência do hash | Objetos iguais têm hash igual; não se exige unicidade |
| Conversão e decomposição | Confirmar `Deconstruct()` e `ToString()` | Formatação invariável quando exigida pelo contrato |
| Ausência de efeitos colaterais | Confirmar preservação dos valores após operações | Sem estado gráfico global |

### 6.2. Critérios para expectativas

A fonte normativa inicial é `src/DrawKit.Core/Geometry/Docs/DrawPoint2D.md`, confrontada com a API implementada em `src/DrawKit.Core/Geometry/DrawPoint2D.cs`. Havendo divergência entre contrato e código, documentar a divergência e decidir a correção antes de alterar silenciosamente o resultado esperado.

- Para resultados `double`, usar igualdade exata quando o contrato e o cálculo a justificarem; caso contrário, justificar matematicamente uma tolerância explícita e finita.
- Testar exceções pelo seu tipo e, quando contratualmente relevante, pelo nome do argumento; não depender de mensagens localizadas.
- Repetir os testes com culturas diferentes apenas se a independência da cultura integrar o contrato; restaurar qualquer estado de cultura alterado durante a execução.
- Evitar valores aleatórios sem semente controlada e expectativas baseadas no próprio método em teste.
- Para distâncias que excedam `double.MaxValue`, admitir `double.PositiveInfinity` quando assim estipulado; para distância quadrática, considerar overflow mesmo quando a distância não sofre overflow.
- Considerar a aritmética IEEE 754 e a representação de `+0.0` e `-0.0` nos cenários de igualdade e hash.

## 7. Cobertura inicial planeada

O primeiro conjunto de testes será dedicado a `DrawPoint2D` e aos cenários **P2D-001 a P2D-017**, já previstos na documentação de produção. A correspondência exata entre cada ID, pré-condições, dados, resultado esperado e método xUnit será definida no documento **`Geometry/Docs/DrawPoint2DTests.md`**, na próxima entrega.

Não considerar estes 17 cenários implementados nem executados nesta etapa. Se a análise da especificação revelar lacunas ou cenários adicionais, registá-los formalmente antes de os codificar.

## 8. Regras de implementação C# e xUnit

- Seguir `Docs/CodingConventions.md`, incluindo tipos explícitos nas variáveis e utilização de `new(...)` quando o tipo estiver determinado pelo contexto. Não utilizar `var` por conveniência.
- Utilizar `[Fact]` para casos independentes e `[Theory]` com dados explícitos quando a parametrização acrescentar clareza.
- Manter cada teste pequeno, com preparação, operação e verificações discerníveis; partilhar helpers apenas quando reduzirem duplicação sem esconder o contrato.
- Não capturar exceções genéricas para converter indiscriminadamente falhas em sucessos.
- Não usar dependências externas ou infraestrutura gráfica para testar valores geométricos.
- Preservar a legibilidade das mensagens de falha, para posterior análise do ficheiro TRX.
- Documentar APIs públicas de suporte quando forem introduzidas; evitar visibilidade pública desnecessária no código de teste.

## 9. Sequência documental e milestones

| Etapa | Entregável | Situação após esta entrega |
|---|---|---|
| Fundação do projeto | `DrawKit.Core.Tests.csproj` e registos próprios | Concluída na Entrega 09 |
| Arquitetura de Geometry | `Geometry/Docs/README.md` | Criada na Entrega 10 |
| Especificação individual | `Geometry/Docs/DrawPoint2DTests.md` | Pendente |
| Implementação | `Geometry/DrawPoint2DTests.cs` | Pendente |
| Revisão estática | Relatório de revisão do código de teste | Pendente |
| Validação local | Build e testes com relatórios | Pendente |

A conclusão desta documentação atualiza a tarefa correspondente no **M2 de `DrawKit.Core.Tests`** e no **M5 global**, mantendo ambos os milestones em `In Progress` até serem satisfeitos os respetivos critérios restantes.

## 10. Critérios de aceitação deste documento

1. Identifica responsabilidades, exclusões e dependências do namespace de testes.
2. Define organização de ficheiros, convenções de nome e rastreabilidade dos cenários.
3. Descreve estratégias de verificação de resultados, exceções e limites numéricos.
4. Distingue documentação, implementação, revisão e execução real.
5. Preserva as convenções gerais de desenvolvimento e de registo de eventos.
6. Não antecipa `DrawPoint2DTests.cs` nem qualquer resultado TRX ou de compilação.

## 11. Evolução prevista

Após a validação de `DrawPoint2D`, o mesmo padrão poderá ser aplicado a novos objetos de `Geometry`, mediante especificação individual e entregas próprias. A evolução para testes de integração, renderização ou plataformas dependerá dos futuros projetos e contratos, sem ampliar retroativamente o âmbito desta documentação.

## 12. Referências

- `src/DrawKit.Core/Geometry/Docs/README.md` — arquitetura do namespace de produção.
- `src/DrawKit.Core/Geometry/Docs/DrawPoint2D.md` — contrato individual de produção.
- `tests/DrawKit.Core.Tests/ArchitecturalMilestones.md` — planeamento local dos testes.
- `Docs/CodingConventions.md` — convenções de implementação.
- `Docs/DeliveryAndRecords.md` — regras de entrega e registo.
- `Docs/ValidationWorkflow.md` — processo posterior de execução e análise das evidências.
