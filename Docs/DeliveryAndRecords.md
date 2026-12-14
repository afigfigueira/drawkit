# DrawKit — Entregas e registos

## 1. Identificação e sequência

Formato: `NN-Âmbito-nn.zip` (exemplos: `01-DrawKit-01.zip` e, futuramente, `03-DrawKit.Core-01.zip`).

- `NN`: sequência **global única** para todas as entregas, começando em 01.
- `Âmbito`: `DrawKit` para alterações à raiz da solução, ou o nome exato do projeto afetado.
- `nn`: sequência **local independente** para cada âmbito, começando em 01.

A solução `DrawKit` é tratada como um projeto para fins de numeração, histórico e entregas. A sequência de um projeto só começa quando o próprio projeto for efetivamente criado.

| Global | Âmbito | Local | Arquivo | Estado |
|---|---|---|---|---|
| 01 | DrawKit | 01 | `01-DrawKit-01.zip` | Realizada |
| 02 | DrawKit | 02 | `02-DrawKit-02.zip` | Realizada |
| 03 | DrawKit | 03 | `03-DrawKit-03.zip` | Realizada |
| 04 | DrawKit.Core | 01 | `04-DrawKit.Core-01.zip` | Realizada |
| 05 | DrawKit.Core | 02 | `05-DrawKit.Core-02.zip` | Realizada |
| 06 | DrawKit.Core | 03 | `06-DrawKit.Core-03.zip` | Realizada |
| 07 | DrawKit.Core | 04 | `07-DrawKit.Core-04.zip` | Realizada |
| 08 | DrawKit | 04 | `08-DrawKit-04.zip` | Realizada |
| 09 | DrawKit.Core.Tests | 01 | `09-DrawKit.Core.Tests-01.zip` | Realizada |
| 10 | DrawKit.Core.Tests | 02 | `10-DrawKit.Core.Tests-02.zip` | Realizada |
| 11 | DrawKit.Core.Tests | 03 | `11-DrawKit.Core.Tests-03.zip` | Realizada |
| 12 | DrawKit.Core.Tests | 04 | `12-DrawKit.Core.Tests-04.zip` | Realizada |
| 13 | DrawKit.Core.Tests | 05 | `13-DrawKit.Core.Tests-05.zip` | Realizada |
| 14 | DrawKit | 05 | `14-DrawKit-05.zip` | Realizada |
| 15 | DrawKit | 06 | `15-DrawKit-06.zip` | Realizada |
| 16 | DrawKit | 07 | `16-DrawKit-07.zip` | Realizada |
| 17 | DrawKit.Core.Tests | 06 | `17-DrawKit.Core.Tests-06.zip` | Realizada |
| 18 | DrawKit.Core.Tests | 07 | `18-DrawKit.Core.Tests-07.zip` | Realizada |
| 19 | DrawKit.Core.Tests | 08 | `19-DrawKit.Core.Tests-08.zip` | Realizada |

**Classificação:** alterar `DrawKit.sln`, `README.md`, `Docs/CodingConventions.md`, `Docs/DeliveryAndRecords.md` ou os registos da raiz constitui alteração de âmbito `DrawKit`. Alterar um ficheiro próprio de um projeto constitui alteração desse projeto. Se uma tarefa tiver alterações materiais em vários âmbitos, devem ser separadas em entregas consecutivas com âmbito explícito.

Os arquivos são **fotografias cumulativas da solução**. Os projetos ainda não criados não são inseridos antecipadamente. Nas entregas 01, 02 e 03, `src/` está vazia; a entrega 04 introduz `DrawKit.Core`.

## 2. Registos

Os documentos `CHANGELOG.md` e `ArchitecturalMilestones.md` existem na raiz da solução e, após a criação de cada projeto, na raiz desse projeto.

O CHANGELOG regista eventos efetivamente realizados, com identificadores próprios, data, autor, tipo, documento, impacto e descrição. Entradas em ordem inversa. Tipos: Created, Completed, Updated, Extended, Corrected, Refactored, Renamed, Moved, Deprecated, Removed, Superseded, Reviewed, Validated. Impactos: Major, Minor, Editorial, Repository, Correction.

Os milestones identificam âmbito, critérios de aceitação, tarefas, datas e estados `O` (Open), `S` (Started), `C` (Completed). Os milestones **e os registos dentro de cada milestone** são apresentados em ordem inversa.

### 2.1. Granularidade das entradas do CHANGELOG

Cada entrada da tabela `Entries` identifica **exatamente um ficheiro principal** no campo `Document`. É proibido agrupar dois ficheiros principais na mesma entrada, mesmo que tenham sido alterados na mesma entrega (por exemplo, `DrawPoint2D.cs; README.md` ou `DrawPoint2D.cs; DrawPoint3D.cs`). Cada ficheiro principal alterado exige o seu próprio evento e identificador sequencial.

