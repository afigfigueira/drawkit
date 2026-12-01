# DrawKit — C# Coding Conventions

## Declarações e construção

Declarar explicitamente os tipos das variáveis. Utilizar `var` apenas quando estritamente necessário (por exemplo, tipos anónimos), com justificação.

Quando o tipo já é conhecido pelo contexto, preferir a construção abreviada `new(...)`:

```csharp
DrawPoint2D point = new(10.0, 20.0);
List<DrawPoint2D> points = new();
double distance = 5.0;
```

Estes exemplos ilustram a convenção; `DrawPoint2D` ainda não foi implementado nesta entrega.

## Outras convenções

- Nomes públicos de tipos e membros em PascalCase.
- Documentação XML nos membros públicos.
- Mesmas regras aplicáveis a código, testes e exemplos.
- Criar `Docs/README.md` antes de implementar objetos de um namespace.
- Especificar cada classe, interface, estrutura, enumeração ou outro tipo em `Docs/<Tipo>.md` com contratos, exemplos completos, limitações e testes, antes da implementação C#.
- Alterações arquiteturais a contratos exigem atualização da documentação correspondente.
