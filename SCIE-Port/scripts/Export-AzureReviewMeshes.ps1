param(
    [Parameter(Mandatory=$true)][string] $GameDir,
    [Parameter(Mandatory=$true)][string] $AssemblyPath,
    [Parameter(Mandatory=$true)][string] $Output,
    [switch] $IncludeInteriorFurniture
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
$catalog = Get-Content -Raw -Encoding UTF8 -LiteralPath $catalogPath | ConvertFrom-Json

function Read-MeshPart($mesh) {
    $vertices = for ($i = 0; $i -lt $mesh.Vertices.Count; $i++) {
        $v = $mesh.Vertices.Array[$i]
        ,@($v.Position.X, $v.Position.Y, $v.Position.Z, [int]$v.Color.R, [int]$v.Color.G, [int]$v.Color.B, [int]$v.Color.A)
    }
    $indices = for ($i = 0; $i -lt $mesh.Indices.Count; $i++) { [int]$mesh.Indices.Array[$i] }
    @{ vertices = @($vertices); indices = @($indices) }
}

$architectureIds = @($catalog.blocks.id) + @($catalog.manualOnly | ForEach-Object { $_.id })
if ($IncludeInteriorFurniture) { $architectureIds += 1020 } # AncientTelescopeBlock
$samples = foreach ($id in $architectureIds) {
    $count = $variants.Invoke($null, @([int]$id))
    for ($variant = 0; $variant -lt $count; $variant++) {
        $data = [int]$variant * 8
        $shape = $build.Invoke($null, @([int]$id, $data))
        $parts = foreach ($name in @('Opaque', 'Glass')) {
            Read-MeshPart ($shape.GetType().GetField($name, $instance).GetValue($shape))
        }
        @{ id = [int]$id; data = $data; parts = @($parts) }
    }
}
if ($IncludeInteriorFurniture) {
    $books = $assembly.GetType('SCIEPort.Features.Home.BookshelfGeometry', $true)
    $buildBook = $books.GetMethod('Build', [Reflection.BindingFlags]'Static, NonPublic')
    $homeRules = $assembly.GetType('SCIEPort.Features.Home.HomeRules', $true)
    $homeVariants = $homeRules.GetMethod('VariantCount', [Reflection.BindingFlags]'Static, NonPublic')
    $samples += foreach ($id in @(973, 976)) { # BookshelfBlock, BookPileBlock
        $count = $homeVariants.Invoke($null, @([int]$id))
        for ($variant = 0; $variant -lt $count; $variant++) {
            $data = [int]$variant * 8
            $part = Read-MeshPart ($buildBook.Invoke($null, @([int]$id, $data, [int]0)))
            @{ id = $id; data = $data; parts = @($part, @{ vertices = @(); indices = @() }) }
        }
    }
}
$document = @{
    assemblySha256 = (Get-FileHash -LiteralPath $AssemblyPath -Algorithm SHA256).Hash.ToLowerInvariant()
    samples = @($samples)
}
$document | ConvertTo-Json -Depth 8 -Compress | Set-Content -LiteralPath $Output -Encoding UTF8
