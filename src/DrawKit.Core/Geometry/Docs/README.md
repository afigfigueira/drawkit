# DrawKit.Core.Geometry — Especificação arquitetural do namespace

**Namespace C#:** `DrawKit.Core.Geometry`  
**Projeto:** `DrawKit.Core` (`net10.0`)  
**Estado:** especificação inicial criada; contratos individuais e implementação pendentes  
**Registo de trabalho:** `DrawKit.Core/ArchitecturalMilestones.md`, milestone M1

## 1. Propósito

O namespace `DrawKit.Core.Geometry` fornece um vocabulário geométrico fundamental, independente de qualquer motor de renderização, interface gráfica, sistema operativo ou tecnologia de apresentação. O objetivo é representar entidades espaciais e permitir operações geométricas essenciais para posterior utilização por desenho 2D, desenho 3D, visualização científica e outros módulos da DrawKit.

O núcleo geométrico **não desenha**: descreve posições, deslocamentos e entidades matemáticas, enquanto as camadas de desenho definem comandos e cenas e os backends tratam da apresentação.

## 2. Âmbito

### 2.1. Responsabilidades

- Definir tipos para posições, deslocamentos e entidades geométricas, com semântica inequívoca.
- Disponibilizar operações geométricas elementares e matematicamente coerentes.
- Preservar a independência de unidades físicas, dimensões da janela, DPI e coordenadas de dispositivo.
- Definir validações, invariantes, comportamento de igualdade e tratamento numérico apropriados a cada tipo.
- Servir como base reutilizável para futuras abstrações 2D e 3D.

### 2.2. Fora do âmbito

- Desenho em ecrã, criação de janelas, buffers gráficos e escolha de backends.
- Cores, canetas, pincéis, fontes, texturas, iluminação e materiais.
- Eventos de rato/teclado, animações e gestão de cenas.
- Conversão automática para coordenadas de píxeis, viewport ou resolução do monitor.
- Algoritmos complexos de CAD, física, colisões ou malhas 3D (poderão formar módulos específicos).

## 3. Princípios arquiteturais

1. **Independência de tecnologia:** nenhum tipo público deverá expor `System.Windows.*`, `System.Drawing.*` ou equivalentes específicos de um renderizador.
2. **Responsabilidade única:** um tipo geométrico representa um conceito; não deve gerir elementos visuais.
3. **Distinção semântica:** posição (`DrawPoint2D`) e deslocamento (`DrawVector2D`) não são equivalentes, mesmo quando ambos possuem duas componentes `double`.
4. **Imutabilidade por defeito:** os tipos pequenos e com semântica de valor serão, preferencialmente, estruturas imutáveis.
5. **Dimensionalidade explícita:** os tipos 2D identificam a dimensão no nome, permitindo futuras variantes 3D sem alterar a sua semântica.
6. **Composição:** operações avançadas devem aproveitar tipos e contratos simples, evitando hierarquias desnecessárias.
7. **Documentação antes do código:** cada novo tipo exige `Docs/NomeDoTipo.md` com contrato, exemplos, limitações e testes antes do ficheiro `.cs`.

## 4. Modelo de coordenadas e unidades

- Os valores são expressos em **coordenadas geométricas abstratas**; o namespace não lhes atribui centímetros, metros, píxeis ou outras unidades.
- A orientação dos eixos e a origem do referencial são definidas pelo consumidor ou por camadas de transformação; não são impostas por uma API de janelas.
- Não haverá inversão implícita do eixo Y. Essa operação pertence à transformação entre espaços geométricos e espaços de apresentação.
- Uma operação que dependa da dimensão ou do referencial deve identificar claramente essa dependência no respetivo contrato.
- Um desenho pode ter várias escalas e viewports; os tipos geométricos não devem armazenar estado global relacionado com essas configurações.

## 5. Precisão, validade e igualdade

### 5.1. Representação numérica

O tipo numérico inicial proposto para coordenadas e grandezas é `double`. As operações deverão considerar erros de arredondamento e riscos de overflow/underflow nos cálculos intermédios, sempre que relevantes.

### 5.2. Valores não finitos

