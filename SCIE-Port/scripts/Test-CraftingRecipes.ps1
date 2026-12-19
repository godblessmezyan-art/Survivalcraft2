# Called by Test-BlockBehaviorBindings with the DLL and CSVs from the candidate package.
param([Reflection.Assembly]$Mod, [hashtable]$Tables, [string]$NativeData)
$ErrorActionPreference = 'Stop'

$blocks = [Game.BlocksManager]::Blocks
$air = [Game.AirBlock]::new()
for ($i = 0; $i -lt $blocks.Length; $i++) { $blocks[$i] = $air }
foreach ($type in @([Game.Block].Assembly.GetTypes()) + @($Mod.GetTypes())) {
    if ($type.IsAbstract -or !$type.IsSubclassOf([Game.Block])) { continue }
    $field = $type.GetField('Index', [Reflection.BindingFlags]'Public,Static,DeclaredOnly')
    if (!$field -or !$field.IsLiteral) { continue }
    $id = $field.GetRawConstantValue()
    $blocks[$id] = [Activator]::CreateInstance($type)
    $blocks[$id].BlockIndex = $id
}
[Game.BlocksManager]::LoadBlocksData($NativeData)
foreach ($csv in $Tables.Values) { [Game.BlocksManager]::LoadBlocksData($csv) }
foreach ($block in $blocks) {
    if (!$block.CraftingId) { $block.CraftingId = $block.GetType().Name }
}

# A bad recipe breaks even unrelated inputs during FindMatchingRecipe's linear scan.
$recipes = [Game.CraftingRecipesManager]::m_recipes
$recipes.Clear()
foreach ($block in $blocks) {
    if ($block.GetType().Assembly -eq $Mod) { $recipes.AddRange($block.GetProceduralCraftingRecipes()) }
}
$recipes.Sort([Comparison[Game.CraftingRecipe]]{
    param($a, $b)
    @($b.Ingredients | Where-Object { $_ }).Count - @($a.Ingredients | Where-Object { $_ }).Count
})

$project = [GameEntitySystem.Project]::new()
$flags = [Reflection.BindingFlags]'NonPublic,Instance'
$terrain = [Game.SubsystemTerrain]::new()
[GameEntitySystem.Subsystem].GetField('m_project', $flags).SetValue($terrain, $project)
$project.m_subsystems.Add($terrain)
$info = [Game.SubsystemGameInfo]::new()
$info.WorldSettings = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([Game.WorldSettings])
$info.WorldSettings.DisableBlocks = ''
$project.m_subsystems.Add($info)
$entity = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([GameEntitySystem.Entity])
$entity.GetType().GetField('m_project', $flags).SetValue($entity, $project)
$entity.GetType().GetField('m_components', $flags).SetValue($entity, [Collections.Generic.List[GameEntitySystem.Component]]::new())

# Exercise native recomputation before and after taking the output. Empty slots stay null.
[Game.NetWork.CommonLib]::WorkType = [Game.NetWork.WorkType]::Local
$stick = [Game.StickBlock]::Index
$line = [Game.StringBlock]::Index
$wood = [Game.PlanksBlock]::Index
$cotton = [Game.CottonWadBlock]::Index
$layouts = @{
    972 = @($stick, $line, 0, $line)
    973 = @($wood, $wood, $wood, $stick)
    974 = @($wood, $wood, $stick, $stick)
    975 = @($wood, $wood, $wood, $cotton)
    976 = @($wood, $cotton, 0, 0)
}
foreach ($size in 2, 3) {
    $table = [Game.ComponentCraftingTable]::new()
    $table.m_entity = $entity
    $table.m_craftingGridSize = $size
    for ($i = 0; $i -lt ($size * $size + 2); $i++) { $table.m_slots.Add([Game.ComponentInventoryBase+Slot]::new()) }
    $result = $table.ResultSlotIndex
    $table.AddSlotItems(0, $stick, 1)
    if ($table.GetSlotCount($result) -or $table.RemoveSlotItems(0, 1) -ne 1) { throw 'Unexpected single stick result.' }
    $offset = if ($size -eq 2) { 0 } else { 4 }
    $slots = @($offset, ($offset+1), ($offset+$size), ($offset+$size+1))
    foreach ($id in 972..976) {
        $pattern = $layouts[$id]
        for ($j = 0; $j -lt 4; $j++) {
            if ($pattern[$j] -eq 0) { continue }
            if ($table.GetSlotValue($result) -eq $id) { throw "Incomplete recipe produced $id." }
            $table.AddSlotItems($slots[$j], $pattern[$j], 2)
        }
        foreach ($count in 2, 1) {
            if ($table.GetSlotValue($result) -ne $id -or $table.GetSlotCount($result) -ne $count -or
                $table.RemoveSlotItems($result, 1) -ne 1) { throw "Wrong crafting output for $id on grid $size." }
            for ($j = 0; $j -lt 4; $j++) {
                $remaining = if ($pattern[$j]) { $count - 1 } else { 0 }
                if ($table.GetSlotCount($slots[$j]) -ne $remaining) { throw "Wrong material consumption for $id." }
            }
        }
        if ($table.GetSlotCount($result)) { throw "Stale crafting result for $id." }
    }
    # An existing unrelated recipe should still work after clearing the last result.
    foreach ($slot in $slots) { $table.AddSlotItems($slot, 932, 1) }
    if ($table.GetSlotValue($result) -ne 933 -or $table.RemoveSlotItems($result, 1) -ne 1) {
        throw "Bamboo recipe failed on grid $size."
    }
}
if ($recipes.Count -lt 20) { throw 'Missing packaged crafting recipes.' }
foreach ($recipe in $recipes) {
    $required = $recipe.Ingredients
    if ($required.Length -ne 9 -or $required -contains '' -or !($required | Where-Object { $_ })) {
        throw "Invalid nine-slot recipe for $($recipe.ResultValue)."
    }
    $actual = [string[]]::new(9)
    for ($i = 0; $i -lt 9; $i++) {
        if (!$required[$i]) { continue }
        $actual[$i] = if ($required[$i].Contains(':')) { $required[$i] } else { $required[$i] + ':0' }
    }
    if (![Game.CraftingRecipesManager]::MatchRecipe($required, $actual)) { throw "Unmatchable recipe for $($recipe.ResultValue)." }
}
Write-Host "Crafting: $($recipes.Count) packaged recipes, 2x2 and shifted 3x3 grids, repeated output and material consumption passed."
