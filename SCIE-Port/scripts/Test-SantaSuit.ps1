# Called by Test-SantaVisit in its isolated native process, before the cargo rolls.
param([Reflection.Assembly]$Mod, [string]$Assets, [Xml.Linq.XElement]$NativeClothes, [hashtable]$Models)
$ErrorActionPreference = 'Stop'
$static = [Reflection.BindingFlags]'NonPublic,Static'
$type = $Mod.GetType('SCIEPort.Features.Santa.SantaSuit', $true)
$maskOf = $type.GetMethod('WornParts', $static)
$entries = @($NativeClothes.Descendants('ClothingData'))
if (!$entries.Count -or @($entries | Where-Object { [int]$_.Attribute('Index').Value -in (204..207) }).Count) {
    throw 'Native clothing index collision or missing game data.'
}
foreach ($file in @('FourSaints.clo', 'SantaSuit.clo')) {
    $stream = [IO.File]::OpenRead((Join-Path $Assets $file))
    try { [ModsManager]::CombineClo($NativeClothes, $stream) } finally { $stream.Dispose() }
}
$merged = @($NativeClothes.Descendants('ClothingData') | Where-Object { [int]$_.Attribute('Index').Value -ge 200 })
if (($merged | ForEach-Object { $_.Attribute('Index').Value }) -join ',' -ne '200,201,202,203,204,205,206,207') {
    throw 'Native clothing merge lost a set or introduced duplicate pieces.'
}
$clothing = [Activator]::CreateInstance($Mod.GetType('SCIEPort.Features.FourSaints.ClothingBlock', $true))
$clothing.BlockIndex = 203
[Game.BlocksManager]::Blocks[203] = $clothing
$cache = [Game.ContentManager].GetField('Caches', $static).GetValue($null)
foreach ($item in $merged) {
    $texture = $item.Attribute('TextureName').Value
    $stream = [IO.File]::OpenRead((Join-Path $Assets "$texture.png"))
    try { $image = [Engine.Media.Image]::Load($stream) } finally { $stream.Dispose() }
    if ($image.Width -ne 64 -or $image.Height -ne 64) { throw "Invalid clothing UV size for $texture." }
    # Headless: the image is decoded above. Substitute only the GPU handle in the asset cache.
    $textures = [Collections.Generic.List[object]]::new()
    $textures.Add([Runtime.Serialization.FormatterServices]::GetUninitializedObject([Engine.Graphics.Texture2D]))
    $cache[$texture] = $textures
    $clothing.LoadClothingData($item)
}
$preserved = $clothing.m_clothingData[204]
$clothing.m_clothingData[205] = $null
$stream = [IO.File]::OpenRead((Join-Path $Assets 'SantaSuit.clo'))
try { $type.GetMethod('FillMissing',$static).Invoke($null,@($clothing,$stream)) } finally { $stream.Dispose() }
if (![object]::ReferenceEquals($preserved,$clothing.m_clothingData[204])) { throw 'Fallback replaced an existing garment.' }