A política proposta é **rejeitar `NaN` e infinitos** quando forem inválidos para o conceito geométrico, através de `double.IsFinite(value)` e uma exceção documentada. Não utilizar `ArgumentOutOfRangeException.ThrowIfNotFinite()`: esse método não existe na API pública do .NET 10.

O alcance exato da validação — construção, operações, tolerâncias e resultados — será especificado **por objeto** antes de o implementar.

### 5.3. Igualdade e tolerância

- Os tipos de valor poderão oferecer igualdade exata baseada nas suas componentes.
- A comparação aproximada deverá ser explícita, com uma tolerância definida pelo consumidor e documentada.
- Não será adotada uma tolerância global oculta que altere o comportamento de `Equals()` ou de `GetHashCode()`.
- A igualdade, o hashing e o tratamento de `+0.0`/`-0.0` deverão ser coerentes no contrato de cada tipo.

## 6. Objetos candidatos

A tabela apresenta um **plano de evolução**, não tipos já implementados nem contratos aprovados.

| Tipo candidato | Categoria | Responsabilidade prevista | Situação |
|---|---|---|---|
| `DrawPoint2D` | `readonly struct` | Representar uma posição 2D | Próxima especificação individual |
| `DrawVector2D` | `readonly struct` | Representar deslocamentos e grandezas vectoriais 2D | Planeado |
| `DrawSegment2D` | A definir | Representar um segmento entre dois pontos | Planeado |
| `DrawRectangle2D` | A definir | Representar uma região retangular | Planeado |
| `DrawCircle2D` | A definir | Representar uma circunferência ou região circular, com semântica a decidir | Planeado |
| `DrawPoint3D` | A definir | Representar uma posição 3D, se necessária | Extensão futura |
| `DrawVector3D` | A definir | Representar vectores 3D, se necessários | Extensão futura |

Uma eventual `IGeometry` **não será introduzida por antecipação**: a necessidade de uma interface comum terá de ser demonstrada por contratos e consumidores concretos.

## 7. Colaboração entre objetos

O modelo favorece operações semanticamente claras:

- Ponto + deslocamento → ponto.
- Ponto − ponto → deslocamento (se forem definidos operadores adequados).
- Distância entre dois pontos → grandeza escalar não negativa.
- Um segmento poderá ser composto por dois pontos, sem conhecer o renderizador.
- Uma transformação poderá produzir novas instâncias geométricas, sem modificar as originais.

As assinaturas definitivas e os casos-limite pertencem às especificações individuais, não a este documento.

## 8. Dependências e relações entre projetos

### 8.1. Permitidas

- Biblioteca base do .NET (`System` e outros namespaces neutros de plataforma).
- Outros componentes de `DrawKit.Core` cuja responsabilidade esteja documentada e seja necessária.

### 8.2. Proibidas

- Referências a `DrawKit.Drawing2D`, `DrawKit.Rendering.Wpf` e `DrawKit.Compatibility` (as dependências devem apontar **para** o núcleo, não no sentido inverso).
- Dependências de frameworks de UI e tipos específicos de dispositivos gráficos.
- Dependências de recursos globais de aplicação, `Dispatcher` ou janelas.

### 8.3. Integração prevista

`DrawKit.Drawing2D` poderá usar as entidades geométricas em comandos de desenho; `DrawKit.Rendering.Wpf` converterá representações abstratas para tipos WPF na fronteira do backend. A fachada de compatibilidade com `StdDraw.java` utilizará essas camadas, sem contaminar a geometria com o protocolo de compatibilidade.

## 9. Convenções de implementação e documentação

- As declarações C# utilizam **tipos explícitos**, reservando `var` a situações estritamente necessárias.
- Quando apropriado, a construção utiliza `new(...)`, com tipo explícito à esquerda.
- Os membros públicos usam `PascalCase` e têm documentação XML (`///`).
- Cada tipo requer especificação em `Geometry/Docs/<Tipo>.md` antes da criação de `Geometry/<Tipo>.cs`.
- As especificações incluem contrato público, invariantes, exceções, exemplos, limitações, extensões, testes e decisões abertas.
- Alterações funcionais devem atualizar documentação e registos conforme `Docs/DeliveryAndRecords.md` da solução.

## 10. Exemplos conceptuais de utilização

