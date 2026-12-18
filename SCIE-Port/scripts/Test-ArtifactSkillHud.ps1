param([Parameter(Mandatory)][string]$GameDir, [Parameter(Mandatory)][string]$Package)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$dir = Join-Path $root 'docs/assets/artifact-skills'
$spec = Get-Content -LiteralPath (Join-Path $dir 'icons.json') -Raw -Encoding UTF8 | ConvertFrom-Json
if (!(Test-Path -LiteralPath (Join-Path $dir $spec.prompt) -PathType Leaf) -or
    (Get-FileHash -LiteralPath (Join-Path $dir $spec.source)).Hash -ne $spec.sourceSha256 -or
    (Get-FileHash -LiteralPath (Join-Path $root ('src/SCIEPort/' + $spec.asset))).Hash -ne $spec.assetSha256) {
    throw 'Artifact skill artwork does not match its image_gen provenance.'
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
$engine = [Reflection.Assembly]::LoadFrom((Join-Path $GameDir 'Engine.dll'))
$load = $engine.GetType('Engine.Media.Image', $true).GetMethod('Load', [Type[]]@([IO.Stream]))
$zip = [IO.Compression.ZipFile]::OpenRead($Package)
try {
    $entry = $zip.GetEntry($spec.asset)
    if (!$entry) { throw 'Missing shared artifact skill atlas.' }
    $stream = $entry.Open()
    $sha = [Security.Cryptography.SHA256]::Create()
    try { $hash = [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-', '') }
    finally { $stream.Dispose(); $sha.Dispose() }
    if ($hash -ne $spec.assetSha256) { throw 'Packaged artifact skill atlas differs from source.' }

    $dll = [IO.MemoryStream]::new()
    $stream = $zip.GetEntry('SCIEPort.dll').Open()
    try {
        $stream.CopyTo($dll)
        $mod = [Reflection.Assembly]::Load($dll.ToArray())
    } finally { $stream.Dispose(); $dll.Dispose() }
    $names = [Enum]::GetNames($mod.GetType('SCIEPort.Features.Artifacts.SkillIcon', $true))
    if ($names.Count -ne 23 -or ($names -join ',') -cne ($spec.icons -join ',')) {
        throw 'The compiled icon order differs from the reviewed atlas.'
    }
} finally { $zip.Dispose() }

$stream = [IO.File]::OpenRead((Join-Path $root ('src/SCIEPort/' + $spec.asset)))
try { $atlas = $load.Invoke($null, @($stream)) } finally { $stream.Dispose() }
if ($atlas.Width -ne 512 -or $atlas.Height -ne 768) { throw 'Expected a 4x6 skill atlas.' }
for ($i = 0; $i -lt $names.Count; $i++) {
    $x = [int](($i % $spec.columns) * $spec.cell)
    $y = [int]([Math]::Floor($i / $spec.columns) * $spec.cell)
    if ($atlas.GetPixel(($x + 64), ($y + 64)).A -lt 200 -or
        $atlas.GetPixel($x, $y).A -gt 8 -or $atlas.GetPixel(($x + 127), ($y + 127)).A -gt 8) {
        throw "Skill atlas alpha mismatch at $($names[$i])."
    }
}
Write-Host 'Artifact skills: 23 icons, source, compiled order, native PNG import and packaged bytes verified.'
