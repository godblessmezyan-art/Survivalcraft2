[CmdletBinding()]
param(
    [string]$WildernessArtifacts = 'SCIE-Port/artifacts',
    [switch]$VerifyPackages
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$readme = Get-Content -LiteralPath (Join-Path $root README.md) -Raw -Encoding UTF8
$projects = @(
    @{ Name='SCIEPort'; Path='SCIE-Port/src/SCIEPort'; Label='荒野探险家 ·'; Docs='SCIE-Port/README.md','SCIE-Port/docs/COMPATIBILITY.md'; Package=(Join-Path $WildernessArtifacts '荒野探险家.netmod') }
    @{ Name='BuilderAssistant'; Path='src/BuilderAssistant'; Label='Builder Assistant ·'; Docs='docs/BUILDER-ASSISTANT.md'; Package='artifacts/BuilderAssistant.netmod' }
    @{ Name='SurvivalcraftRuins'; Path='SurvivalcraftRuins-Port/src/SurvivalcraftRuins'; Label='Survivalcraft Ruins ·'; Docs='SurvivalcraftRuins-Port/README.md'; Package='SurvivalcraftRuins-Port/artifacts/SurvivalcraftRuins.netmod' }
)
if ($VerifyPackages) { Add-Type -AssemblyName System.IO.Compression.FileSystem }
foreach ($item in $projects) {
    $dir = Join-Path $root $item.Path
    $info = Get-Content -LiteralPath (Join-Path $dir modinfo.json) -Raw -Encoding UTF8 | ConvertFrom-Json
    $v = $info.Version
    $project = [xml](Get-Content -LiteralPath (Join-Path $dir ($item.Name + '.csproj')) -Raw -Encoding UTF8)
    $props = $project.Project.PropertyGroup | Where-Object { $_.Version } | Select-Object -First 1
    if ($info.PackageName -cne $item.Name -or $props.Version -ne $v -or
        $props.AssemblyVersion -ne "$v.0" -or $props.FileVersion -ne "$v.0") {
        throw "Version mismatch for $($item.Name)"
    }
    $rows = @($readme -split "`n" | Where-Object { $_.StartsWith('|') -and $_.Contains($item.Label) })
    if ($item.Name -eq 'SCIEPort') {
        $rows += @($readme -split "`n" | Where-Object { $_.StartsWith('|') -and $_.Contains('云天书典 ·') })
        if ($rows.Count -ne 2) { throw 'Missing unified package entry' }
    }
    if (!$rows.Count -or ($rows | Where-Object { !$_.Contains($v) }) -or !$readme.Split([char]10)[2].Contains($v)) {
        throw "Stale project matrix for $($item.Name)"
    }
    foreach ($doc in $item.Docs) {
        $intro = Get-Content -LiteralPath (Join-Path $root $doc) -TotalCount 5 -Encoding UTF8
        if (!(($intro -join ' ').Contains($v))) { throw "Stale introduction in $doc" }
    }
    if ($VerifyPackages) {
        $path = $item.Package
        if (![IO.Path]::IsPathRooted($path)) { $path = Join-Path $root $path }
        $archive = [IO.Compression.ZipFile]::OpenRead($path)
        try {
            $reader = [IO.StreamReader]::new($archive.GetEntry('modinfo.json').Open())
            try { $actual = $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
            if ($actual.PackageName -cne $item.Name -or $actual.Version -ne $v -or !$archive.GetEntry($item.Name + '.dll')) {
                throw "Wrong package identity for $path"
            }
        } finally { $archive.Dispose() }
    }
    Write-Output "$($item.Name) $v OK"
}
