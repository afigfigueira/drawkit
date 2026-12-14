# DrawKit — Processo de testes e validação local

## 1. Objetivo e alcance

Definir um processo reprodutível no qual a documentação, o código, os testes automatizados, os scripts e a interpretação das evidências são preparados no desenvolvimento da DrawKit, enquanto a compilação e a execução dos testes são realizadas no computador do utilizador (Visual Studio 2026 / .NET 10).

**Estado após a Entrega 15:** a primeira execução local referente à Entrega 14 foi recebida e analisada: compilação sem erros/avisos e 30/30 testes aprovados. O relatório está em `Docs/ValidationEvidence/2026-11-08-Delivery14.md`. A análise final de P2D-017 e do milestone M6 continua pendente. O launcher CMD `Scripts/RunValidation.bat` foi acrescentado na Entrega 15; a sua própria execução ainda não foi testada.

## 2. Origem, entregas e responsabilidades

- Ponto de partida oficial: `07-DrawKit.Core-04.zip`. A antiga Entrega 08 (`08-DrawKit.Core-05.zip`) não integra a sequência oficial.
- Entrega atual: `15-DrawKit-06.zip`, de âmbito global `DrawKit`; `09` a `13` criaram e documentaram o projeto e os testes, `14` acrescentou o script PowerShell, e `15` regista a primeira evidência local e acrescenta o launcher CMD.
- Cada entrega é uma fotografia cumulativa da solução, e mantém a sequência global e a sequência local do âmbito.
- O assistente define os contratos, prepara o projeto de testes, a sua documentação, os testes unitários, os scripts e as correções.
- O computador local compila e executa, produzindo resultados rastreáveis. O utilizador fornece o ZIP da solução com os relatórios. O assistente analisa-os antes de registar validações.

## 3. Histórico da infraestrutura de testes

| Entrega prevista | Âmbito | Objetivo | Evidência de aceitação prevista |
|---|---|---|---|
| `09-DrawKit.Core.Tests-01.zip` | DrawKit.Core.Tests | Criar projeto `net10.0` com framework de testes a selecionar, referência a `DrawKit.Core`, inclusão na solução e registos próprios | Projeto e registos presentes; configuração verificável por inspeção |
| `10-DrawKit.Core.Tests-02.zip` | DrawKit.Core.Tests | Documentar o namespace de testes `Geometry` em `Geometry/Docs/README.md` | Responsabilidades, padrões de organização e convenções descritos |
| `11-DrawKit.Core.Tests-03.zip` | DrawKit.Core.Tests | Especificar `DrawPoint2DTests.md`, mapeando P2D-001 a P2D-017 | Matriz cenário → teste → resultado esperado, casos limite e pré-condições |
| `12-DrawKit.Core.Tests-04.zip` | DrawKit.Core.Tests | Implementar `DrawPoint2DTests.cs` | Testes automatizados e documentação XML quando aplicável; nenhuma execução presumida |
| `13-DrawKit.Core.Tests-05.zip` | DrawKit.Core.Tests | Rever estaticamente os testes | Relatório de revisão estática; nenhuma execução |
| `14-DrawKit-05.zip` | DrawKit | Criar `Scripts/RunValidation.ps1` e documentar o procedimento de execução | Script de compilação e testes com captura de logs e códigos de saída; sem execução local |

As entregas indicadas foram preparadas documentalmente e o seu conteúdo não constitui evidência de compilação ou execução local.

## 4. Estrutura e relatórios previstos para execução local

```text
DrawKit/
├── src/DrawKit.Core/
├── tests/DrawKit.Core.Tests/
│   ├── DrawKit.Core.Tests.csproj
│   ├── Geometry/
│   │   ├── DrawPoint2DTests.cs
│   │   └── Docs/
│   │       ├── README.md
│   │       └── DrawPoint2DTests.md
│   ├── CHANGELOG.md
│   └── ArchitecturalMilestones.md
├── Scripts/RunValidation.bat
├── Scripts/RunValidation.ps1
└── TestReports/                 # Criada localmente na primeira execução
    └── YYYYMMDDTHHMMSSfffZ-XXXXXXXX/
        ├── Build.log
        ├── Build.binlog
        ├── Build.console.log
        ├── Tests.trx
        ├── Tests.console.log
        ├── DotnetInfo.txt
        └── ValidationSummary.md
```

