param(
    [Parameter(Mandatory=$true)][string] $GameDir,
    [Parameter(Mandatory=$true)][string] $AssemblyPath,
    [Parameter(Mandatory=$true)][string] $Output
)

$ErrorActionPreference = 'Stop'
foreach ($file in @('Engine.dll', 'EntitySystem.dll', 'Survivalcraft.exe')) {
    [void][Reflection.Assembly]::LoadFrom((Join-Path $GameDir $file))
}
$assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $AssemblyPath).Path)
$geometry = $assembly.GetType('SCIEPort.Features.Architecture.ArchitectureGeometry', $true)
$build = $geometry.GetMethod('Build', [Reflection.BindingFlags]'Static, NonPublic')
$rules = $assembly.GetType('SCIEPort.Features.Architecture.ArchitectureRules', $true)
$variants = $rules.GetMethod('Variants', [Reflection.BindingFlags]'Static, NonPublic')
$instance = [Reflection.BindingFlags]'Instance, NonPublic'
$catalogPath = Join-Path $PSScriptRoot '../docs/azure-blueprint-capabilities.json'
$catalog = Get-Content -Raw -LiteralPath $catalogPath | ConvertFrom-Json
$samples = foreach ($entry in (@($catalog.blocks) + @($catalog.manualOnly | Where-Object { $null -ne $_ }))) {
    $count = $variants.Invoke($null, @([int]$entry.id))
    for ($variant = 0; $variant -lt $count; $variant++) {
        $data = [int]$variant * 8
        $shape = $build.Invoke($null, @([int]$entry.id, $data))
        $parts = foreach ($name in @('Opaque', 'Glass')) {
            $mesh = $shape.GetType().GetField($name, $instance).GetValue($shape)
            $vertices = for ($i = 0; $i -lt $mesh.Vertices.Count; $i++) {
                $v = $mesh.Vertices.Array[$i]
                ,@($v.Position.X, $v.Position.Y, $v.Position.Z, [int]$v.Color.R, [int]$v.Color.G, [int]$v.Color.B, [int]$v.Color.A)
            }
            $indices = for ($i = 0; $i -lt $mesh.Indices.Count; $i++) { [int]$mesh.Indices.Array[$i] }
            @{ vertices = @($vertices); indices = @($indices) }
        }
        @{ id = [int]$entry.id; data = $data; parts = @($parts) }
    }
}
$document = @{
    assemblySha256 = (Get-FileHash -LiteralPath $AssemblyPath -Algorithm SHA256).Hash.ToLowerInvariant()
    samples = @($samples)
}
$document | ConvertTo-Json -Depth 8 -Compress | Set-Content -LiteralPath $Output -Encoding UTF8