$wearer = [Game.ComponentClothing]::new()
$wearer.m_componentBody = [Game.ComponentBody]::new()
$slots = [Game.ClothingSlot[]]@('Head','Torso','Legs','Feet')
$creative = @($clothing.GetCreativeValues())
if ($creative.Count -ne 8) { throw 'Expected one creative value per special garment.' }
foreach ($i in 0..3) {
    $slot = $slots[$i]
    $wearer.m_clothes[$slot] = [Collections.Generic.List[int]]::new()
    $value = [Game.Terrain]::MakeBlockValue(203,0,204+$i)
    $spec = $clothing.GetClothingData([Game.Terrain]::ExtractData($value))
    if (!$spec -or $spec.Slot -ne $slot -or !$spec.IsOuter -or $spec.CanBeDyed -or $spec.Layer -ne 10 -or
        $spec.PlayerLevelRequired -ne 1 -or $spec.MovementSpeedFactor -ne 1 -or $spec.SteedMovementSpeedFactor -ne 1 -or
        $spec.Insulation -le 0 -or $spec.Sturdiness -le 0 -or $spec.ArmorProtection -ge 1 -or
        $creative -notcontains $value -or $clothing.GetCategory($value) -ne 'SCIEPort.Gear') {
        throw "Unexpected Santa registration for $slot."
    }
}
foreach ($mask in 0..15) {
    foreach ($i in 0..3) {
        $slot = $slots[$i]
        $value = $clothing.SetDamage([Game.Terrain]::MakeBlockValue(203,0,204+$i),8)
        $other = [Game.Terrain]::MakeBlockValue(203,0,200+$i)
        $wearer.SetClothes($slot,[int[]]@())
        if (!$wearer.CanWearClothing($value)) { throw "Cannot equip $slot." }
        if ($mask -band (1 -shl $i)) {
            $processed = $remainder = 0
            if ($wearer.GetSlotProcessCapacity([int]$slot,$value) -ne 1) { throw "Rejected $slot." }
            $wearer.ProcessSlotItems($null,0,[int]$slot,$value,1,1,[ref]$processed,[ref]$remainder)
        }
        else { $wearer.SetClothes($slot,[int[]]@($other)) }
        if ($wearer.CanWearClothing($other) -or $wearer.CanWearClothing($value)) { throw 'Same-layer items stacked.' }
    }
    if ($maskOf.Invoke($null,@($wearer)) -ne $mask) { throw "Wrong visible Santa pieces for mask $mask." }
}
foreach ($slot in $slots) {
    if ($wearer.RemoveNetSlotItems([int]$slot,1) -ne 1) { throw "Could not unequip $slot." }
}
if ($maskOf.Invoke($null,@($wearer)) -ne 0) { throw 'Unequipped clothing still visible.' }
$file = [IO.File]::OpenRead((Join-Path $Assets 'Models/SantaSuit.dae'))
try { $model = [Engine.Media.ModelData]::Load($file) } finally { $file.Dispose() }
$groups = @($model.Meshes | ForEach-Object { $model.Bones[$_.ParentBoneIndex].Name } | Sort-Object)
if ($model.Bones.Count -ne 8 -or $groups -join ',' -ne 'Body,Boot1,Boot2,Hand1,Hand2,Head,Leg1,Leg2') {
    throw 'Unexpected Santa attachment groups.'
}
$triangles = 0
foreach ($mesh in $model.Meshes) {
    $name = $model.Bones[$mesh.ParentBoneIndex].Name
    if ($mesh.MeshParts.Count -ne 1 -or $mesh.MeshParts[0].IndicesCount -le 0) { throw "Missing $name triangles." }
    $triangles += $mesh.MeshParts[0].IndicesCount / 3
    $box = $mesh.BoundingBox
    if ($name -like 'Boot*' -and ([math]::Abs($box.Min.Y + .712) -gt .01 -or $box.Max.Y -gt -.4)) {
        throw 'Boot clearance or ground contact changed.'
    }
    if (($name -match '^(Boot|Leg)1$' -and $box.Max.X -ge .0155) -or
        ($name -match '^(Boot|Leg)2$' -and $box.Min.X -le -.0155)) { throw 'Legs cross the resting midline.' }
}
if ($triangles -gt 3600) { throw 'Santa suit exceeds the mobile triangle budget.' }
# Instantiate the compiled binding against the actual four rest poses, without uploading GPU buffers.
$bindingType = $Mod.GetType('SCIEPort.Features.Santa.SantaSuitRenderer+Binding',$true)
$instance = [Reflection.BindingFlags]'Instance,NonPublic'
foreach ($name in $Models.Keys) {
    $rig = [Engine.Graphics.Model]::new()
    foreach ($bone in $Models[$name].Bones) {
        $parent = if ($bone.ParentBoneIndex -ge 0) { $rig.Bones[$bone.ParentBoneIndex] }
        [void]$rig.NewBone($bone.Name,$bone.Transform,$parent)
    }
    $binding = [Activator]::CreateInstance($bindingType,$instance,$null,@($rig),$null)
    $indices = $bindingType.GetField('Indices',$instance).GetValue($binding)
    $corrections = $bindingType.GetField('Corrections',$instance).GetValue($binding)
    $bind = [Engine.Matrix[]]::new($rig.Bones.Count)
    $rig.CopyAbsoluteBoneTransformsTo($bind)
    foreach ($i in 0..5) {
        if ($indices[$i] -lt 0) { throw "Missing binding $name/$i." }
        $world = $corrections[$i] * $bind[$indices[$i]]
        if ($world.Up.Y -lt .93 -or $world.Up.Y -gt 1.01) { throw "Wrong vertical scale $name/$i." }
        if ($i -in 2,3 -and ($world.Translation.Y -lt 1.15 -or $world.Translation.Y -gt 1.27 -or
            [math]::Abs($world.Translation.X) -lt .15)) { throw "Sleeve misplaced: $name/$i." }
        if ($i -in 4,5) {
            $foot = [Engine.Vector3]::Transform([Engine.Vector3]::new(0,-.716,0),$world)
            if ([math]::Abs($foot.Y) -gt .01) { throw "Boot above or below ground: $name/$i." }
        }
    }
    $rig.Dispose()
}
$file = [IO.File]::OpenRead((Join-Path $Assets 'Textures/SantaSuit.png'))
try { $atlas = [Engine.Media.Image]::Load($file) } finally { $file.Dispose() }
if ($atlas.Width -ne 128 -or $atlas.Height -ne 128) { throw 'Invalid Santa material atlas.' }
# Recreate Model.Initialize's source buffers from ModelData without allocating a graphics device.
$rig = [Engine.Graphics.Model]::new()
foreach ($bone in $model.Bones) {
    $parent = if ($bone.ParentBoneIndex -ge 0) { $rig.Bones[$bone.ParentBoneIndex] }
    [void]$rig.NewBone($bone.Name,$bone.Transform,$parent)
}
foreach ($mesh in $model.Meshes) {
    $group = $rig.NewMesh($mesh.Name,$rig.Bones[$mesh.ParentBoneIndex],$mesh.BoundingBox)
    $rig.AddMesh($group)
    foreach ($part in $mesh.MeshParts) {
        $data = $model.Buffers[$part.BuffersDataIndex]
        $vb = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([Engine.Graphics.VertexBuffer])
        $ib = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([Engine.Graphics.IndexBuffer])
        [Engine.Graphics.VertexBuffer].GetProperty('VertexDeclaration').SetValue($vb,$data.VertexDeclaration)
        [Engine.Graphics.VertexBuffer].GetProperty('VerticesCount').SetValue($vb,[int]($data.Vertices.Length/$data.VertexDeclaration.VertexStride))
        [Engine.Graphics.IndexBuffer].GetProperty('IndicesCount').SetValue($ib,[int]($data.Indices.Length/2))
        $vb.Tag = $data.Vertices
        $ib.Tag = $data.Indices
        [void]$group.NewMeshPart($vb,$ib,$part.StartIndex,$part.IndicesCount,$part.BoundingBox)
    }
}
$modelsInCache = [Collections.Generic.List[object]]::new()
$modelsInCache.Add($rig)
$cache['Models/SantaSuit'] = $modelsInCache
$cache['Textures/SantaSuit'] = $textures
$renderer = $Mod.GetType('SCIEPort.Features.Santa.SantaSuitRenderer',$true)
if (!$renderer.GetMethod('EnsureMeshes',$static).Invoke($null,@())) { throw 'Actual icon and wearable geometry build failed.' }
$icons = $renderer.GetField('icons',$static).GetValue($null)
$pieces = $renderer.GetField('pieces',$static).GetValue($null)
if ($icons.Count -ne 4 -or $pieces.Count -ne 8) { throw 'Wrong clothing mesh count.' }
foreach ($i in 0..3) {
    $expected = 0
    foreach ($j in @(@(0),@(1,2,3),@(4,5),@(6,7))[$i]) { $expected += $pieces[$j].Indices.Count }
    if ($icons[$i].Indices.Count -ne $expected -or !$expected) { throw "Missing icon geometry $i." }
}
$renderer.GetMethod('Reset',$static).Invoke($null,@())
if ($renderer.GetField('icons',$static).GetValue($null) -or $renderer.GetField('pieces',$static).GetValue($null)) {
    throw 'World reset did not release Santa meshes.'
}
Write-Host 'Santa wearables: actual BlockMesh assembly for 4 icons, 8 clothing groups and reset passed.'
Write-Host "Santa suit: 16 masks, real native clothing merge, fallback, durability, 8 groups / $triangles triangles. GPU draws pending."