## 5. Estratégia prevista para relatórios

O script `Scripts/RunValidation.ps1` foi criado para:

1. Ser executado a partir de qualquer diretório, resolvendo a raiz da solução relativamente à sua própria localização.
2. Registar data/hora, versão do SDK (`dotnet --info`), parâmetros usados e identificador da entrega validada.
3. Verificar pré-requisitos e criar `TestReports/`, sem eliminar evidências anteriores sem uma política explícita de retenção.
4. Compilar a solução (`dotnet build`) e guardar **`Build.log`** (texto) e **`Build.binlog`** (MSBuild binário).
5. Só executar os testes se a compilação terminar com código de saída zero; caso contrário, registar o bloqueio.
6. Executar os testes com logger **TRX**, produzindo **`Tests.trx`** e registando o código de saída do processo.
7. Produzir **`ValidationSummary.md`** com comandos, códigos de saída, totais de testes quando apuráveis e referências aos relatórios.
8. Devolver código de saída não-zero em caso de falha na compilação, nos testes ou na recolha essencial de resultados.

O script só devolve código de saída zero se o build e o comando de testes devolverem zero e se existir um TRX legível com pelo menos um teste aprovado e nenhum teste falhado. Isso **não representa aprovação arquitetural nem validação independente dos resultados**.

## 5.1. Instruções para Visual Studio 2026 / PowerShell

Executar na raiz da solução (ou de outro diretório, usando o caminho completo para o script):

```powershell
.\Scripts\RunValidation.ps1 -Configuration Debug -DeliveryId "14-DrawKit-05.zip"
```

Requisitos: .NET SDK 10, acesso às dependências NuGet do projeto de testes e PowerShell 5.1 ou mais recente. O script resolve a raiz da solução a partir da pasta onde reside, cria `TestReports/<identificador-único>/` sem apagar relatórios anteriores e guarda as evidências nessa pasta. O parâmetro `-ReportsDirectory` permite escolher outra raiz de relatórios; `-Configuration` aceita `Debug` ou `Release`. O identificador passado por `-DeliveryId` é informação fornecida pelo operador, **não é uma garantia de correspondência entre o ZIP e o código executado**.

Se a política de execução impedir o script, ajustar a política apenas no processo PowerShell utilizado, conforme as regras de segurança do computador. Não é necessário alterar permanentemente a política da máquina.

Depois da execução, verificar `ValidationSummary.md`, `Build.console.log` e `Tests.console.log`, além dos relatórios MSBuild/TRX. O resumo identifica os contadores `total`, `passed` e `failed` do TRX quando disponíveis, mas não substitui a sua análise. Um erro de compilação bloqueia deliberadamente os testes.

A primeira execução local do script PowerShell foi realizada para a Entrega 14. Os resultados efetivos estão documentados em [2026-12-02-Delivery14.md](ValidationEvidence/2026-12-02-Delivery14.md). A validação do launcher BAT da Entrega 15 permanece por executar.

## 6. Recolha e análise de evidências

O utilizador deverá devolver um ZIP contendo a solução que foi efetivamente executada e os relatórios relevantes (`Build.log`, `Tests.trx`, `ValidationSummary.md`; `Build.binlog` quando necessário ao diagnóstico). Não é necessário incluir `bin/` e `obj/`. O ficheiro `.binlog` pode incluir caminhos, parâmetros, configurações ou outros dados sensíveis: verificar o conteúdo antes da partilha.

Os ficheiros `.trx` são evidência dos testes **executados**, não substituem testes que ainda não foram implementados. Falhas de compilação impedem concluir uma validação funcional. A análise dos resultados pode originar entregas de correção com registos específicos. Concluir milestones de validação requer evidência consistente de que todos os respetivos critérios foram cumpridos.

## 7. Estados e rastreabilidade

- `O` — trabalho não iniciado; datas de início e conclusão em branco.
- `S` — trabalho iniciado, mas critérios de aceitação ainda não integralmente satisfeitos.
- `C` — critérios de aceitação do registo concluídos, com datas e evidências correspondentes.

Criar testes ou produzir um script não demonstra aprovação de compilação ou validação funcional. O milestone M3 de `DrawKit.Core` permanece `In Progress` até existirem resultados suficientes para os critérios de compilação e P2D-001–P2D-017.

