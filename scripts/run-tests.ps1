# Roda a suite de testes do projeto via Unity CLI (batchmode) e imprime o resumo no stdout.
# Uso: powershell -ExecutionPolicy Bypass -File scripts/run-tests.ps1 [-Platform EditMode|PlayMode|All] [-Filter <nome>]
# Requisitos: editor Unity FECHADO neste projeto (o Library e travado por instancia unica).
# Exit code: 0 = tudo verde; 1 = falha (testes vermelhos ou erro de execucao).

param(
    [ValidateSet("EditMode", "PlayMode", "All")]
    [string]$Platform = "All",
    [string]$UnityPath = "",
    [string]$Filter = ""
)

$ErrorActionPreference = "Stop"
$projectPath = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path

if ($UnityPath -eq "") {
    if ($env:UNITY_PATH) { $UnityPath = $env:UNITY_PATH }
    else { $UnityPath = "C:\Program Files\Unity\Hub\Editor\6000.5.7f1\Editor\Unity.exe" }
}
if (-not (Test-Path $UnityPath)) {
    Write-Host "ERRO: Unity.exe nao encontrado em '$UnityPath'. Defina UNITY_PATH ou passe -UnityPath." -ForegroundColor Red
    exit 1
}

# Detecta o editor aberto NESTE projeto (pela linha de comando do processo), nao qualquer Unity.
$unityProcesses = @(Get-CimInstance Win32_Process -Filter "Name = 'Unity.exe'" -ErrorAction SilentlyContinue)
$normalizedProject = $projectPath.ToLowerInvariant().TrimEnd("\")
$thisProjectOpen = $unityProcesses | Where-Object {
    $_.CommandLine -and ($_.CommandLine -replace "/", "\").ToLowerInvariant().Contains($normalizedProject)
}
if ($thisProjectOpen) {
    Write-Host "ERRO: o editor Unity esta ABERTO com este projeto. Feche o editor e rode novamente." -ForegroundColor Red
    exit 1
}

$lockfile = Join-Path $projectPath "Temp\UnityLockfile"
if (Test-Path $lockfile) {
    if ($unityProcesses.Count -gt 0) {
        Write-Host "AVISO: ha outro Unity aberto (outro projeto); o lockfile deste projeto parece obsoleto e sera removido." -ForegroundColor Yellow
    }
    Remove-Item $lockfile -Force
}

$platforms = @($Platform)
if ($Platform -eq "All") { $platforms = @("EditMode", "PlayMode") }

$resultsDir = Join-Path $projectPath "TestResults"
$logsDir = Join-Path $projectPath "Logs"
New-Item -ItemType Directory -Force $resultsDir | Out-Null
New-Item -ItemType Directory -Force $logsDir | Out-Null

$anyFailure = $false

foreach ($p in $platforms) {
    $resultsFile = Join-Path $resultsDir "$p.xml"
    $logFile = Join-Path $logsDir "tests-$p.log"
    if (Test-Path $resultsFile) { Remove-Item $resultsFile -Force }

    $unityArgs = @(
        "-batchmode",
        "-projectPath", $projectPath,
        "-runTests",
        "-testPlatform", $p,
        "-testResults", $resultsFile,
        "-logFile", $logFile
    )
    if ($Filter -ne "") { $unityArgs += @("-testFilter", $Filter) }

    Write-Host ""
    Write-Host "=== $p ===" -ForegroundColor Cyan
    $proc = Start-Process -FilePath $UnityPath -ArgumentList $unityArgs -PassThru -NoNewWindow -Wait
    $exitCode = $proc.ExitCode

    if (-not (Test-Path $resultsFile)) {
        Write-Host "ERRO: Unity saiu com codigo $exitCode sem gerar resultados. Veja o log: $logFile" -ForegroundColor Red
        Write-Host "Ultimas linhas do log:" -ForegroundColor Yellow
        Get-Content $logFile -Tail 30
        $anyFailure = $true
        continue
    }

    [xml]$xml = Get-Content $resultsFile
    $run = $xml."test-run"
    $total = [int]$run.total
    $passed = [int]$run.passed
    $failed = [int]$run.failed
    $skipped = [int]$run.skipped

    Write-Host "$p : $passed/$total passaram ($failed falharam, $skipped pulados)"

    if ($failed -gt 0 -or $exitCode -ne 0) {
        $anyFailure = $true
        $failures = Select-Xml -Xml $xml -XPath "//test-case[@result='Failed']"
        foreach ($f in $failures) {
            $node = $f.Node
            Write-Host ""
            Write-Host "FALHOU: $($node.fullname)" -ForegroundColor Red
            $message = $node.failure.message."#cdata-section"
            if ($null -eq $message) { $message = $node.failure.message }
            if ($null -ne $message) { Write-Host ($message.Trim()) }
            $stack = $node.failure."stack-trace"."#cdata-section"
            if ($null -ne $stack) { Write-Host ($stack.Trim()) -ForegroundColor DarkGray }
        }
        if ($failed -eq 0) {
            Write-Host "Unity saiu com codigo $exitCode (erro fora dos testes). Veja o log: $logFile" -ForegroundColor Red
        }
    }
}

Write-Host ""
if ($anyFailure) { Write-Host "RESULTADO: FALHA" -ForegroundColor Red; exit 1 }
Write-Host "RESULTADO: TUDO VERDE" -ForegroundColor Green
exit 0
