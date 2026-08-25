# Confere a higiene de Assets/ antes de commitar:
#   1. todo arquivo/pasta tem o seu .meta;
#   2. nenhum .meta orfao (asset apagado sem apagar o .meta);
#   3. nenhum binario (extensao marcada como LFS no .gitattributes) rastreado pelo git.
# Uso: powershell -ExecutionPolicy Bypass -File scripts/check-metas.ps1
# Exit code: 0 = ok; 1 = problemas encontrados (listados no stdout).

$ErrorActionPreference = "Stop"
$projectPath = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$assetsRoot = Join-Path $projectPath "Assets"
$problems = New-Object System.Collections.Generic.List[string]

function Get-RelativePath([string]$fullPath) {
    return $fullPath.Substring($projectPath.Length + 1).Replace("\", "/")
}

# O Unity ignora nomes iniciados por "." ou "~" e terminados em "~" (e tudo dentro deles).
function Test-UnityIgnored([string]$relativePath) {
    foreach ($segment in $relativePath.Split("/")) {
        if ($segment.StartsWith(".") -or $segment.StartsWith("~") -or $segment.EndsWith("~")) { return $true }
    }
    return $false
}

$items = Get-ChildItem -Path $assetsRoot -Recurse -Force
foreach ($item in $items) {
    $relative = Get-RelativePath $item.FullName
    if (Test-UnityIgnored $relative) { continue }

    if ($item.Extension -eq ".meta") {
        $target = $item.FullName.Substring(0, $item.FullName.Length - 5)
        if (-not (Test-Path -LiteralPath $target)) {
            $problems.Add("meta orfao (asset nao existe): $relative")
        }
    }
    elseif (-not (Test-Path -LiteralPath ($item.FullName + ".meta"))) {
        $problems.Add("asset sem .meta (rode scripts/new-metas.ps1): $relative")
    }
}

$tracked = & git -C $projectPath ls-files
$lfsLines = @($tracked | & git -C $projectPath check-attr --stdin filter | Where-Object { $_ -match ": filter: lfs$" })
foreach ($line in $lfsLines) {
    $path = $line -replace ": filter: lfs$", ""
    $problems.Add("binario rastreado (LFS) - proibido no template, arte vai no jogo derivado: $path")
}

if ($problems.Count -gt 0) {
    Write-Host "PROBLEMAS ($($problems.Count)):" -ForegroundColor Red
    foreach ($problem in $problems) { Write-Host "  $problem" }
    exit 1
}

Write-Host "OK: todos os assets tem .meta, nenhum .meta orfao, nenhum binario rastreado." -ForegroundColor Green
exit 0
