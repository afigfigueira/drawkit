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
| 03 | DrawKit.Core | 01 | `03-DrawKit.Core-01.zip` | Prevista, não realizada |

**Classificação:** alterar `DrawKit.sln`, `README.md`, `Docs/CodingConventions.md`, `Docs/DeliveryAndRecords.md` ou os registos da raiz constitui alteração de âmbito `DrawKit`. Alterar um ficheiro próprio de um projeto constitui alteração desse projeto. Se uma tarefa tiver alterações materiais em vários âmbitos, devem ser separadas em entregas consecutivas com âmbito explícito.

Os arquivos são **fotografias cumulativas da solução**. Os projetos ainda não criados não são inseridos antecipadamente. Em ambas as entregas 01 e 02, `src/` está vazia.

## 2. Registos

Os documentos `CHANGELOG.md` e `ArchitecturalMilestones.md` existem na raiz da solução e, após a criação de cada projeto, na raiz desse projeto.

O CHANGELOG regista eventos efetivamente realizados, com identificadores próprios, data, autor, tipo, documento, impacto e descrição. Entradas em ordem inversa. Tipos: Created, Completed, Updated, Extended, Corrected, Refactored, Renamed, Moved, Deprecated, Removed, Superseded, Reviewed, Validated. Impactos: Major, Minor, Editorial, Repository, Correction.

Os milestones identificam âmbito, critérios de aceitação, tarefas, datas e estados `O` (Open), `S` (Started), `C` (Completed). Os milestones **e os registos dentro de cada milestone** são apresentados em ordem inversa.

O número local da entrega não é necessariamente o número de uma entrada do CHANGELOG: uma entrega pode registar vários eventos. A inclusão de informação de acompanhamento nos registos globais de uma entrega de projeto não altera, por si só, o âmbito dessa entrega.

## 3. Desenvolvimento incremental

1. Criar a documentação arquitetural `Docs/README.md` de cada namespace antes do seu primeiro objeto.
2. Criar `Docs/<Tipo>.md` com especificação completa, exemplos e critérios de validação antes de implementar o tipo.
3. Implementar o ficheiro C# de acordo com o contrato, verificar e documentar as limitações.
4. Registar apenas mudanças efetivas e distinguir criação, aprovação, compilação e testes.
5. Fazer pausa entre as entregas, conforme o procedimento acordado.

## 4. Reinício

Os arquivos produzidos nas experiências anteriores não fazem parte desta nova sequência. Não são reutilizados como estados históricos oficiais.
