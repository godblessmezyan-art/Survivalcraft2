[CmdletBinding()]
param([Parameter(Mandatory)][string]$GameDir)

$ErrorActionPreference = 'Stop'
$assets = Join-Path (Split-Path -Parent $PSScriptRoot) 'src/SCIEPort/Assets'
$path = Join-Path $assets 'Models/OffroadCar.dae'
[xml]$document = [IO.File]::ReadAllText($path)
$ns = [Xml.XmlNamespaceManager]::new($document.NameTable)
$ns.AddNamespace('c', $document.DocumentElement.NamespaceURI)
$nodes = $document.SelectNodes('//c:visual_scene//c:node', $ns)
$geometries = $document.SelectNodes('//c:geometry', $ns)
$instances = $document.SelectNodes('//c:instance_geometry', $ns)
if ($document.COLLADA.asset.up_axis -ne 'Y_UP' -or
    $document.COLLADA.asset.unit.meter -ne '1' -or
    $nodes.Count -ne 1 -or $nodes[0].name -ne 'OffroadCar' -or
    $nodes[0].matrix.InnerText -ne '1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1' -or
    $geometries.Count -ne 1 -or $instances.Count -ne 1 -or $instances[0].ParentNode -ne $nodes[0] -or
    $instances[0].url -ne ('#' + $geometries[0].id)) {
    throw 'Expected a baked Y-up OffroadCar with one root and one geometry.'
}

$mesh = $geometries[0].mesh
$sources = @{}
$culture = [Globalization.CultureInfo]::InvariantCulture
foreach ($source in $mesh.source) {
    $accessor = $source.technique_common.accessor
    $values = @($source.float_array.InnerText.Split(' ') | ForEach-Object { [double]::Parse($_, $culture) })
    if ($values.Count -ne [int]$accessor.count * [int]$accessor.stride -or
        $values.Count -ne [int]$source.float_array.GetAttribute('count') -or
        @($values | Where-Object { [double]::IsNaN($_) -or [double]::IsInfinity($_) }).Count -gt 0) {
        throw "Invalid COLLADA source $($source.id)."
    }
    $sources['#' + $source.id] = @{ Count = [int]$accessor.count; Stride = [int]$accessor.stride; Values = $values }
}
$triangleData = $mesh.triangles
$inputs = @($triangleData.input | Sort-Object { [int]$_.offset })
if (($inputs.semantic -join ',') -ne 'VERTEX,NORMAL,TEXCOORD' -or ($inputs.offset -join ',') -ne '0,1,2' -or
    $inputs[0].source -ne ('#' + $mesh.vertices.id) -or $mesh.vertices.input.semantic -ne 'POSITION') {
    throw 'OffroadCar requires independently indexed positions, normals and UVs.'
}
$streams = @($sources[$mesh.vertices.input.source], $sources[$inputs[1].source], $sources[$inputs[2].source])
if (($streams.Stride -join ',') -ne '3,3,2') { throw 'Invalid OffroadCar source strides.' }
$triangleCount = [int]$triangleData.GetAttribute('count')
$indices = @($triangleData.p.Split(' ') | ForEach-Object { [int]$_ })
if ($triangleCount -le 0 -or $triangleCount -gt 2400 -or $indices.Count -ne $triangleCount * 9) {
    throw "Invalid OffroadCar triangle budget or index count ($triangleCount triangles)."
}
for ($i = 0; $i -lt $indices.Count; $i++) {
    if ($indices[$i] -lt 0 -or $indices[$i] -ge $streams[$i % 3].Count) {
        throw "OffroadCar index $i is outside its source."
    }
}

