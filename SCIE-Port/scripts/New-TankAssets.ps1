[CmdletBinding()]
param(
    [string]$ProjectRoot = $(Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'
& python (Join-Path $PSScriptRoot 'New-TankAssets.py') $ProjectRoot
if ($LASTEXITCODE -ne 0) { throw 'Tank asset generation failed.' }
