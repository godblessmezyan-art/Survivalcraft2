param(
    [Parameter(Mandatory)][string]$GameDir,
    [Parameter(Mandatory)][string]$AssemblyPath,
    [string]$Package
)
$ErrorActionPreference = 'Stop'
$assets = Join-Path (Split-Path -Parent $PSScriptRoot) 'src/SCIEPort/Assets'
foreach ($file in @('Engine.dll', 'EntitySystem.dll', 'Survivalcraft.exe', 'LiteNetLib.dll')) {
    [void][Reflection.Assembly]::LoadFrom((Join-Path $GameDir $file))
}
$mod = [Reflection.Assembly]::LoadFrom([IO.Path]::GetFullPath($AssemblyPath))
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.Xml.Linq
$game = [Game.Block].Assembly
$decoder = $game.GetType('Game.SurvivalCraftModEntity').GetMethod('GetDecipherStream', [Reflection.BindingFlags]'NonPublic,Static')
$handle = [IO.File]::OpenRead((Join-Path $GameDir 'Content.scpak'))
try { $decoded = $decoder.Invoke($null, @($handle)) } finally { $handle.Dispose() }
$content = [IO.Compression.ZipArchive]::new($decoded, [IO.Compression.ZipArchiveMode]::Read)
try {
    $reader = [IO.StreamReader]::new($content.GetEntry('Assets/Database.xml').Open())
    try { $databaseXml = [Xml.Linq.XElement]::Parse($reader.ReadToEnd()) } finally { $reader.Dispose() }
} finally { $content.Dispose() }
foreach ($xdb in Get-ChildItem -LiteralPath (Join-Path $assets 'Database') -Filter *.xdb) {
    $stream = $xdb.OpenRead()
    try { [ModsManager]::CombineDataBase($databaseXml, $stream) } finally { $stream.Dispose() }
}
$database = [TemplatesDatabase.XmlDatabaseSerializer]::LoadDatabase($databaseXml)
$gameDatabase = [GameEntitySystem.GameDatabase]::new($database)
function Get-EffectiveTemplate($name, $recordType) {
    $values = [TemplatesDatabase.ValuesDictionary]::new()
    $values.PopulateFromDatabaseObject($database.FindDatabaseObject($name, $recordType, $true))
    return ,$values
}
$guest = Get-EffectiveTemplate 'SCIEPortWinterSanta' $gameDatabase.EntityTemplateType
$cart = Get-EffectiveTemplate 'SCIEPortWinterSleigh' $gameDatabase.EntityTemplateType
if ($guest['HumanModel']['Class'] -ne 'SCIEPort.Features.Santa.ComponentSantaModel' -or
    $guest['Rider']['Class'] -ne 'Game.ComponentRider' -or $guest['Spawn']['AutoDespawn'] -or
    $guest['Inventory']['Class'] -ne 'SCIEPort.Features.Santa.ComponentSantaEquipment' -or
    $cart['Mount']['Class'] -ne 'Game.ComponentMount' -or $cart['Spawn']['AutoDespawn'] -or
    $cart['Chest']['SlotsCount'] -ne 16 -or $cart['SimpleModel']['ModelName'] -ne 'Models/WinterSleigh') {
    throw 'Santa templates lost their effective inventory, original model, native seat or lifetime.'
}
foreach ($name in @('Project', 'GameProject')) {
    $project = Get-EffectiveTemplate $name $gameDatabase.ProjectTemplateType
    if ($project['SantaVisitBehavior']['Class'] -ne 'SCIEPort.Features.Santa.SubsystemSantaVisit') {
        throw "Santa behavior is missing in $name."
    }
}
foreach ($entry in @(@('WinterSanta', 6), @('WinterSleigh', 1))) {
    $path = Join-Path $assets ("Models/{0}.dae" -f $entry[0])
    $file = [IO.File]::OpenRead($path)
    try { $model = [Engine.Media.ModelData]::Load($file) } finally { $file.Dispose() }
    if ($model.Bones.Count -ne $entry[1] -or $model.Meshes.Count -ne $entry[1]) {
        throw "Wrong native bone or mesh count for $($entry[0])."
    }
    if ($entry[1] -eq 1) {
        $box = $cart['Body']['BoxSize']
        $bounds = $model.Meshes[0].BoundingBox
        if ($bounds.Min.Y -lt 0 -or $bounds.Min.Y -gt .03 -or $bounds.Max.Y -gt $box.Y -or
            $bounds.Min.X -lt -$box.X / 2 -or $bounds.Max.X -gt $box.X / 2 -or
            $bounds.Min.Z -lt -$box.Z / 2 -or $bounds.Max.Z -gt $box.Z / 2) {
            throw 'Sleigh geometry crosses the native collision box.'
        }
    }
}