Os eventos do `CHANGELOG.md` mantêm um único ficheiro principal por entrada. É permitida a associação `; ArchitecturalMilestones.md` quando o evento também modifica o respetivo registo de milestones. A documentação e os registos serão mantidos em ordem inversa.

## 8. Critérios para iniciar a validação

A validação local só é solicitada após a criação, documentação, implementação e revisão estática do projeto de testes e do script de execução. Os resultados do computador local são analisados posteriormente; não se criam eventos `Validated` antecipadamente.

## 9. Execução a partir de CMD ou terminal do Visual Studio

A partir da raiz da solução, executar numa única linha:

```cmd
Scripts\RunValidation.bat 15-DrawKit-06.zip
```

Opcionalmente, indicar a configuração no segundo argumento:

```cmd
Scripts\RunValidation.bat 15-DrawKit-06.zip Release
```

O `RunValidation.bat` localiza o script PowerShell por `%~dp0` (pasta do próprio BAT), pelo que não depende do diretório corrente. O primeiro argumento é `DeliveryId`; se omitido, o resumo regista `Nao indicado`. A configuração é `Debug` por omissão ou `Release`. O BAT chama `powershell.exe -NoProfile -ExecutionPolicy Bypass -File`, sem modificar permanentemente a política de execução do sistema, e **propaga o código de saída** do PowerShell. A primeira execução deste BAT ainda não tem evidência local; até lá, apenas a sua estrutura foi inspecionada.

## 10. Primeira evidência recebida

O ZIP `14-DrawKit-05-RunValidation-Out.zip` contém relatórios reais da execução da Entrega 14. A compilação terminou com 0 erros e 0 avisos, o TRX inclui 30 testes executados e aprovados, e ambos os processos terminaram com código `0`. A avaliação completa está em [2026-12-02-Delivery14.md](ValidationEvidence/2026-12-02-Delivery14.md). A validação de exemplos P2D-017 e o fecho de M6 continuam sujeitos à comprovação dos critérios correspondentes.

## 11. Segunda evidência e conclusão da validação global

A execução local da Entrega 19 foi recebida e analisada: .NET SDK 10.0.402, compilação Debug com zero erros e avisos, e 37 testes aprovados de 37 executados, incluindo os sete `DrawPoint2DExamplesTests` (P2D-017). O resultado global do script foi `0`. O milestone global M6 está concluído com base nas evidências descritas em [2026-12-08-Delivery19.md](ValidationEvidence/2026-12-08-Delivery19.md).

Os testes de exemplos verificam operações reproduzidas, não compilam diretamente os excertos Markdown como programas autónomos; o exemplo conceptual de desenho não verifica renderização. A conclusão do milestone próprio de `DrawKit.Core` exige uma entrega subsequente desse âmbito.

## 12. Terceira evidência — DrawVector2D

A execução local da Entrega 29 foi analisada: SDK .NET 10.0.403, compilação Debug com zero erros e avisos, 70/70 testes aprovados, incluindo os seis `DrawVector2DExamplesTests`, e código de saída global `0`. Evidência em [2026-12-09-Delivery29.md](ValidationEvidence/2026-12-09-Delivery29.md).

Esta evidência permite concluir o milestone global M7 da análise de resultados de `DrawVector2D`. Os testes de exemplos reproduzem as operações documentadas, **sem compilação literal dos blocos Markdown**. A atualização do milestone local M5 de `DrawKit.Core` será efetuada numa entrega própria desse projeto.

## 13. Quarta evidência — Integração DrawPoint2D/DrawVector2D

A execução local da Entrega 36 foi recebida e analisada: SDK .NET 10.0.403, compilação Debug sem erros ou avisos, **81/81 testes aprovados**, dos quais **11/11 da integração PVI**, com código de saída global `0`. Os detalhes, a rastreabilidade de PVI-001–PVI-008 e a inspeção de ausência de dependências gráficas no núcleo estão documentados em [2026-12-14-Delivery36.md](ValidationEvidence/2026-12-14-Delivery36.md).

A contagem anterior de 12 execuções PVI era uma previsão incorreta: são seis `[Fact]` e cinco casos parametrizados `[InlineData]` em dois `[Theory]`, perfazendo 11. Esta evidência conclui **M8 global**. O milestone M7 próprio de `DrawKit.Core` permanece por fechar numa entrega separada desse âmbito.
