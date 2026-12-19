[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$GameDir,
    [Parameter(Mandatory = $true)][string]$AssemblyPath,
    [string]$Package
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$assets = Join-Path $root 'src/SCIEPort/Assets'
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$csvPath = Join-Path $assets 'Blocks/Duat.csv'
$pngPath = Join-Path $assets 'Textures/Duat.png'
if (!(Test-Path -LiteralPath $csvPath)) { throw 'Missing Duat.csv' }
if (!(Test-Path -LiteralPath $pngPath)) { throw 'Missing Duat.png' }

if ($Package) {
    $archive = [IO.Compression.ZipFile]::OpenRead($Package)
    try {
        foreach ($name in @('Blocks/Duat.csv', 'Textures/Duat.png')) {
            $entry = $archive.GetEntry("Assets/$name")
            if (!$entry) { throw "Missing Duat asset in package: $name" }
            $stream = $entry.Open()
            try {
                $actual = (Get-FileHash -InputStream $stream).Hash
                $expected = (Get-FileHash -LiteralPath (Join-Path $assets $name)).Hash
                if ($actual -ne $expected) { throw "Duat asset differs in package: $name" }
            } finally { $stream.Dispose() }
        }
    } finally { $archive.Dispose() }
    Write-Host 'Duat package resources match the tested source assets.'
    return
}

# Atlas shape and key slots.
$bitmap = New-Object System.Drawing.Bitmap $pngPath
try {
    if ($bitmap.Width -ne 512 -or $bitmap.Height -ne 512) { throw "Duat.png must be 512x512, got $($bitmap.Width)x$($bitmap.Height)" }
    foreach ($slot in @(0, 4, 7, 11, 14, 16, 19, 30, 31, 33, 36, 37, 38, 39)) {
        $x0 = ($slot % 16) * 32
        $y0 = [Math]::Floor($slot / 16) * 32
        $opaque = 0
        for ($y = 0; $y -lt 32; $y++) {
            for ($x = 0; $x -lt 32; $x++) {
                if ($bitmap.GetPixel([int]($x0 + $x), [int]($y0 + $y)).A -gt 8) { $opaque++ }
            }
        }
        if ($opaque -lt 8) { throw "Duat atlas slot $slot is empty" }
    }
    foreach ($slot in @(14, 15)) {
        $x0 = ($slot % 16) * 32
        $y0 = [Math]::Floor($slot / 16) * 32
        if ($bitmap.GetPixel($x0, $y0).A -ne 0) { throw "Reed slot $slot must have transparent background" }
    }
} finally { $bitmap.Dispose() }

$rows = @(Get-Content -LiteralPath $csvPath -Encoding UTF8)
if ($rows.Count -ne 9) { throw "Duat.csv must contain header plus 8 rows, got $($rows.Count)" }
$names = @()
for ($i = 1; $i -lt $rows.Count; $i++) {
    $columns = $rows[$i].Split(';')
    $names += $columns[0]
    if ($columns[13] -notmatch 'TRUE|FALSE') { throw "Invalid transparency flag in row $i" }
}
if (($names -join ',') -ne 'DuatStoneBlock,DuatBrickBlock,DuatLightBlock,DuatRiverBlock,DuatReedBlock,DuatAltarBlock,DuatGateGlyphBlock,DuatScaleBlock') {
    throw "Unexpected Duat block classes: $($names -join ',')"
}

foreach ($file in @('Engine.dll', 'EntitySystem.dll', 'LiteNetLib.dll', 'Survivalcraft.exe')) {
    [void][Reflection.Assembly]::LoadFrom((Join-Path $GameDir $file))
}
$mod = [Reflection.Assembly]::LoadFrom([IO.Path]::GetFullPath($AssemblyPath))
$options = New-Object System.CodeDom.Compiler.CompilerParameters
$options.GenerateInMemory = $true
foreach ($file in @('Engine.dll', 'EntitySystem.dll', 'Survivalcraft.exe', 'LiteNetLib.dll')) {
    [void]$options.ReferencedAssemblies.Add((Join-Path $GameDir $file))
}
foreach ($file in @('System.dll', 'System.Core.dll', 'System.Xml.dll')) {
    [void]$options.ReferencedAssemblies.Add($file)
}
$compiler = New-Object Microsoft.CSharp.CSharpCodeProvider
$sources = @((Join-Path $root 'tests/SCIEPort.Duat.NativeTests/DuatNativeProbe.cs'))
$compiled = $compiler.CompileAssemblyFromFile($options, $sources)
if ($compiled.Errors.HasErrors) { throw (($compiled.Errors | ForEach-Object ToString) -join "`n") }
$csvText = [IO.File]::ReadAllText($csvPath, [Text.Encoding]::UTF8)
$probe = $compiled.CompiledAssembly.GetType('DuatNativeProbe', $true)
$probe.GetMethod('Run').Invoke($null, @($mod, $csvText))
