# DrawKit — Processo de testes e validação local

## 1. Objetivo e alcance

Definir um processo reprodutível no qual a documentação, o código, os testes automatizados, os scripts e a interpretação das evidências são preparados no desenvolvimento da DrawKit, enquanto a compilação e a execução dos testes são realizadas no computador do utilizador (Visual Studio 2026 / .NET 10).

**Situação desta entrega:** documento de planeamento. **Não foram criados** o projeto de testes, os testes automatizados, o script de execução ou relatórios de validação. Não houve compilação nem execução de testes.

## 2. Origem, entregas e responsabilidades

- Ponto de partida oficial: `07-DrawKit.Core-04.zip`. A antiga Entrega 08 (`08-DrawKit.Core-05.zip`) não integra a sequência oficial.
- Entrega atual: `08-DrawKit-04.zip`, de âmbito global `DrawKit`; próxima entrega prevista: `09-DrawKit.Core.Tests-01.zip`, destinada à criação do projeto de testes.
- Cada entrega é uma fotografia cumulativa da solução, e mantém a sequência global e a sequência local do âmbito.
- O assistente define os contratos, prepara o projeto de testes, a sua documentação, os testes unitários, os scripts e as correções.
- O computador local compila e executa, produzindo resultados rastreáveis. O utilizador fornece o ZIP da solução com os relatórios. O assistente analisa-os antes de registar validações.

## 3. Sequência de implementação planeada

| Entrega prevista | Âmbito | Objetivo | Evidência de aceitação prevista |
|---|---|---|---|
| `09-DrawKit.Core.Tests-01.zip` | DrawKit.Core.Tests | Criar projeto `net10.0` com framework de testes a selecionar, referência a `DrawKit.Core`, inclusão na solução e registos próprios | Projeto e registos presentes; configuração verificável por inspeção |
| `10-DrawKit.Core.Tests-02.zip` | DrawKit.Core.Tests | Documentar o namespace de testes `Geometry` em `Geometry/Docs/README.md` | Responsabilidades, padrões de organização e convenções descritos |
| `11-DrawKit.Core.Tests-03.zip` | DrawKit.Core.Tests | Especificar `DrawPoint2DTests.md`, mapeando P2D-001 a P2D-017 | Matriz cenário → teste → resultado esperado, casos limite e pré-condições |
| `12-DrawKit.Core.Tests-04.zip` | DrawKit.Core.Tests | Implementar `DrawPoint2DTests.cs` | Testes automatizados e documentação XML quando aplicável; nenhuma execução presumida |
| `13-DrawKit-05.zip` | DrawKit | Criar `Scripts/RunValidation.ps1` e documentar o procedimento de execução | Script de compilação e testes com captura de logs e códigos de saída; revisão estática |

Estas designações são **previsões**, não entregas realizadas. Alterações justificadas poderão acrescentar entregas, mantendo a numeração sequencial.

## 4. Estrutura prevista (não criada nesta entrega)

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
├── Scripts/RunValidation.ps1
└── TestReports/                 # Saída local, não versionada por defeito
    ├── Build.log
    ├── Build.binlog
    ├── Tests.trx
    └── ValidationSummary.md
```

## 5. Estratégia prevista para relatórios

O script `Scripts/RunValidation.ps1` deverá:

1. Ser executado a partir de qualquer diretório, resolvendo a raiz da solução relativamente à sua própria localização.
2. Registar data/hora, versão do SDK (`dotnet --info`), parâmetros usados e identificador da entrega validada.
3. Verificar pré-requisitos e criar `TestReports/`, sem eliminar evidências anteriores sem uma política explícita de retenção.
4. Compilar a solução (`dotnet build`) e guardar **`Build.log`** (texto) e **`Build.binlog`** (MSBuild binário).
5. Só executar os testes se a compilação terminar com código de saída zero; caso contrário, registar o bloqueio.
6. Executar os testes com logger **TRX**, produzindo **`Tests.trx`** e registando o código de saída do processo.
7. Produzir **`ValidationSummary.md`** com comandos, códigos de saída, totais de testes quando apuráveis e referências aos relatórios.
8. Devolver código de saída não-zero em caso de falha na compilação, nos testes ou na recolha essencial de resultados.

O script deve evitar declarar sucesso na ausência de relatórios verificáveis; o conteúdo detalhado e os comandos definitivos serão especificados e implementados na entrega própria.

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