$bell = [IO.File]::OpenRead((Join-Path $assets 'Audio/SCIESantaBell.wav'))
try { $sound = [Engine.Media.SoundData]::Load($bell) } finally { $bell.Dispose() }
if ($sound.ChannelsCount -ne 1 -or $sound.SamplingFrequency -ne 22050 -or $sound.Data.Length -ne 34177) {
    throw 'Santa bell did not decode as the authored 1.55-second PCM signal.'
}
$cartType = $mod.GetType('SCIEPort.Features.Santa.ComponentWinterSleigh', $true)
$cartMotion = [Activator]::CreateInstance($cartType)
$member = [Reflection.BindingFlags]'Instance,NonPublic'
$cartType.GetProperty('Landing', $member).SetValue($cartMotion, [Engine.Vector3]::new(11, 70, -7))
$cartType.GetProperty('Forward', $member).SetValue($cartMotion, -[Engine.Vector3]::UnitZ)
$positionAt = $cartType.GetMethod('PositionAt', $member)
$approach = $positionAt.Invoke($cartMotion, @([single]0, $false))
$landing = $positionAt.Invoke($cartMotion, @([single]1, $false))
$departure = $positionAt.Invoke($cartMotion, @([single]1, $true))
if ([Math]::Abs($approach.Y - 75.6) -gt .001 -or [Math]::Abs($departure.Y - 75.6) -gt .001 -or
    $approach.Z -ne 16 -or $departure.Z -ne -30 -or $landing.Y -ne 70 -or $landing.Z -ne -7) {
    throw 'Sleigh flight changed its bounded approach, touchdown or departure endpoints.'
}

$flags = [Reflection.BindingFlags]'Static,NonPublic'
$roll = $mod.GetType('SCIEPort.Features.Santa.SantaGifts', $true).GetMethod('Create', $flags)
$random = [Random]::new(54021)
$rich = @([Game.DiamondChunkBlock]::Index, [Game.DiamondAxeBlock]::Index, [Game.DiamondPickaxeBlock]::Index,
    [Game.IronIngotBlock]::Index, [Game.CopperIngotBlock]::Index)
$jackpots = 0
for ($i = 0; $i -lt 1000; $i++) {
    $gifts = @($roll.Invoke($null, @($random)))
    $ids = @($gifts | ForEach-Object { [Game.Terrain]::ExtractContents($_.Item1) })
    if ($gifts.Count -lt 8 -or $gifts.Count -gt 12 -or @($ids | Sort-Object -Unique).Count -ne $ids.Count -or
        @($ids | Where-Object { $rich -contains $_ }).Count -ne 2 -or @($gifts | Where-Object Item2 -le 0).Count -ne 0) {
        throw 'Santa cargo lost its generous minimum, distinct slots or positive counts.'
    }
    if ($ids -contains 925 -or $ids -contains 947) { $jackpots++ }
}
if ($jackpots -lt 65 -or $jackpots -gt 140) { throw "Unexpected jackpot distribution: $jackpots/1000." }

