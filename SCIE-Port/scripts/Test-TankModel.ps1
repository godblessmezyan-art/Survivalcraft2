[CmdletBinding()]
param([Parameter(Mandatory)][string]$GameDir)

$ErrorActionPreference = 'Stop'
$assets = Join-Path (Split-Path -Parent $PSScriptRoot) 'src/SCIEPort/Assets'
$modelPath = Join-Path $assets 'Models/T34Tank.dae'
[xml]$doc = [IO.File]::ReadAllText($modelPath)
$ns = New-Object Xml.XmlNamespaceManager($doc.NameTable)
$ns.AddNamespace('c', $doc.DocumentElement.NamespaceURI)
if ($doc.COLLADA.asset.up_axis -ne 'Y_UP') { throw 'T34Tank must use Y_UP.' }

$triangles = 0
foreach ($geometry in $doc.SelectNodes('//c:geometry', $ns)) {
    $inputNode = $geometry.SelectSingleNode('c:mesh/c:triangles', $ns)
    $inputs = @($inputNode.SelectNodes('c:input', $ns) | Sort-Object { [int]$_.offset })
    if (($inputs.semantic -join ',') -ne 'VERTEX,NORMAL,TEXCOORD' -or ($inputs.offset -join ',') -ne '0,1,2') {
        throw "Missing interleaved position/normal/UV inputs in $($geometry.name)."
    }
    $limits = @()
    foreach ($input in $inputs) {
        $id = $input.source.TrimStart('#')
        if ($input.semantic -eq 'VERTEX') {
            $id = $geometry.SelectSingleNode("c:mesh/c:vertices[@id='$id']/c:input[@semantic='POSITION']", $ns).source.TrimStart('#')
        }
        $source = $geometry.SelectSingleNode("c:mesh/c:source[@id='$id']", $ns)
        $accessor = $source.technique_common.accessor
        $values = $source.float_array.InnerText.Split(' ')
        if ($values.Count -ne [int]$accessor.count * [int]$accessor.stride) { throw "Invalid $id count." }
        if ($input.semantic -eq 'TEXCOORD') {
            foreach ($coordinate in $values) {
                $v = [double]::Parse($coordinate, [Globalization.CultureInfo]::InvariantCulture)
                if (-not ($v -gt 0 -and $v -lt 1)) { throw "UV outside padded atlas in $id." }
            }
        }
        $limits += [int]$accessor.count
    }
    $indices = $inputNode.p.Split(' ')
    $count = [int]$inputNode.GetAttribute('count')
    if ($count -le 0 -or $indices.Count -ne 9*$count) { throw "Invalid triangle count in $($geometry.name)." }
    for ($i=0; $i -lt $indices.Count; $i++) {
        $index = [int]$indices[$i]
        if ($index -lt 0 -or $index -ge $limits[$i%3]) { throw "Index outside source in $($geometry.name)." }
    }
    $triangles += $count
}
if ($triangles -gt 3200) { throw "Tank exceeds mobile budget with $triangles triangles." }

$engine = [Reflection.Assembly]::LoadFrom((Join-Path $GameDir 'Engine.dll'))
$load = $engine.GetType('Engine.Media.ModelData', $true).GetMethod('Load', [Type[]]@([IO.Stream]))
$stream = [IO.File]::OpenRead($modelPath)
try { $model = $load.Invoke($null, @($stream)) } finally { $stream.Dispose() }
$names = @('TankHull','TankTurret','TankGun')
if ($model.Bones.Count -ne 3 -or $model.Meshes.Count -ne 3) { throw 'Expected one mesh per animated tank bone.' }
$translations = @(@(0,0,0), @(0,1.242,0), @(0,.324,-.7425))
[xml]$database = [IO.File]::ReadAllText((Join-Path $assets 'Database/Tanks.xdb'))
$body = $database.SelectSingleNode("//EntityTemplate[@Name='SCIEPortT34Tank']/MemberComponentTemplate[@Name='Body']/Parameter[@Name='BoxSize']")
$box = $body.Value.Split(',') | ForEach-Object { [double]::Parse($_,[Globalization.CultureInfo]::InvariantCulture) }
$offset = @(0,0,0)
for ($i=0; $i -lt $names.Count; $i++) {
    $bone = $model.Bones[$i]
    if ($bone.Name -ne $names[$i] -or $bone.ParentBoneIndex -ne ($i-1)) { throw 'Tank bone hierarchy changed.' }
    $matrix = $bone.Transform
    $expected = $translations[$i]
    if ([math]::Abs($matrix.M41-$expected[0]) -gt .00001 -or
        [math]::Abs($matrix.M42-$expected[1]) -gt .00001 -or
        [math]::Abs($matrix.M43-$expected[2]) -gt .00001) { throw "Unexpected $($bone.Name) pivot." }
    for ($j=0; $j -lt 3; $j++) { $offset[$j] += $expected[$j] }
    $meshes = @($model.Meshes | Where-Object { $_.ParentBoneIndex -eq $i })
    if ($meshes.Count -ne 1 -or $meshes[0].MeshParts.Count -ne 1) { throw "Incorrect batching for $($bone.Name)." }
    $bounds = $meshes[0].BoundingBox
    if ($bounds.Min.X+$offset[0] -lt -$box[0]/2 -or $bounds.Max.X+$offset[0] -gt $box[0]/2 -or
        $bounds.Min.Y+$offset[1] -lt 0 -or $bounds.Max.Y+$offset[1] -gt $box[1] -or
        $bounds.Min.Z+$offset[2] -lt -$box[2]/2 -or $bounds.Max.Z+$offset[2] -gt $box[2]/2) {
        throw "$($bone.Name) exceeds the resting tank body."
    }
    if ($bone.Name -eq 'TankGun' -and [math]::Abs($bounds.Min.Z + 2.133) -gt .00001) { throw 'Visible muzzle no longer matches the gun pivot and barrel length.' }
}
Add-Type -AssemblyName System.Drawing
$bitmap = [Drawing.Bitmap]::FromFile((Join-Path $assets 'Textures/T34Tank.png'))
try {
    if ($bitmap.Width -ne 128 -or $bitmap.Height -ne 128) { throw 'Expected a 128x128 tank atlas.' }
    $colors = New-Object 'System.Collections.Generic.HashSet[int]'
    for ($y=0; $y -lt $bitmap.Height; $y++) {
        for ($x=0; $x -lt $bitmap.Width; $x++) {
            $pixel = $bitmap.GetPixel($x,$y)
            if ($pixel.A -ne 255) { throw "Transparent tank texel at $x,$y." }
            [void]$colors.Add($pixel.ToArgb())
        }
    }
    if ($colors.Count -le 12) { throw 'Tank atlas has lost its textured material regions.' }
} finally { $bitmap.Dispose() }
Write-Host "T34Tank target Engine import passed: 3 bones, 3 meshes, $triangles triangles, 128x128 opaque atlas."