**Única associação adicional permitida:** `filename.ext; ArchitecturalMilestones.md` quando o mesmo evento também envolve uma alteração efetiva ao registo de milestones do âmbito correspondente. Esta associação é permitida para **qualquer tipo de evento**, incluindo `Created`, `Updated`, `Corrected`, `Validated` e `Completed`; por exemplo, na transição do estado `S` para `C`. Não é obrigatória sempre que se cria um ficheiro; apenas se justifica quando o registo de milestones também é atualizado no mesmo evento.

`ArchitecturalMilestones.md` também pode ser o único documento principal de uma entrada, quando a alteração diz respeito exclusivamente ao planeamento. Uma atualização sem mudança do registo não deve incluir a associação. A regra aplica-se igualmente aos CHANGELOGs da solução `DrawKit` e de todos os projetos.

A coluna `Document` deve conter um caminho relativo identificável (e, quando útil, uma ligação Markdown). Uma entrada regista um único evento real, não uma declaração de conclusão presumida. A alteração dos registos pode acompanhar uma entrega de outro âmbito sem alterar a contagem local de ZIPs.

### 2.2. Relação entre eventos e entregas

O número local da entrega não é necessariamente o número de uma entrada do CHANGELOG: uma entrega pode registar vários eventos. A inclusão de informação de acompanhamento nos registos globais de uma entrega de projeto não altera, por si só, o âmbito dessa entrega.

## 3. Desenvolvimento incremental

1. Criar a documentação arquitetural `Docs/README.md` de cada namespace antes do seu primeiro objeto.
2. Criar `Docs/<Tipo>.md` com especificação completa, exemplos e critérios de validação antes de implementar o tipo.
3. Implementar o ficheiro C# de acordo com o contrato, verificar e documentar as limitações.
4. Registar apenas mudanças efetivas e distinguir criação, aprovação, compilação e testes.
5. Fazer pausa entre as entregas, conforme o procedimento acordado.

## 4. Reinício

Os arquivos produzidos nas experiências anteriores não fazem parte desta nova sequência. Não são reutilizados como estados históricos oficiais.

## 5. Preparação dos testes e validação externa

A Entrega 07 (`07-DrawKit.Core-04.zip`) é a última entrega válida antes da introdução do planeamento de testes; a anterior Entrega 08 experimental está excluída. O processo de testes é definido em [ValidationWorkflow.md](ValidationWorkflow.md). O projeto de testes, os seus documentos, o código de teste e o script de validação serão entregues separadamente e registados como realizados apenas quando existirem.

A compilação e os testes serão executados no computador do utilizador. Os ficheiros `Build.log`, `Build.binlog`, `Tests.trx` e `ValidationSummary.md` constituem evidências a interpretar após a execução; não se regista `Validated` nem se concluem milestones de validação sem evidências.

**Entrega 15:** registo de evidência da primeira execução local da Entrega 14, atualização do fluxo de validação e criação de [RunValidation.bat](Scripts/RunValidation.bat) para invocação no CMD com `DeliveryId` parametrizável e preservação do código de saída. A associação aos relatórios originais faz-se pelo documento [2026-12-02-Delivery14.md](Docs/ValidationEvidence/2026-12-02-Delivery14.md).

**Entrega 20 (`20-DrawKit-08.zip`):** avaliação documental da execução local da Entrega 19 e conclusão do milestone global M6 com 37/37 testes aprovados, sem alterar o código, os testes ou os registos internos dos projetos. Evidência: [2026-12-08-Delivery19.md](Docs/ValidationEvidence/2026-12-08-Delivery19.md).

**Entrega 30 (`30-DrawKit-09.zip`):** registo documental da execução local da Entrega 29 (.NET SDK 10.0.403; compilação sem erros/avisos; 70/70 testes aprovados, incluindo seis testes dos exemplos de `DrawVector2D`); criação e conclusão do milestone global M7. Preservados integralmente os ficheiros dos projetos e os scripts. Evidência: [2026-12-09-Delivery29.md](Docs/ValidationEvidence/2026-12-09-Delivery29.md).

## Entrega 37 — registo de validação local PVI

`37-DrawKit-10.zip`: snapshot cumulativo da solução após receção e avaliação dos relatórios locais da Entrega 36. Criado [2026-12-14-Delivery36.md](Docs/ValidationEvidence/2026-12-14-Delivery36.md); concluído M8 global (validação da integração), sem modificar os ficheiros dos projetos nem antecipar o fecho de M7 local de `DrawKit.Core`.
