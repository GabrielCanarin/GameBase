# Gera arquivos .meta minimos (guid novo) para tudo em Assets/ que ainda nao tem.
# Uso: powershell -ExecutionPolicy Bypass -File scripts/new-metas.ps1
# O Unity completa os campos do importer no proximo refresh, preservando o guid.
# Grava UTF-8 sem BOM, igual ao Unity, para nao gerar diff quando o editor reescrever o arquivo.

$ErrorActionPreference = "Stop"
$assetsRoot = Join-Path $PSScriptRoot "..\Assets"
$assetsRoot = (Resolve-Path $assetsRoot).Path
$utf8NoBom = New-Object System.Text.UTF8Encoding $false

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
        ".unity" { return $header + "DefaultImporter:`n" + $footer }
        ".prefab" { return $header + "PrefabImporter:`n" + $footer }
        default { return $header + "TextScriptImporter:`n" + $footer }
    }
}

$created = 0
$items = @(Get-ChildItem -Path $assetsRoot -Recurse -Force | Where-Object { $_.Extension -ne ".meta" -and $_.Name -notlike ".*" })
foreach ($item in $items) {
    $metaPath = $item.FullName + ".meta"
    if (-not (Test-Path -LiteralPath $metaPath)) {
        [System.IO.File]::WriteAllText($metaPath, (New-MetaContent $item), $utf8NoBom)
        Write-Host "meta criado: $($item.FullName.Substring($assetsRoot.Length + 1))"
        $created++
    }
}
Write-Host "$created meta(s) criados."
