param(
    [Parameter(Mandatory = $true)][string]$GameDir,
    [Parameter(Mandatory = $true)][string]$AssemblyPath,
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
$source = [IO.File]::OpenRead((Join-Path $GameDir 'Content.scpak'))
try { $decoded = $decoder.Invoke($null, @($source)) } finally { $source.Dispose() }
$content = [IO.Compression.ZipArchive]::new($decoded, [IO.Compression.ZipArchiveMode]::Read)
function Read-Text($entry) {
    $reader = [IO.StreamReader]::new($entry.Open())
    try { $reader.ReadToEnd() } finally { $reader.Dispose() }
}
try {
    $dbXml = [System.Xml.Linq.XElement]::Parse((Read-Text $content.GetEntry('Assets/Database.xml')))
    $blockData = Read-Text $content.GetEntry('Assets/BlocksData.txt')
} finally { $content.Dispose() }
foreach ($xdb in Get-ChildItem -LiteralPath (Join-Path $assets 'Database') -Filter *.xdb) {
    $stream = $xdb.OpenRead()
    try { [ModsManager]::CombineDataBase($dbXml, $stream) } finally { $stream.Dispose() }
}
$database = [TemplatesDatabase.XmlDatabaseSerializer]::LoadDatabase($dbXml)
$gd = [GameEntitySystem.GameDatabase]::new($database)
$chef = [TemplatesDatabase.ValuesDictionary]::new()
$chef.PopulateFromDatabaseObject($database.FindDatabaseObject('SCIEPortChef', $gd.EntityTemplateType, $true))
if ($chef['HumanModel']['ModelName'] -ne 'Models/Chef' -or $chef['HumanModel']['TextureOverride'] -ne 'Textures/Chef' -or
    $chef['RunAwayBehavior']['Class'] -ne 'Game.ComponentRunAwayBehavior' -or $chef['Spawn']['AutoDespawn'] -or
    $chef['ChaseBehavior']['ChaseWhenAttackedProbability'] -ne 0 -or $chef.ContainsKey('Sleep')) {
    throw 'Effective chef entity replaced native animal evasion, uses player sleep, or has invalid assets/lifecycle.'
}
foreach ($name in @('ComponentChef', 'ComponentChefModel', 'SubsystemChef', 'ChefPackage')) {
    [void]$mod.GetType("SCIEPort.Features.Chef.$name", $true)
}
$packet = [Activator]::CreateInstance($mod.GetType('SCIEPort.Features.Chef.ChefPackage', $true))
if ($packet.ID -ne 227) { throw 'Chef protocol must avoid the published Royal Guard IDs 228 and 229.' }
foreach ($templateName in @('Project', 'GameProject')) {
    $projectValues = [TemplatesDatabase.ValuesDictionary]::new()
    $projectValues.PopulateFromDatabaseObject($database.FindDatabaseObject($templateName, $gd.ProjectTemplateType, $true))
    if ($projectValues['ChefBehavior']['Class'] -ne 'SCIEPort.Features.Chef.SubsystemChef') {
        throw "Missing chef block behavior in $templateName."
    }
}

$stream = [IO.File]::OpenRead((Join-Path $assets 'Models/Chef.dae'))
try { $model = [Engine.Media.ModelData]::Load($stream) } finally { $stream.Dispose() }
if ($model.Bones.Count -ne 6 -or $model.Meshes.Count -ne 6) { throw 'Invalid native chef model geometry.' }
foreach ($name in @('Body', 'Head', 'Hand1', 'Hand2', 'Leg1', 'Leg2')) {
    if ($model.Bones.Name -notcontains $name) { throw "Missing native chef bone $name." }
}

$native = @{}
foreach ($type in $game.GetTypes()) {
    if (!$type.IsSubclassOf([Game.Block])) { continue }
    $index = $type.GetField('Index', [Reflection.BindingFlags]'Public,Static,DeclaredOnly')
    if ($null -ne $index -and $index.IsLiteral) { $native[[int]$index.GetRawConstantValue()] = $type }
}
foreach ($id in 820..824) {
    if ($native.ContainsKey($id)) { throw "Chef block $id is already in native use." }
}
$blocks = [Game.BlocksManager]::Blocks
$air = [Game.AirBlock]::new()
$air.IsCollidable = $false
for ($i = 0; $i -lt $blocks.Length; $i++) { $blocks[$i] = $air }
$wanted = @('DiamondChunkBlock', 'RawFishBlock', 'RawBirdBlock', 'DoughBlock', 'ShellLimestoneBlock',
    'BandedGlacierIceBlock', 'LayeredKarstBlock', 'SaltCrystalItemBlock', 'WildMushroomBlock', 'AppleBlock',
    'ChefContractBlock', 'MiracleBlock', 'MushroomChickenBlock', 'SaltFishBlock', 'ApplePieBlock')
$types = @($native.Values) + @($mod.GetTypes())
$usedNames = @{}
foreach ($type in $types) {
    if ($wanted -notcontains $type.Name) { continue }
    $index = $type.GetField('Index', [Reflection.BindingFlags]'Public,Static,DeclaredOnly')
    if ($null -eq $index -or !$index.IsLiteral) { continue }
    $block = [Activator]::CreateInstance($type)
    $block.BlockIndex = [int]$index.GetRawConstantValue()
    $blocks[$block.BlockIndex] = $block
    $usedNames[$type.Name] = $block
}
function Load-RecipeRows([string]$csv) {
    $lines = $csv -split '\r?\n'
    $chosen = @($lines[0]) + @($lines | Select-Object -Skip 1 | Where-Object { $wanted -contains ($_ -split ';', 2)[0] })
    if ($chosen.Count -gt 1) { [Game.BlocksManager]::LoadBlocksData(($chosen -join "`n")) }
}
Load-RecipeRows $blockData
foreach ($csv in @('Apple.csv', 'Geology.csv', 'SaltCrafting.csv', 'KellyPlants.csv', 'Chef.csv')) {
    Load-RecipeRows (Get-Content -LiteralPath (Join-Path $assets "Blocks/$csv") -Raw -Encoding UTF8)
}
foreach ($name in $wanted) {
    if ([string]::IsNullOrEmpty($usedNames[$name].CraftingId)) { throw "Missing real crafting ID for $name." }
}
foreach ($id in @(820, 822, 823, 824)) {
    $value = [Game.Terrain]::MakeBlockValue($id)
    if ($blocks[$id].GetIconViewScale($value, [Game.DrawBlockEnvironmentData]::new()) -ne 1) {
        throw "Chef item $id must fit the native inventory slot at unit scale."
    }
}
$contract = @($blocks[820].GetProceduralCraftingRecipes())[0]
[string[]]$pattern = $contract.Ingredients | ForEach-Object { "${_}:0" }
if ($contract.ResultCount -ne 1 -or $contract.RequiredHeatLevel -ne 0 -or
    @($contract.Ingredients | Where-Object { $_ -eq $usedNames['DiamondChunkBlock'].CraftingId }).Count -ne 5 -or
    ![Game.CraftingRecipesManager]::MatchRecipe($contract.Ingredients, $pattern)) { throw 'Wrong native chef contract recipe.' }
[Array]::Clear($pattern, 7, 1)
if ([Game.CraftingRecipesManager]::MatchRecipe($contract.Ingredients, $pattern) -or @($blocks[821].GetCreativeValues()).Count) {
    throw 'Miracle block must be required and hidden.'
}
$pairs = @(
    @('RawBirdBlock', 'WildMushroomBlock'),
    @('RawFishBlock', 'SaltCrystalItemBlock'),
    @('AppleBlock', 'DoughBlock')
)
foreach ($id in 822..824) {
    $block = $blocks[$id]
    $value = [Game.Terrain]::MakeBlockValue($id)
    $recipe = @($block.GetProceduralCraftingRecipes())[0]
    [string[]]$inputs = [string[]]::new(9)
    $inputs[0] = $usedNames[$pairs[$id - 822][0]].CraftingId + ':0'
    $inputs[1] = $usedNames[$pairs[$id - 822][1]].CraftingId + ':0'
    if ($recipe.ResultValue -ne $value -or $recipe.RequiredHeatLevel -ne 1 -or $recipe.ResultCount -ne 1 -or
        ![Game.CraftingRecipesManager]::MatchRecipe($recipe.Ingredients, $inputs) -or $block.GetRotPeriod($value) -ne 0 -or
        $block.GetNutritionalValue($value) -le 0 -or $block.DefaultCategory -ne 'SCIEPort.Nature') { throw "Invalid chef meal $id." }
}

$stockType = $mod.GetType('SCIEPort.Features.Chef.ChefMeals', $true)
$stock = [Activator]::CreateInstance($stockType, $true)
$flags = [Reflection.BindingFlags]'Instance,NonPublic'
$run = $stockType.GetMethod('Work', $flags)
$take = $stockType.GetMethod('Take', $flags)
$count = $stockType.GetProperty('Count', $flags)
$save = $stockType.GetMethod('Save', $flags)
$load = $stockType.GetMethod('Load', $flags)
$menu = [Func[int]]{ 2 }
[void]$run.Invoke($stock, @([float]59, $menu))
if ($count.GetValue($stock) -ne 0) { throw 'Produced a meal before one minute.' }
[object[]]$snapshot = @([float]0, '')
[void]$save.Invoke($stock, $snapshot)
$stock = [Activator]::CreateInstance($stockType, $true)
[void]$load.Invoke($stock, $snapshot)
[void]$run.Invoke($stock, @([float]1, $menu))
if ($count.GetValue($stock) -ne 1) { throw 'Work timer did not survive save/load.' }
for ($i = 0; $i -lt 6; $i++) { [void]$run.Invoke($stock, @([float]60, $menu)) }
if ($count.GetValue($stock) -ne 5) { throw 'Chef meal cap has moved.' }
[void]$save.Invoke($stock, $snapshot)
if ($snapshot[1] -ne '22222') { throw 'Saved stock did not contain five known recipes.' }
[void]$take.Invoke($stock, @())
[void]$run.Invoke($stock, @([float]59, $menu))
if ($count.GetValue($stock) -ne 4) { throw 'Full stock incorrectly continued cooking.' }
[void]$run.Invoke($stock, @([float]1, $menu))
if ($count.GetValue($stock) -ne 5) { throw 'Did not resume when there was room.' }

# Run the real chef component through selection, assignment and cooking over native collision geometry.
$flags = [Reflection.BindingFlags]'Instance,Public,NonPublic'
$terrain = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([Game.SubsystemTerrain])
$memory = [Game.Terrain]::new()
[Game.SubsystemTerrain].GetProperty('Terrain').SetValue($terrain, $memory)
$kitchen = [Activator]::CreateInstance($mod.GetType('SCIEPort.Features.Chef.SubsystemChef', $true))
[Game.SubsystemBlockBehavior].GetProperty('SubsystemTerrain', $flags).SetValue($kitchen, $terrain)
$clock = [Game.SubsystemTime]::new()
$world = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([Game.WorldSettings])
$world.TimeOfDayMode = [Game.TimeOfDayMode]::Day
$info = [Game.SubsystemGameInfo]::new()
$info.WorldSettings = $world
$daylight = [Game.SubsystemTimeOfDay]::new()
$daylight.m_subsystemGameInfo = $info
$project = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([GameEntitySystem.Project])
$subsystems = [Collections.Generic.List[GameEntitySystem.Subsystem]]::new()
foreach ($s in @($kitchen, $terrain, $clock, $daylight)) { $subsystems.Add($s) }
[GameEntitySystem.Project].GetField('m_subsystems', $flags).SetValue($project, $subsystems)
$resident = [Activator]::CreateInstance($mod.GetType('SCIEPort.Features.Chef.ComponentChef', $true))
$creature = [Game.ComponentCreature]::new()
$creature.ComponentHealth = [Game.ComponentHealth]::new()
$creature.ComponentHealth.Health = 1
$creature.ComponentLocomotion = [Game.ComponentLocomotion]::new()
$creature.ComponentBody = [Game.ComponentBody]::new()
$creature.ComponentBody.Position = [Engine.Vector3]::new(7.5, 62.515, 8.5)
$creature.ComponentBody.Rotation = [Engine.Quaternion]::Identity
$creature.ComponentBody.StandingOnValue = [Game.StoneSlabBlock]::Index
$creature.ComponentCreatureModel = [Game.ComponentCreatureModel]::new()
$path = [Game.ComponentPathfinding]::new()
$path.m_componentPilot = [Game.ComponentPilot]::new()
$selector = [Game.ComponentBehaviorSelector]::new()
$entity = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([GameEntitySystem.Entity])
[GameEntitySystem.Entity].GetField('m_project', $flags).SetValue($entity, $project)
[GameEntitySystem.Entity].GetField('m_isAddedToProject', $flags).SetValue($entity, $true)
$components = [Collections.Generic.List[GameEntitySystem.Component]]::new()
foreach ($c in @($resident, $creature, $creature.ComponentBody, $creature.ComponentHealth, $creature.ComponentLocomotion,
    $creature.ComponentCreatureModel, $path, [Game.ComponentChaseBehavior]::new(), $selector)) {
    $c.m_entity = $entity
    $components.Add($c)
}
[GameEntitySystem.Entity].GetField('m_components', $flags).SetValue($entity, $components)
$legacy = [TemplatesDatabase.ValuesDictionary]::new()
$legacy.SetValue('SeekInitialStove', $false)
$role = [Game.NetWork.CommonLib]::WorkType
try {
    [Game.NetWork.CommonLib]::WorkType = [Game.NetWork.WorkType]::Local
    $memory.AllocateChunk(0, 0).State = [Game.TerrainChunkState]::Valid
    $slab = [Game.StoneSlabBlock]::new()
    $slab.IsCollidable = $true
    $slab.m_collisionBoxes[0] = [Engine.BoundingBox[]]@([Engine.BoundingBox]::new(
        [Engine.Vector3]::Zero, [Engine.Vector3]::new(1, .5, 1)))
    $blocks[[Game.StoneSlabBlock]::Index] = $slab
    foreach ($block in @([Game.FurnaceBlock]::new(), [Game.LitFurnaceBlock]::new())) {
        $block.IsCollidable = $true
        $index = $block.GetType().GetField('Index', [Reflection.BindingFlags]'Public,Static,DeclaredOnly').GetRawConstantValue()
        $blocks[$index] = $block
    }
    for ($x = 6; $x -le 11; $x++) {
        for ($z = 6; $z -le 10; $z++) { $memory.SetCellValueFast($x, 62, $z, [Game.StoneSlabBlock]::Index) }
    }
    $resident.Load($legacy, $null)
    $selector.Load([TemplatesDatabase.ValuesDictionary]::new(), $null)
    $selector.Update(.05)
    $clock.m_gameTime = 2
    $resident.Update(.05)
    $memory.SetCellValueFast(8, 63, 8, [Game.FurnaceBlock]::Index)
    $clock.m_gameTime = 12
    $resident.Update(30)
    $saved = [TemplatesDatabase.ValuesDictionary]::new()
    $resident.Save($saved, $null)
    if ($saved['Work'] -ne 30 -or $saved['Stove'] -ne [Engine.Point3]::new(8, 63, 8)) {
        throw "Chef did not rediscover a stove or start cooking on a bottom slab. Stove = $($saved['Stove']), work = $($saved['Work'])."
    }
    $memory.SetCellValueFast(8, 63, 8, [Game.LitFurnaceBlock]::Index)
    $world.TimeOfDayMode = [Game.TimeOfDayMode]::Night
    $resident.Update(30)
    $resident.Save($saved, $null)
    if ($saved['Work'] -ne 30 -or $saved['Meals'] -ne '') { throw 'Chef cooked during the night.' }
    $world.TimeOfDayMode = [Game.TimeOfDayMode]::Day
    $clock.m_gameTime = 45
    $resident.Update(30)
    $resident.Save($saved, $null)
    if ($saved['Work'] -ne 0 -or $saved['Meals'] -notmatch '^[0-2]$') {
        throw 'Chef did not resume and finish a meal after the stove was lit and daylight returned.'
    }
    $memory.SetCellValueFast(8, 63, 8, [Game.AirBlock]::Index)
    $memory.SetCellValueFast(6, 63, 8, [Game.FurnaceBlock]::Index)
    $clock.m_gameTime = 50
    $resident.Update(1)
    $resident.Save($saved, $null)
    if ($saved['Stove'] -ne [Engine.Point3]::new(6, 63, 8) -or $saved['Work'] -ne 1) {
        throw 'Chef did not release a removed stove and continue at the replacement.'
    }
    [Game.NetWork.CommonLib]::WorkType = [Game.NetWork.WorkType]::Client
    $resident.Update(60)
    $resident.Save($saved, $null)
    if ($saved['Work'] -ne 1 -or $saved['Meals'].Length -ne 1) { throw 'Client mutated the chef work queue.' }
} finally {
    [Game.NetWork.CommonLib]::WorkType = $role
    $resident.Dispose()
    $memory.Dispose()
}

if ($Package) {
    $zip = [IO.Compression.ZipFile]::OpenRead([IO.Path]::GetFullPath($Package))
    try {
        foreach ($asset in @('Blocks/Chef.csv', 'Database/Chef.xdb', 'Models/Chef.dae', 'Textures/Chef.png', 'Textures/ChefItems.png')) {
            if (!$zip.GetEntry('Assets/' + $asset)) { throw "Chef resource missing from package: $asset." }
        }
    } finally { $zip.Dispose() }
}
Write-Host 'Chef native database, recipes, slab work cycle, old-save recovery, nighttime pause and replacement stove passed.'
