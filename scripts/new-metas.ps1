# Gera arquivos .meta minimos (guid novo) para tudo em Assets/ que ainda nao tem.
# Uso: powershell -ExecutionPolicy Bypass -File scripts/new-metas.ps1
# O Unity completa os campos do importer no proximo refresh, preservando o guid.

$ErrorActionPreference = "Stop"
$assetsRoot = Join-Path $PSScriptRoot "..\Assets"
$assetsRoot = (Resolve-Path $assetsRoot).Path

function New-MetaContent([System.IO.FileSystemInfo]$item) {
    $guid = [guid]::NewGuid().ToString("N")
    $header = "fileFormatVersion: 2`nguid: $guid`n"
    $footer = "  externalObjects: {}`n  userData: `n  assetBundleName: `n  assetBundleVariant: `n"

    if ($item.PSIsContainer) {
        return $header + "folderAsset: yes`nDefaultImporter:`n" + $footer
    }
    switch ($item.Extension.ToLowerInvariant()) {
        ".cs" {
            return $header + "MonoImporter:`n  externalObjects: {}`n  serializedVersion: 2`n  defaultReferences: []`n  executionOrder: 0`n  icon: {instanceID: 0}`n  userData: `n  assetBundleName: `n  assetBundleVariant: `n"
        }
        ".asmdef" { return $header + "AssemblyDefinitionImporter:`n" + $footer }
        ".asset" {
            return $header + "NativeFormatImporter:`n  externalObjects: {}`n  mainObjectFileID: 11400000`n  userData: `n  assetBundleName: `n  assetBundleVariant: `n"
        }
        default { return $header + "TextScriptImporter:`n" + $footer }
    }
}

$created = 0
$items = @(Get-ChildItem -Path $assetsRoot -Recurse -Force | Where-Object { $_.Extension -ne ".meta" -and $_.Name -notlike ".*" })
foreach ($item in $items) {
    $metaPath = $item.FullName + ".meta"
    if (-not (Test-Path $metaPath)) {
        Set-Content -Path $metaPath -Value (New-MetaContent $item) -Encoding utf8 -NoNewline
        Write-Host "meta criado: $($item.FullName.Substring($assetsRoot.Length + 1))"
        $created++
    }
}
Write-Host "$created meta(s) criados."
