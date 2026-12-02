# DrawKit â€” ValidationSummary

| Campo | Valor |
|---|---|
| Entrega identificada pelo operador | 14-DrawKit-05.zip |
| Inicio (UTC) | 2026-12-02T06:55:56.9434492Z |
| Fim (UTC) | 2026-12-02T06:56:11.9957768Z |
| Configuracao | Debug |
| SDK dotnet | 11.0.100 |
| Compilacao | Concluida (exit code 0) |
| Exit code build | 0 |
| Testes | Processo concluido (exit code 0) |
| Exit code test | 0 |
| Evidencia TRX | TRX legivel, com testes aprovados |
| Contadores do TRX | Total=30; Passed=30; Failed=0 |
| Codigo de saida do script | 0 |

## Evidencias

- `Build.log`: mensagens MSBuild em texto (quando produzidas).
- `Build.binlog`: registo binario MSBuild (quando produzido).
- `Build.console.log`: saida de consola da compilacao.
- `Tests.trx`: resultados automatizados (quando produzidos).
- `Tests.console.log`: saida de consola dos testes.
- `DotnetInfo.txt`: informacao de ambiente .NET (quando disponivel).

## Comandos executados

```text
dotnet build DrawKit.sln --configuration 
Debug
 --verbosity normal -flp:logfile=<run>/Build.log;verbosity=normal -bl:<run>/Build.binlog
dotnet test tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj --configuration 
Debug
 --no-build --logger trx;LogFileName=Tests.trx --results-directory <run>
```

## Observacoes

Nenhuma observacao adicional.

**Nota:** Este relatorio documenta a execucao local; a validacao dos criterios do projeto cabe a analise posterior das evidencias.
