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
    $reader = [IO.StreamReader]::new($content.GetEntry('Assets/Clothes.xml').Open())
    try { $nativeClothes = [Xml.Linq.XElement]::Parse($reader.ReadToEnd()) } finally { $reader.Dispose() }
    $mannequins = @{}
    foreach ($name in 'HumanMale','HumanFemale','OuterClothingMale','OuterClothingFemale') {
        $stream = $content.GetEntry("Assets/Models/$name.dae").Open()
        try { $mannequins[$name] = [Engine.Media.ModelData]::Load($stream) } finally { $stream.Dispose() }
    }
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
foreach ($animal in 'ThunderHawk','Starfinch','Prismback') {
    $template = Get-EffectiveTemplate "SCIEPort$animal" $gameDatabase.EntityTemplateType
    $brain = $template['IslandAnimal']['Class']
    if ($brain -ne 'SCIEPort.Features.Scenery.ComponentIslandAnimal' -or
        !$mod.GetType($brain,$true) -or !$mod.GetType($template['IslandModel']['Class'],$true) -or
        $template['IslandModel']['ModelName'] -ne "Models/$animal" -or
        $template['IslandModel']['TextureOverride'] -ne 'Textures/SkyFauna' -or
        ($template['Locomotion']['FlySpeed'] -gt 0) -ne ($animal -ne 'Prismback')) {
        throw "Invalid sky animal template $animal"
    }
}
$guest = Get-EffectiveTemplate 'SCIEPortWinterSanta' $gameDatabase.EntityTemplateType
$cart = Get-EffectiveTemplate 'SCIEPortWinterSleigh' $gameDatabase.EntityTemplateType
if ($guest['HumanModel']['Class'] -ne 'SCIEPort.Features.Santa.ComponentSantaModel' -or
    $guest['Rider']['Class'] -ne 'Game.ComponentRider' -or $guest['Spawn']['AutoDespawn'] -or
    $guest['Inventory']['Class'] -ne 'SCIEPort.Features.Santa.ComponentSantaEquipment' -or
    $cart['Mount']['Class'] -ne 'Game.ComponentMount' -or $cart['Spawn']['AutoDespawn'] -or
    $cart['TwoSeatManager']['Class'] -ne 'SCIEPort.Features.Vehicles.ComponentTwoSeatManager' -or
    !$cart['TwoSeatManager']['PlayersOnly'] -or !$cart['TwoSeatManager']['SyncWithSoloPassenger'] -or
    $cart['TwoSeatManager']['DriverOffset'] -ne $cart['Mount']['MountOffset'] -or
    ($cart['TwoSeatManager']['PassengerOffset'].Z - $cart['TwoSeatManager']['DriverOffset'].Z) -lt 1 -or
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
& (Join-Path $PSScriptRoot 'Test-SantaSuit.ps1') -Mod $mod -Assets $assets -NativeClothes $nativeClothes -Models $mannequins
$garments = [Collections.Generic.HashSet[int]]::new()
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
    if ($ids -notcontains 842 -or $ids -notcontains 843) { throw 'Each new sleigh needs a present and a stocking.' }
    $wearables = @($gifts | Where-Object { [Game.Terrain]::ExtractContents($_.Item1) -eq 203 })
    if ($wearables.Count -ne 1 -or $wearables[0].Item2 -ne 1) { throw 'Expected one wearable per new sleigh.' }
    $data = [Game.Terrain]::ExtractData($wearables[0].Item1)
    if ($data -notin (204..207)) { throw 'Sleigh clothing must be a new Santa garment.' }
    [void]$garments.Add($data)
}
if ($garments.Count -ne 4) { throw 'Missing Santa gift variant.' }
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
    $turf = [Activator]::CreateInstance($mod.GetType('SCIEPort.Features.Scenery.CloudTurfBlock',$true))
    $turf.BlockIndex = 835
    $turf.IsCollidable = $true
    [Game.BlocksManager]::Blocks[835] = $turf
    for ($x = 5; $x -le 11; $x++) {
        for ($z = 6; $z -le 10; $z++) {
            $map.SetCellValueFast($x, 181, $z, 835)
            $map.SetTopHeight($x,$z,181)
        }
    }
    $natural = $visit.GetType().GetMethod('TryVisitLanding', $member)
    [object[]]$route = @(8,8,181,[Engine.Vector3]::Zero)
    if (!$natural.Invoke($visit, $route) -or !$checkFlight.Invoke($visit, @($route[3], [Engine.Vector3]::UnitZ))) {
        throw 'A snow-free island must admit the sleigh flight and guest.'
    }
    $map.SetCellValueFast(5,181,6,0)
    if ($natural.Invoke($visit,$route)) { throw 'Missing landing support was ignored.' }
    if ($natural.Invoke($visit,@(8,8,0,[Engine.Vector3]::Zero))) { throw 'Ordinary snow rule bypassed.' }
    Write-Host 'Sky templates and snow-free island flight, guest floor, snow fallback checked.'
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
    $map.SetCellValueFast(8, 64, 8, 0)

    $flags = [Reflection.BindingFlags]'Instance,Public,NonPublic'
    $fixtureProject = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([GameEntitySystem.Project])
    function Add-FixtureEntity([GameEntitySystem.Component[]]$components, [UInt16]$id = 10) {
        $entity = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([GameEntitySystem.Entity])
        [GameEntitySystem.Entity].GetField('m_project', $flags).SetValue($entity, $fixtureProject)
        [GameEntitySystem.Entity].GetField('m_isAddedToProject', $flags).SetValue($entity, $true)
        [GameEntitySystem.Entity].GetField('<EntityId>k__BackingField', $flags).SetValue($entity, $id)
        $list = [Collections.Generic.List[GameEntitySystem.Component]]::new()
        foreach ($component in $components) {
            $component.m_entity = $entity
            $list.Add($component)
        }
        [GameEntitySystem.Entity].GetField('m_components', $flags).SetValue($entity, $list)
    }
    $driveCart = [Activator]::CreateInstance($cartType)
    $cartBody = [Game.ComponentBody]::new()
    $cartBody.Position = $landingArgs[1]
    $cartBody.m_subsystemTerrain = $terrain
    $cartBody.Rotation = [Engine.Quaternion]::Identity
    $cartBody.BoxSize = $cart['Body']['BoxSize']
    $cartBody.StandingOnValue = [Game.GraniteBlock]::Index
    $mount = [Game.ComponentMount]::new()
    $mount.ComponentBody = $cartBody
    $mount.MountOffset = $cart['Mount']['MountOffset']
    $seats = [Activator]::CreateInstance($mod.GetType('SCIEPort.Features.Vehicles.ComponentTwoSeatManager', $true))
    $seats.GetType().GetField('m_body', $member).SetValue($seats, $cartBody)
    $seats.GetType().GetField('m_playersOnly', $member).SetValue($seats, $true)
    $seats.GetType().GetField('m_syncWithSoloPassenger', $member).SetValue($seats, $true)
    $seats.GetType().GetField('m_driverOffset', $member).SetValue($seats, $cart['TwoSeatManager']['DriverOffset'])
    $seats.GetType().GetField('m_passengerOffset', $member).SetValue($seats, $cart['TwoSeatManager']['PassengerOffset'])
    $captureInput = $seats.GetType().GetMethod('RedirectMountedInput', $member)
    Add-FixtureEntity @($driveCart, $cartBody, $mount, $seats)
    $cartType.GetProperty('Body', $member).SetValue($driveCart, $cartBody)
    $cartType.GetProperty('Mount', $member).SetValue($driveCart, $mount)
    $cartType.GetProperty('Seats', $member).SetValue($driveCart, $seats)
    $cartType.GetProperty('Stage', $member).SetValue($driveCart, 1)
    $cartType.GetProperty('Landing', $member).SetValue($driveCart, $landingArgs[1])
    $driveCart.OnEntityAdded()
    function New-Rider([UInt16]$id) {
        $rider = [Game.ComponentPlayer]::new()
        $rider.PlayerData = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([Game.PlayerData])
        $rider.ComponentHealth = [Game.ComponentHealth]::new()
        $rider.ComponentHealth.Health = 1
        $rider.ComponentBody = [Game.ComponentBody]::new()
        $rider.ComponentBody.Player = $rider
        $rider.ComponentBody.Position = $cartBody.Position + [Engine.Vector3]::UnitY
        $rider.ComponentInput = [Game.ComponentInput]::new()
        $rider.ComponentInput.m_componentPlayer = $rider
        $rider.ComponentLocomotion = [Game.ComponentLocomotion]::new()
        $rider.ComponentRider = [Game.ComponentRider]::new()
        $rider.ComponentRider.ComponentCreature = $rider
        $rider.ComponentRider.m_subsystemTerrain = $terrain
        Add-FixtureEntity @($rider, $rider.ComponentBody, $rider.ComponentInput, $rider.ComponentRider, $rider.ComponentLocomotion) $id
        return $rider
    }
    $player = New-Rider 11
    $passenger = New-Rider 12
    $third = New-Rider 13
    $players = [Game.SubsystemPlayers]::new()
    $players.m_componentPlayers.Add($player)
    $players.m_componentPlayers.Add($passenger)
    $visit.GetType().GetField('players', $member).SetValue($visit, $players)
    $visit.GetType().GetField('info', $member).SetValue($visit, [Game.SubsystemGameInfo]::new())
    $visit.GetType().GetProperty('Cargo', $member).SetValue($visit, $driveCart)
    if ([int]$visit.UpdateOrder -le [int]$player.ComponentInput.UpdateOrder -or
        [int]$visit.UpdateOrder -ge [int]$player.UpdateOrder) {
        throw 'Sleigh must read finalized input before the native player consumes the tap.'
    }
    $role = [Game.NetWork.CommonLib]::WorkType
    function Update-Sleigh([single]$dt = .05) {
        $captureInput.Invoke($seats, @())
        $visit.Update($dt)
    }
    try {
        [Game.NetWork.CommonLib]::WorkType = [Game.NetWork.WorkType]::Local
        $move = [Game.PlayerInput]::new()
        $move.Move = [Engine.Vector3]::new(.8, 0, 1)
        $player.ComponentInput.m_playerInput = $move
        Update-Sleigh
        if ($cartBody.Velocity.LengthSquared() -ne 0) { throw 'A player on foot controlled the sleigh.' }
        $player.ComponentBody.ParentBody = $cartBody
        $seats.Update(.05)
        $passenger.ComponentBody.ParentBody = $cartBody
        $seats.Update(.05)
        $third.ComponentBody.ParentBody = $cartBody
        $seats.Update(.05)
        if ($seats.Driver -ne $player.ComponentRider -or $seats.Passenger -ne $passenger.ComponentRider -or
            $passenger.ComponentBody.ParentBodyPositionOffset -ne $cart['TwoSeatManager']['PassengerOffset'] -or
            $cartBody.ChildBodies[0] -ne $player.ComponentBody -or !$third.ComponentRider.m_isDismounting) {
            throw 'Two-seat manager did not allocate independent roles and reject a third rider.'
        }
        $third.ComponentBody.ParentBody = $null
        Update-Sleigh
        if (!$cartBody.IsGravityEnabled -or $cartBody.Velocity.LengthSquared() -le 0 -or
            $cartBody.Rotation -eq [Engine.Quaternion]::Identity -or
            $player.ComponentInput.m_playerInput.Move -ne [Engine.Vector3]::Zero) {
            throw 'Mounted input did not turn and accelerate the sleigh through its native body.'
        }
        $canOpen = $visit.GetType().GetMethod('CanOpen', $member)
        if (!$canOpen.Invoke($visit, @($player, $driveCart)) -or !$canOpen.Invoke($visit, @($passenger, $driveCart))) {
            throw 'Mounted gift access must work from both seats.'
        }
        $start = $cartBody.Position
        $cartBody.MoveWithCollision(.1, $cartBody.Velocity * .1)
        $moved = $cartBody.Position
        if ($moved -eq $start) { throw 'Native collision integration did not move the driven body.' }
        Update-Sleigh
        if ($cartBody.Position -ne $moved) { throw 'The parked visit would snap the driven sleigh back to the landing site.' }
        $cartBody.SendPosition = $moved
        $cartBody.SendVelocity = $cartBody.Velocity
        $motion = [Game.NetWork.Packages.ComponentPlayerPackage]::new(
            $player, [Game.NetWork.Packages.ComponentPlayerPackage+PlayerAction]::BodyUpdate)
        if (!$motion.changFlag.HasFlag([Game.NetWork.Packages.ComponentPlayerPackage+ChangFlag]::ParentBodyChange) -or
            !$motion.changFlag.HasFlag([Game.NetWork.Packages.ComponentPlayerPackage+ChangFlag]::PositionChange)) {
            throw 'The native rider packet did not carry the sleigh position.'
        }
        for ($x = 5; $x -le 11; $x++) {
            for ($y = 63; $y -le 65; $y++) { $map.SetCellValueFast($x, $y, 5, [Game.GraniteBlock]::Index) }
        }
        $move.Move = [Engine.Vector3]::UnitZ
        for ($i = 0; $i -lt 20; $i++) {
            $player.ComponentInput.m_playerInput = $move
            Update-Sleigh
            $cartBody.MoveWithCollision(.05, $cartBody.Velocity * .05)
        }
        if ($cartBody.Position.Z -ge $moved.Z -or $cartBody.BoundingBox.Min.Z -lt 5.99) {
            throw 'Sleigh did not move toward the wall and stop at the native hull collision.'
        }
        $cartBody.Position = $landingArgs[1]
        $cartBody.Rotation = [Engine.Quaternion]::Identity
        $cartBody.Velocity = [Engine.Vector3]::Zero
        $cartBody.StandingOnValue = [Game.GraniteBlock]::Index
        $jump = [Game.PlayerInput]::new()
        $jump.Jump = $true
        $jump.Move = [Engine.Vector3]::UnitX
        $passenger.ComponentInput.m_playerInput = $jump
        Update-Sleigh
        if ($cartBody.Velocity.LengthSquared() -ne 0 -or $cartBody.Rotation -ne [Engine.Quaternion]::Identity -or
            $passenger.ComponentInput.m_playerInput.Jump) { throw 'Passenger input moved or lifted the sleigh.' }
        $jump.Move = [Engine.Vector3]::Zero
        for ($i = 0; $i -lt 26; $i++) {
            $player.ComponentInput.m_playerInput = $jump
            Update-Sleigh
            $cartBody.StandingOnValue = $null
            $cartBody.MoveWithCollision(.05, $cartBody.Velocity * .05)
        }
        if ($cartBody.Position.Y -le $landingArgs[1].Y + .15 -or $cartBody.BoundingBox.Max.Y -gt 66.015) {
            throw 'Driver takeoff failed or passed through the native roof collision.'
        }
        $cartBody.Position = [Engine.Vector3]::new(8.5, 74, 8.5)
        $cartBody.Velocity = [Engine.Vector3]::Zero
        $player.ComponentInput.m_playerInput = $move
        Update-Sleigh
        if ($cartBody.IsGravityEnabled -or $cartBody.Velocity.Z -ge -2.5 -or $cartBody.Velocity.Y -ne 0) {
            throw 'The pilot must be able to move horizontally while holding altitude.'
        }
        $drive = $cartType.GetMethod('Drive', $member)
        $cartBody.Velocity = [Engine.Vector3]::Zero
        $drive.Invoke($driveCart, @([Engine.Vector3]::Zero, -1, $true, $false, [single]0.05, $visit))
        if ($cartBody.Velocity.Y -ge 0) {
            throw "The pilot descent control did not lower the sleigh at height $($cartBody.Position.Y), vertical speed $($cartBody.Velocity.Y)."
        }
        $visit.GetType().GetMethod('AdvanceVisit', $member).Invoke($visit, @($driveCart, [double]303))
        $recall = $cartType.GetProperty('Recall', $member)
        if (!$recall.GetValue($driveCart) -or $cartType.GetProperty('Stage', $member).GetValue($driveCart) -ne 1) {
            throw 'The event must ask the pilot to land without entering boarding in the air.'
        }
        $cartBody.Velocity = [Engine.Vector3]::Zero
        $player.ComponentInput.m_playerInput = $jump
        Update-Sleigh
        if ($cartBody.Velocity.Y -ge 0) { throw 'The official recall must initiate a safe descent.' }
        $recall.SetValue($driveCart, $false)
        $cartBody.Position = [Engine.Vector3]::new(8.5, 247.98, 8.5)
        $cartBody.Velocity = [Engine.Vector3]::Zero
        $player.ComponentInput.m_playerInput = $jump
        Update-Sleigh
        if ($cartBody.Velocity.Y -le 0 -or $cartBody.Position.Y + .05 * $cartBody.Velocity.Y -gt 248.0001) {
            throw 'Pilot lift does not respect the world altitude cap.'
        }
        $cartBody.Position = [Engine.Vector3]::new(8.5, 74, 8.5)
        $cartBody.Velocity = [Engine.Vector3]::Zero
        $mainPlayer = [Game.PlayerData].GetField('m_isMainPlayer', $flags)
        $mainPlayer.SetValue($passenger.PlayerData, $true)
        [Game.NetWork.CommonLib]::WorkType = [Game.NetWork.WorkType]::Client
        $cartBody.SendPosition = $cartBody.Position
        $seats.Update(.05)
        if ($null -ne $cartBody.SendPosition) { throw 'A remote driver must not receive passenger position echo.' }
        $passenger.ComponentInput.m_playerInput = $jump
        Update-Sleigh
        if ($cartBody.Velocity -ne [Engine.Vector3]::Zero) { throw 'A passenger device controls a remote pilot.' }
        $player.ComponentBody.ParentBody = $null
        $seats.Update(.05)
        $cartBody.SendPosition = $cartBody.Position
        $seats.Update(.05)
        if ($null -eq $cartBody.SendPosition) { throw 'The solo passenger must synchronize automatic descent.' }
        $passenger.ComponentInput.m_playerInput = $jump
        Update-Sleigh
        if ($seats.Driver -ne $null -or $seats.Passenger -ne $passenger.ComponentRider -or
            $cartBody.Velocity.Y -ge 0 -or $cartBody.Velocity.XZ.LengthSquared() -ne 0) {
            throw 'The sleigh must descend automatically when the driver leaves, ignoring the passenger.'
        }
    } finally { [Game.NetWork.CommonLib]::WorkType = $role }
} finally { $map.Dispose() }

