# DrawKit — compilação e testes locais com recolha de evidências.
# PowerShell 5.1+; executar a partir de qualquer diretório.
[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Debug',
    [string]$DeliveryId = 'Nao indicado',
    [string]$ReportsDirectory = ''
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$solutionRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$solutionPath = Join-Path $solutionRoot 'DrawKit.sln'
$testProject = Join-Path $solutionRoot 'tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj'
$rootReports = if ([string]::IsNullOrWhiteSpace($ReportsDirectory)) {
    Join-Path $solutionRoot 'TestReports'
} else {
    $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($ReportsDirectory)
}
$runId = (Get-Date).ToUniversalTime().ToString('yyyyMMddTHHmmssfffZ') + '-' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$runDirectory = Join-Path $rootReports $runId
$summaryPath = Join-Path $runDirectory 'ValidationSummary.md'
$buildLog = Join-Path $runDirectory 'Build.log'
$buildBinlog = Join-Path $runDirectory 'Build.binlog'
$buildConsole = Join-Path $runDirectory 'Build.console.log'
$testConsole = Join-Path $runDirectory 'Tests.console.log'
$trxPath = Join-Path $runDirectory 'Tests.trx'
$sdkInfoPath = Join-Path $runDirectory 'DotnetInfo.txt'
$startedAt = (Get-Date).ToUniversalTime().ToString('o')
$buildCode = $null
$testCode = $null
$buildStatus = 'Nao executada'
$testStatus = 'Nao executados'
$evidenceStatus = 'Nao verificada'
$reason = ''
$sdkVersion = 'Indisponivel'
$testCounters = 'Indisponiveis (consultar Tests.trx)'
$overallCode = 1

function Write-Summary {
    $finishedAt = (Get-Date).ToUniversalTime().ToString('o')
    $buildCodeDisplay = if ($null -eq $buildCode) { 'N/A' } else { [string]$buildCode }
    $testCodeDisplay = if ($null -eq $testCode) { 'N/A' } else { [string]$testCode }
    $lines = @(
        '# DrawKit — ValidationSummary',
        '',
        '| Campo | Valor |',
        '|---|---|',
        "| Entrega identificada pelo operador | $DeliveryId |",
        "| Inicio (UTC) | $startedAt |",
        "| Fim (UTC) | $finishedAt |",
        "| Configuracao | $Configuration |",
        "| SDK dotnet | $sdkVersion |",
        "| Compilacao | $buildStatus |",
        "| Exit code build | $buildCodeDisplay |",
        "| Testes | $testStatus |",
        "| Exit code test | $testCodeDisplay |",
        "| Evidencia TRX | $evidenceStatus |",
        "| Contadores do TRX | $testCounters |",
        "| Codigo de saida do script | $overallCode |",
        '',
        '## Evidencias',
        '',
        '- `Build.log`: mensagens MSBuild em texto (quando produzidas).',
        '- `Build.binlog`: registo binario MSBuild (quando produzido).',
        '- `Build.console.log`: saida de consola da compilacao.',
        '- `Tests.trx`: resultados automatizados (quando produzidos).',
        '- `Tests.console.log`: saida de consola dos testes.',
        '- `DotnetInfo.txt`: informacao de ambiente .NET (quando disponivel).',
        '',
        '## Comandos executados',
        '',
        '```text',
        'dotnet build DrawKit.sln --configuration ' + $Configuration + ' --verbosity normal -flp:logfile=<run>/Build.log;verbosity=normal -bl:<run>/Build.binlog',
        'dotnet test tests/DrawKit.Core.Tests/DrawKit.Core.Tests.csproj --configuration ' + $Configuration + ' --no-build --logger trx;LogFileName=Tests.trx --results-directory <run>',
        '```',
        '',
        '## Observacoes',
        '',
        $(if ([string]::IsNullOrWhiteSpace($reason)) { 'Nenhuma observacao adicional.' } else { $reason }),
        '',
        '**Nota:** Este relatorio documenta a execucao local; a validacao dos criterios do projeto cabe a analise posterior das evidencias.'
    )
    [System.IO.File]::WriteAllLines($summaryPath, [string[]]$lines, [System.Text.UTF8Encoding]::new($false))
}

try {
    New-Item -ItemType Directory -Path $runDirectory -Force | Out-Null
    if (-not (Test-Path -LiteralPath $solutionPath -PathType Leaf)) {
        throw 'DrawKit.sln nao encontrado na raiz da solucao.'
    }
    if (-not (Test-Path -LiteralPath $testProject -PathType Leaf)) {
        throw 'O projeto DrawKit.Core.Tests nao foi encontrado.'
    }
    if ($null -eq (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        throw 'dotnet nao esta disponivel no PATH. Instalar .NET SDK 10.'
    }

    $sdkVersion = ((& dotnet --version 2>&1) | Out-String).Trim()
    & dotnet --info *> $sdkInfoPath
    if ($LASTEXITCODE -ne 0) { throw 'Falha ao obter dotnet --info.' }

    $buildStatus = 'Em execucao'
    $buildArguments = @(
        'build', $solutionPath, '--configuration', $Configuration,
        '--verbosity', 'normal',
        ('-flp:logfile=' + $buildLog + ';verbosity=normal'),
        ('-bl:' + $buildBinlog)
    )
    & dotnet @buildArguments 2>&1 | Out-File -LiteralPath $buildConsole -Encoding utf8
    $buildCode = $LASTEXITCODE
    if ($buildCode -ne 0) {
        $buildStatus = 'Falhou'
        $testStatus = 'Bloqueados por falha na compilacao'
        $reason = 'Os testes nao foram executados, porque a compilacao falhou.'
    } elseif (-not ((Test-Path -LiteralPath $buildLog -PathType Leaf) -and (Test-Path -LiteralPath $buildBinlog -PathType Leaf))) {
        $buildStatus = 'Codigo 0, mas faltam relatórios de compilacao'
        $testStatus = 'Bloqueados por evidencia incompleta da compilacao'
        $reason = 'MSBuild terminou sem erro, mas nao criou Build.log e Build.binlog.'
    } else {
        $buildStatus = 'Concluida (exit code 0)'
        $testStatus = 'Em execucao'
        $testArguments = @(
            'test', $testProject, '--configuration', $Configuration, '--no-build',
            '--logger', 'trx;LogFileName=Tests.trx',
            '--results-directory', $runDirectory
        )
        & dotnet @testArguments 2>&1 | Out-File -LiteralPath $testConsole -Encoding utf8
        $testCode = $LASTEXITCODE
        if ($testCode -ne 0) {
            $testStatus = 'Falharam ou nao foi possivel executar'
            $reason = 'Consultar Tests.console.log e, se existir, Tests.trx.'
        } else {
            $testStatus = 'Processo concluido (exit code 0)'
        }

        if (Test-Path -LiteralPath $trxPath -PathType Leaf) {
            try {
                [xml]$trx = Get-Content -LiteralPath $trxPath -Raw
                $counters = $trx.SelectSingleNode("//*[local-name()='Counters']")
                if ($null -ne $counters) {
                    $total = [int]$counters.GetAttribute('total')
                    $passed = [int]$counters.GetAttribute('passed')
                    $failed = [int]$counters.GetAttribute('failed')
                    $testCounters = "Total=$total; Passed=$passed; Failed=$failed"
                    if ($total -gt 0 -and $passed -gt 0 -and $failed -eq 0) {
                        $evidenceStatus = 'TRX legivel, com testes aprovados'
                    } elseif ($total -eq 0) {
                        $evidenceStatus = 'TRX sem testes executados'
                        $reason = 'O TRX nao regista qualquer teste executado.'
                    } else {
                        $evidenceStatus = 'TRX com testes nao aprovados'
                        $reason = 'O TRX apresenta falhas ou nenhum teste aprovado.'
                    }
                } else {
                    $evidenceStatus = 'TRX sem contadores identificaveis'
                    $reason = 'Nao foi possivel localizar Counters no TRX.'
                }
            } catch {
                $evidenceStatus = 'TRX ilegivel ou invalido'
                $reason = 'Falha ao interpretar Tests.trx: ' + $_.Exception.Message
            }
        } else {
            $evidenceStatus = 'Tests.trx nao foi produzido'
            $reason = 'A execucao nao produziu o relatorio TRX esperado.'
        }
        if ($buildCode -eq 0 -and $testCode -eq 0 -and $evidenceStatus -eq 'TRX legivel, com testes aprovados') {
            $overallCode = 0
        }
    }
} catch {
    $reason = 'Falha de preparacao ou execucao: ' + $_.Exception.Message
    if ($buildStatus -eq 'Em execucao') { $buildStatus = 'Interrompida' }
    if ($testStatus -eq 'Em execucao') { $testStatus = 'Interrompidos' }
} finally {
    if (Test-Path -LiteralPath $runDirectory -PathType Container) {
        Write-Summary
        Write-Host "Relatorios: $runDirectory"
        Write-Host "Resumo: $summaryPath"
    }
}
exit $overallCode