# Resolve each UV back to its padded tile and ensure faces never cross a tile edge.
$uv = $streams[2].Values
$tiles = for ($i = 0; $i -lt $uv.Count; $i += 2) {
    $x = $uv[$i] * 128
    $y = (1 - $uv[$i + 1]) * 128
    $col = [math]::Floor($x / 32)
    $row = [math]::Floor($y / 32)
    if ($x -le 0 -or $x -ge 128 -or $y -le 0 -or $y -ge 96 -or
        ($x % 32) -lt 1.49 -or ($x % 32) -gt 30.51 -or ($y % 32) -lt 1.49 -or ($y % 32) -gt 30.51) {
        throw 'OffroadCar UV is outside the padded atlas.'
    }
    [int]($row * 4 + $col)
}
for ($i = 0; $i -lt $indices.Count; $i += 9) {
    if ($tiles[$indices[$i + 2]] -ne $tiles[$indices[$i + 5]] -or
        $tiles[$indices[$i + 2]] -ne $tiles[$indices[$i + 8]]) {
        throw 'OffroadCar triangle crosses atlas tiles.'
    }
}

[xml]$xdb = [IO.File]::ReadAllText((Join-Path $assets 'Database/OffroadVehicles.xdb'))
$size = $xdb.SelectSingleNode("//EntityTemplate[@Name='SCIEPortOffroadCar']/MemberComponentTemplate[@Name='Body']/Parameter[@Name='BoxSize']")
$box = $size.Value.Split(',') | ForEach-Object { [double]::Parse($_, $culture) }
$engine = [Reflection.Assembly]::LoadFrom((Join-Path $GameDir 'Engine.dll'))
$load = $engine.GetType('Engine.Media.ModelData', $true).GetMethod('Load', [Type[]]@([IO.Stream]))
$stream = [IO.File]::OpenRead($path)
try { $model = $load.Invoke($null, @($stream)) } finally { $stream.Dispose() }
if ($model.Bones.Count -ne 1 -or $model.Bones[0].Name -ne 'OffroadCar' -or
    $model.Meshes.Count -ne 1 -or $model.Meshes[0].ParentBoneIndex -ne 0 -or
    $model.Meshes[0].MeshParts.Count -ne 1) {
    throw 'The target Engine must import OffroadCar as one bone, mesh and mesh part.'
}
$bounds = $model.Meshes[0].BoundingBox
if ($bounds.Min.X -lt -$box[0]/2 -or $bounds.Max.X -gt $box[0]/2 -or
    $bounds.Min.Y -lt 0 -or $bounds.Min.Y -gt .03 -or $bounds.Max.Y -gt $box[1] -or
    $bounds.Min.Z -lt -$box[2]/2 -or $bounds.Max.Z -gt $box[2]/2) {
    throw 'OffroadCar geometry exceeds its XDB collision box or rides above the ground.'
}

Add-Type -AssemblyName System.Drawing
$bitmap = [Drawing.Bitmap]::FromFile((Join-Path $assets 'Textures/OffroadCar.png'))
try {
    if ($bitmap.Width -ne 128 -or $bitmap.Height -ne 128) { throw 'Expected a 128x128 OffroadCar atlas.' }
    foreach ($tile in ($tiles | Sort-Object -Unique)) {
        $tileX = ($tile % 4) * 32
        $tileY = [int][math]::Floor($tile / 4) * 32
        $colors = [Collections.Generic.HashSet[int]]::new()
        for ($y = $tileY; $y -lt $tileY + 32; $y++) {
            for ($x = $tileX; $x -lt $tileX + 32; $x++) {
                $pixel = $bitmap.GetPixel($x, $y)
                if ($pixel.A -ne 255) { throw "Transparent OffroadCar texel at $x,$y." }
                [void]$colors.Add($pixel.ToArgb())
            }
        }
        if ($colors.Count -lt 4) { throw "OffroadCar atlas tile $tile lost its texture." }
    }
}
finally { $bitmap.Dispose() }
Write-Host "OffroadCar target import passed: 1 bone, 1 mesh, 1 mesh part, $triangleCount triangles, bounds $bounds, 128x128 textured atlas."