$layout = $mod.GetType('SCIEPort.Features.Artifacts.ArtifactSkillLayout', $true)
$rect = $layout.GetNestedType('Rect', [Reflection.BindingFlags]'NonPublic')
$listType = [type] ('System.Collections.Generic.List' + [char]96 + '1')
$obstacles = [Activator]::CreateInstance($listType.MakeGenericType($rect))
function New-Rect([single]$x, [single]$y, [single]$w, [single]$h) {
    $box = [Activator]::CreateInstance($rect)
    foreach ($prop in @(@('X', $x), @('Y', $y), @('W', $w), @('H', $h))) {
        $rect.GetField($prop[0], $member).SetValue($box, $prop[1])
    }
    return $box
}
foreach ($viewport in @(@(640, 300), @(854, 480), @(1280, 720))) {
    [single]$w = $viewport[0]
    [single]$h = $viewport[1]
    foreach ($left in @($false, $true)) {
        $obstacles.Clear()
        $obstacles.Add((New-Rect ($w * .25) ($h - 45) ($w * .50) 45))
        $obstacles.Add((New-Rect $(if ($left) { $w - 100 } else { 0 }) ($h - 100) 100 100))
        $look = $layout.GetMethod('VehicleLookAnchor', [Reflection.BindingFlags]'Static,NonPublic').Invoke(
            $null, @($w, $h, [Activator]::CreateInstance($rect), $left))
        [object[]]$layoutArgs = @($w, $h, $look, $obstacles, [single[]]@(76, 76, 76), $left, $null)
        if (!$layout.GetMethod('Place', [Reflection.BindingFlags]'Static,NonPublic').Invoke($null, $layoutArgs) -or
            $layoutArgs[6].Length -ne 3) { throw "Flight HUD ran out of space on $($w)x$h, left-handed=$left." }
    }
}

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
            'Textures/SantaVisit.png', 'Textures/SantaEgg.png', 'Audio/SCIESantaBell.wav',
            'SantaSuit.clo', 'Models/SantaSuit.dae', 'Textures/SantaSuit.png', 'Textures/Clothing/SantaHat.png',
            'Textures/Clothing/SantaCoat.png', 'Textures/Clothing/SantaPants.png', 'Textures/Clothing/SantaBoots.png')) {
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
Write-Host "Santa native probe passed: two seats, driver-only ground and air controls, roof/altitude limits, safe recall, passenger-side descent sync, six flight HUD layouts, gift access and guarded stock."