$inventory = [Activator]::CreateInstance($mod.GetType('SCIEPort.Features.Santa.ComponentSantaCargo', $true))
foreach ($index in 1..16) { $inventory.m_slots.Add([Game.ComponentInventoryBase+Slot]::new()) }
$inventory.m_slots[0].Value = [Game.Terrain]::MakeBlockValue([Game.IronIngotBlock]::Index)
$inventory.m_slots[0].Count = 10
$inventory.RemoveSlotItems(0, 10) | Out-Null
$inventory.AddSlotItems(1, $inventory.GetSlotValue(0), 4)
if ($inventory.GetSlotCount(0) -ne 10 -or $inventory.GetSlotCount(1) -ne 0) {
    throw 'Generic inventory mutation can bypass the authorized reward request.'
}
$iron = [Game.IronIngotBlock]::new()
$iron.BlockIndex = [Game.IronIngotBlock]::Index
$iron.MaxStacking = 8
[Game.BlocksManager]::Blocks[$iron.BlockIndex] = $iron
$receiver = [Game.ComponentChest]::new()
$receiver.m_slots.Add([Game.ComponentInventoryBase+Slot]::new())
$move = $inventory.GetType().GetMethod('MoveGift', [Reflection.BindingFlags]'Instance,NonPublic')
$value = $inventory.GetSlotValue(0)
if (-not $move.Invoke($inventory, @($receiver, 0, $value)) -or $receiver.GetSlotCount(0) -ne 8 -or
    $inventory.GetSlotCount(0) -ne 2 -or $move.Invoke($inventory, @($receiver, 0, $value))) {
    throw 'Santa cargo transfer did not preserve the remainder after a full backpack.'
}
$second = [Game.ComponentChest]::new()
$second.m_slots.Add([Game.ComponentInventoryBase+Slot]::new())
$move.Invoke($inventory, @($second, 0, $value)) | Out-Null
$move.Invoke($inventory, @($second, 0, $value)) | Out-Null
if ($second.GetSlotCount(0) -ne 2 -or $inventory.GetSlotCount(0) -ne 0) {
    throw 'Shared last-slot transfer or replay produced extra items.'
}

$block = $mod.GetType('SCIEPort.Features.Santa.SantaEggBlock', $true)
$id = $block.GetField('Index').GetRawConstantValue()
$egg = [Activator]::CreateInstance($block)
$egg.BlockIndex = $id
$value = [Game.Terrain]::MakeBlockValue($id)
if ($egg.GetTextureSlotCount($value) -ne 1 -or $egg.GetFaceTextureSlot(-1, $value) -ne 0) {
    throw 'Santa egg must draw the full standalone PNG, not a tile of a block atlas.'
}
$eggFile = [IO.File]::OpenRead((Join-Path $assets 'Textures/SantaEgg.png'))
try { $eggImage = [Engine.Media.Image]::Load($eggFile) } finally { $eggFile.Dispose() }
if ($eggImage.Width -ne 64 -or $eggImage.Height -ne 64 -or $eggImage.GetPixel(32, 32).A -eq 0) {
    throw 'Santa egg PNG has lost its visible center.'
}