> **Nota:** os exemplos abaixo ilustram a API pretendida. Estes tipos e métodos **ainda não foram implementados nesta sequência de entregas**; as assinaturas dependerão das especificações individuais.

### 10.1. Posição e distância

```csharp
using DrawKit.Core.Geometry;

DrawPoint2D origin = new(0.0, 0.0);
DrawPoint2D destination = new(3.0, 4.0);

double distance = origin.DistanceTo(destination);
Console.WriteLine(distance); // 5
```

### 10.2. Posição e deslocamento

```csharp
using DrawKit.Core.Geometry;

DrawPoint2D point = new(10.0, 20.0);
DrawVector2D displacement = new(5.0, -3.0);

// Operação conceptual, sujeita ao contrato específico do tipo.
DrawPoint2D moved = point.Translate(displacement);
```

### 10.3. Neutralidade relativamente ao ecrã

```csharp
using DrawKit.Core.Geometry;

DrawPoint2D modelPoint = new(100.0, 50.0);

// O ponto mantém o mesmo significado com ou sem janela WPF.
// A conversão para píxeis será responsabilidade de outra camada.
```

## 11. Limitações conhecidas

- O âmbito documentado é uma base geométrica, não uma biblioteca de geometria computacional completa.
- Não há ainda uma política geral de unidades físicas ou sistemas de referência tipados.
- As aproximações numéricas podem exigir algoritmos especializados para valores extremos ou degenerescências.
- Não há ainda contratos aprovados para interseções, orientação robusta, curvas paramétricas ou transformação entre referenciais.
- A documentação não comprova compilação nem execução: **nenhum tipo geométrico está implementado nesta entrega**.

## 12. Extensões possíveis

- Tipos e operações 3D, mantendo separadas as responsabilidades dimensionais.
- Curvas, arcos, polígonos complexos e geometria computacional.
- Transformações afins e projetivas por módulos especializados.
- Geometria com unidades e referenciais explicitamente tipados.
- Algoritmos robustos de orientação, distância, interseção e aproximação.
- Serialização interoperável, quando forem definidos formatos e contratos.
- Integração com bibliotecas matemáticas sem criar dependências cíclicas.

As extensões não devem ser introduzidas apenas por previsão: requerem documentação, dependências justificadas e critérios de aceitação próprios.

## 13. Critérios de validação do namespace

A documentação arquitetural é considerada **criada** quando este ficheiro existe, descreve as responsabilidades, dependências, limites e extensões e está refletido no registo de milestones.

A validação de cada objeto exigirá, posteriormente:

1. Contrato individual escrito e analisado antes do código.
2. API e implementação coerentes com o contrato aprovado.
3. Ausência de dependências UI/backend no projeto Core.
4. Testes para construção, valores-limite, exceções, igualdade e operações relevantes.
5. Compilação da implementação no framework alvo e registo do resultado efetivo.
6. Exemplos de documentação consistentes com a API pública existente.

**A criação deste README não aprova automaticamente a arquitetura nem valida as classes futuras.**

## 14. Decisões e questões pendentes

| Questão | Orientação atual | Estado |
|---|---|---|
| Tipo numérico inicial | `double` | Proposto |
| Imutabilidade | Preferencial para valores pequenos | Proposto |
| Igualdade | Exata + comparação aproximada explícita | Proposto |
| Rejeição de não finitos | `double.IsFinite()` quando exigido pelo conceito | Proposto |
| Localização dos tipos 3D | No Core ou num namespace especializado, conforme evolução | Em aberto |
| Necessidade de `IGeometry` | Só com caso de uso demonstrado | Em aberto |
| Implementação de `DrawPoint2D` | Só após `Docs/DrawPoint2D.md` | Pendente |

## 15. Estado e sequência de trabalho

| Entregável | Estado |
|---|---|
| `Geometry/Docs/README.md` | Criado nesta entrega (`05-DrawKit.Core-02.zip`) |
| `Geometry/Docs/DrawPoint2D.md` | Não criado |
| `Geometry/DrawPoint2D.cs` | Não criado |
| Compilação e testes geométricos | Não executados |

A próxima etapa prevista é a **especificação individual de `DrawPoint2D`**, com pausa antes da implementação C#.
