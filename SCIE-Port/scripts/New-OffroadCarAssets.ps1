[CmdletBinding()]
param(
    [string]$ProjectRoot = $(Split-Path -Parent $PSScriptRoot),
    [string]$Python = 'python',
    [string]$PreviewDir
)

$ErrorActionPreference = 'Stop'
$arguments = @((Join-Path $PSScriptRoot 'New-OffroadCarAssets.py'), $ProjectRoot)
if ($PreviewDir) { $arguments += @('--preview', $PreviewDir) }
& $Python @arguments
if ($LASTEXITCODE -ne 0) { throw 'Off-road car asset generation failed.' }