$terrain = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([Game.SubsystemTerrain])
$map = [Game.Terrain]::new()
[Game.SubsystemTerrain].GetProperty('Terrain').SetValue($terrain, $map)
$visit = [Activator]::CreateInstance($mod.GetType('SCIEPort.Features.Santa.SubsystemSantaVisit', $true))
$visit.GetType().GetField('terrain', $member).SetValue($visit, $terrain)
$visit.GetType().GetField('bodies', $member).SetValue($visit, [Game.SubsystemBodies]::new())
$tryLanding = $visit.GetType().GetMethod('TryLanding', $member)
$checkFlight = $visit.GetType().GetMethod('FlightClear', $member)
$air = [Game.AirBlock]::new()
$air.IsCollidable = $false
[Game.BlocksManager]::Blocks[[Game.AirBlock]::Index] = $air
[Game.BlocksManager]::Blocks[[Game.GraniteBlock]::Index] = [Game.GraniteBlock]::new()
try {
    for ($z = -2; $z -le 2; $z++) { $map.AllocateChunk(0, $z).State = [Game.TerrainChunkState]::Valid }
    for ($x = 5; $x -le 11; $x++) {
        for ($z = 6; $z -le 10; $z++) {
            $map.SetCellValueFast($x, 62, $z, [Game.GraniteBlock]::Index)
        }
    }
    [object[]]$landingArgs = @([Engine.Point3]::new(8, 62, 8), [Engine.Vector3]::Zero)
    if (!$tryLanding.Invoke($visit, $landingArgs) -or [Math]::Abs($landingArgs[1].Y - 63.045) -gt .001 -or
        !$checkFlight.Invoke($visit, @($landingArgs[1], [Engine.Vector3]::UnitZ))) {
        throw 'Flat ground does not admit the original route and manual placement.'
    }
    for ($x = 5; $x -le 11; $x++) {
        for ($z = 6; $z -le 10; $z++) {
            $map.SetCellValueFast($x, 66, $z, [Game.GraniteBlock]::Index)
        }
    }
    if (!$tryLanding.Invoke($visit, $landingArgs) -or $checkFlight.Invoke($visit, @($landingArgs[1], [Engine.Vector3]::UnitZ))) {
        throw 'Under a roof, manual placement should use the clicked floor and airborne travel should be blocked.'
    }
    $map.SetCellValueFast(8, 64, 8, [Game.GraniteBlock]::Index)
    if ($tryLanding.Invoke($visit, $landingArgs)) { throw 'Manual placement would intersect a solid block.' }
} finally { $map.Dispose() }

foreach ($type in @($game.GetTypes()) + @($mod.GetTypes())) {
    if (!$type.IsSubclassOf([Game.Block]) -or $type -eq $block) { continue }
    $index = $type.GetField('Index', [Reflection.BindingFlags]'Public,Static,DeclaredOnly')
    if ($null -ne $index -and $index.IsLiteral -and $index.GetRawConstantValue() -eq $id) {
        throw "Santa egg ID intersects $($type.FullName)."
    }
}
$packet = [Activator]::CreateInstance($mod.GetType('SCIEPort.Features.Santa.SantaVisitPackage', $true))
if ($packet.ID -ne 224) { throw 'Santa visit packet changed its reserved ID.' }
$packetTypes = $mod.GetTypes() | Where-Object {
    -not $_.IsAbstract -and [Game.NetWork.IPackage].IsAssignableFrom($_)
}
$packetIds = @{}
foreach ($type in $packetTypes) {
    $packetId = [Activator]::CreateInstance($type).ID
    if ($packetIds.ContainsKey($packetId)) {
        throw "Network ID $packetId is shared by $($packetIds[$packetId]) and $($type.FullName)."
    }
    $packetIds.Add($packetId, $type.FullName)
}

if ($Package) {
    $archive = [IO.Compression.ZipFile]::OpenRead([IO.Path]::GetFullPath($Package))
    try {
        foreach ($path in @('Database/SantaVisit.xdb', 'Models/WinterSanta.dae', 'Models/WinterSleigh.dae',
            'Textures/SantaVisit.png', 'Textures/SantaEgg.png', 'Audio/SCIESantaBell.wav')) {
            $item = $archive.GetEntry("Assets/$path")
            if ($null -eq $item -or $item.Length -ne (Get-Item -LiteralPath (Join-Path $assets $path)).Length) {
                throw "Missing Santa package asset $path."
            }
            $assetStream = $item.Open()
            $sha = [Security.Cryptography.SHA256]::Create()
            try { $assetHash = [BitConverter]::ToString($sha.ComputeHash($assetStream)).Replace('-', '') }
            finally { $assetStream.Dispose(); $sha.Dispose() }
            if ($assetHash -ne (Get-FileHash -LiteralPath (Join-Path $assets $path)).Hash) {
                throw "Santa package asset bytes differ from source for $path."
            }
        }
    } finally { $archive.Dispose() }
}
Write-Host "Santa native probe passed: merged templates, full egg texture, manual landing under roof, bounded flight, packet 224, 1000 prize draws ($jackpots jackpots) and guarded stock."
