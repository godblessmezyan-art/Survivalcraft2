[CmdletBinding()]
param(
    [string]$GameDir = $(if ($env:SCNET_GAME_DIR) { $env:SCNET_GAME_DIR } else { 'E:\SCNET\SCNETx25.01.17' })
)

$ErrorActionPreference = 'Stop'
$required = @{
    'Survivalcraft.exe' = '3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD'
    'Engine.dll' = '98F2035B98129259567E39ECAC46638226B46A842D3062D83AA934716E770694'
    'EntitySystem.dll' = '7A87E6435DBC81652D610D26934BBD7594314C3D4A7DD7C765DF4F5BB67ED19C'
    'LiteNetLib.dll' = 'D9C49444639102021EC6141C66E61B35F57493D3393CF2A737F68195C362D25A'
}
foreach ($item in $required.GetEnumerator()) {
    $path = Join-Path $GameDir $item.Key
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Missing required target assembly: $path"
    }
    $actual = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
    if ($actual -ne $item.Value) {
        throw "$($item.Key) hash is not the audited Net_x25.01.17 Windows assembly. Actual: $actual"
    }
}

$framework = if ($env:FrameworkPathOverride) { $env:FrameworkPathOverride } else { 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.7.2' }
if (-not (Test-Path -LiteralPath $framework -PathType Container)) {
    throw 'Missing .NET Framework 4.7.2 Targeting Pack. FrameworkPathOverride may point to the Microsoft net472 reference assemblies.'
}
if (-not (Test-Path -LiteralPath (Join-Path $framework 'mscorlib.dll')) -or
    -not (Test-Path -LiteralPath (Join-Path $framework 'RedistList\FrameworkList.xml'))) {
    throw "Invalid .NET Framework reference assembly directory: $framework"
}

$gamePath = Join-Path $GameDir 'Survivalcraft.exe'
$assemblyName = [Reflection.AssemblyName]::GetAssemblyName($gamePath)
if ($assemblyName.Version.ToString() -ne '2.4.0.0') {
    throw "Unexpected Survivalcraft assembly version: $($assemblyName.Version)"
}

$bytes = [IO.File]::ReadAllBytes($gamePath)
$unicode = [Text.Encoding]::Unicode.GetString($bytes) + [Text.Encoding]::Unicode.GetString($bytes, 1, $bytes.Length - 1)
foreach ($marker in @('Initilizing Mods Manager. Api Version: 1.42', '2.4.10.6', '.netmod')) {
    if (-not $unicode.Contains($marker)) { throw "Missing target marker: $marker" }
}

$transportAssembly = [Reflection.Assembly]::LoadFrom((Join-Path $GameDir 'LiteNetLib.dll'))
$engineAssembly = [Reflection.Assembly]::LoadFrom((Join-Path $GameDir 'Engine.dll'))
[void][Reflection.Assembly]::LoadFrom((Join-Path $GameDir 'EntitySystem.dll'))
$assembly = [Reflection.Assembly]::LoadFrom($gamePath)
$modLoader = $assembly.GetType('Game.ModLoader', $true)
$cubeBlock = $assembly.GetType('Game.CubeBlock', $true)
$block = $assembly.GetType('Game.Block', $true)
$blocksManager = $assembly.GetType('Game.BlocksManager', $true)
$modEntity = $assembly.GetType('Game.ModEntity', $true)
$globalModsManager = $assembly.GetType('ModsManager', $true)
$componentBoat = $assembly.GetType('Game.ComponentBoat', $true)
$componentMount = $assembly.GetType('Game.ComponentMount', $true)
$componentRider = $assembly.GetType('Game.ComponentRider', $true)
$componentBody = $assembly.GetType('Game.ComponentBody', $true)
$componentModel = $assembly.GetType('Game.ComponentModel', $true)
$componentPlayer = $assembly.GetType('Game.ComponentPlayer', $true)
$componentInput = $assembly.GetType('Game.ComponentInput', $true)
$componentLocomotion = $assembly.GetType('Game.ComponentLocomotion', $true)
$componentDamage = $assembly.GetType('Game.ComponentDamage', $true)
$componentHealth = $assembly.GetType('Game.ComponentHealth', $true)
$componentVitalStats = $assembly.GetType('Game.ComponentVitalStats', $true)
$componentFlu = $assembly.GetType('Game.ComponentFlu', $true)
$subsystemAudio = $assembly.GetType('Game.SubsystemAudio', $true)
$sound = $engineAssembly.GetType('Engine.Audio.Sound', $true)
$subsystemUpdate = $assembly.GetType('Game.SubsystemUpdate', $true)
$packageManager = $assembly.GetType('Game.NetWork.PackageManager', $true)
$packageInterface = $assembly.GetType('Game.NetWork.IPackage', $true)
$playerInput = $componentInput.GetProperty('PlayerInput').PropertyType
$creatureSpawn = $assembly.GetType('Game.SubsystemCreatureSpawn', $true)
$subsystemProjectiles = $assembly.GetType('Game.SubsystemProjectiles', $true)
$subsystemExplosions = $assembly.GetType('Game.SubsystemExplosions', $true)
$snowballBlock = $assembly.GetType('Game.SnowballBlock', $true)

if (-not $modLoader.GetMethod('__ModInitialize', [Reflection.BindingFlags]'Public,Instance')) {
    throw 'Game.ModLoader.__ModInitialize was not found.'
}
if (-not $globalModsManager.GetMethod('RegisterHook', [Reflection.BindingFlags]'Public,Static')) {
    throw 'Global ModsManager.RegisterHook was not found.'
}
if (-not $blocksManager.GetMethod('LoadBlocksData', [Reflection.BindingFlags]'Public,Static', $null, [Type[]]@([string]), $null)) {
    throw 'BlocksManager.LoadBlocksData(string) was not found.'
}
if (-not $modEntity.GetMethod('LoadBlocksData', [Reflection.BindingFlags]'Public,Instance')) {
    throw 'ModEntity.LoadBlocksData was not found.'
}

$nativeIds = @()
$loadedTypes = @()
try {
    $loadedTypes = $assembly.GetTypes()
}
catch [Reflection.ReflectionTypeLoadException] {
    $loadedTypes = @($_.Exception.Types | Where-Object { $null -ne $_ })
}
foreach ($type in $loadedTypes) {
    if ($type -ne $block -and $block.IsAssignableFrom($type)) {
        $field = $type.GetField('Index', [Reflection.BindingFlags]'Public,Static,FlattenHierarchy')
        if ($field -and $field.FieldType -eq [int] -and $field.IsLiteral) {
            $nativeIds += [int]$field.GetRawConstantValue()
        }
    }
}
if ($nativeIds.Count -lt 200) {
    throw "Native block ID audit was incomplete; only $($nativeIds.Count) block constants were readable."
}
foreach ($reservedId in ((820..840) + (842..844) + (861..899) + (903..1023))) {
    if ($nativeIds -contains $reservedId) {
        throw "SCIE-Port block index $reservedId conflicts with a native block."
    }
}
if (-not $componentBoat.GetProperty('MoveOrder') -or -not $componentBoat.GetProperty('TurnOrder')) {
    throw 'ComponentBoat movement order properties were not found.'
}
if (-not $componentMount.GetProperty('Rider') -or -not $componentRider.GetProperty('Mount')) {
    throw 'Native mount/rider API required by the steam boat was not found.'
}
if (-not $componentRider.GetMethod('StartDismounting', [Reflection.BindingFlags]'Public,Instance')) {
    throw 'ComponentRider.StartDismounting required by the tank safety dismount was not found.'
}
if (-not $componentPlayer.GetProperty('ComponentInput') -or -not $componentPlayer.GetProperty('ComponentRider') -or -not $playerInput.GetField('Move', [Reflection.BindingFlags]'Public,Instance')) {
    throw 'ComponentPlayer -> ComponentInput -> PlayerInput.Move chain required by the tank was not found.'
}
foreach ($fieldName in @('Look', 'Move', 'SneakMove', 'VrMove', 'Jump', 'Aim', 'Dig', 'Hit', 'Interact')) {
    if (-not $playerInput.GetField($fieldName, [Reflection.BindingFlags]'Public,Instance')) {
        throw "PlayerInput.$fieldName required by mounted input isolation was not found."
    }
}
if (-not $componentInput.GetField('m_playerInput', [Reflection.BindingFlags]'Public,Instance')) {
    throw 'ComponentInput.m_playerInput required by mounted input isolation was not found.'
}
if (-not $componentLocomotion.GetProperty('LookOrder')) {
    throw 'ComponentLocomotion.LookOrder required by independent mounted aiming was not found.'
}
if (-not $componentDamage.GetProperty('Hitpoints') -or
    -not $componentDamage.GetProperty('AttackResilience') -or
    -not $componentDamage.GetMethod('Damage', [Reflection.BindingFlags]'Public,Instance') -or
    -not $componentDamage.GetMethod('Save', [Reflection.BindingFlags]'Public,Instance')) {
    throw 'ComponentDamage durability/save API required by the finite-life tank was not found.'
}
if (-not $componentHealth.GetMethod('Injure', [Reflection.BindingFlags]'Public,Instance') -or
    -not $componentVitalStats.GetMethod('UpdateTemperature', [Reflection.BindingFlags]'Public,Instance') -or
    -not $componentVitalStats.GetField('fName', [Reflection.BindingFlags]'Public,Static') -or
    -not $componentFlu.GetMethod('FluEffect', [Reflection.BindingFlags]'Public,Instance') -or
    -not $componentFlu.GetField('fName', [Reflection.BindingFlags]'Public,Static')) {
    throw 'Four Saints cold-immunity ABI requires ComponentVitalStats.UpdateTemperature/fName, ComponentHealth.Injure and the distinct ComponentFlu path.'
}
$inputUpdateOrder = [int]$componentInput.GetProperty('UpdateOrder').GetValue([Activator]::CreateInstance($componentInput), $null)
$playerUpdateOrder = [int]$componentPlayer.GetProperty('UpdateOrder').GetValue([Activator]::CreateInstance($componentPlayer), $null)
if ($inputUpdateOrder -ne -10 -or $playerUpdateOrder -ne 0 -or -not ($inputUpdateOrder -lt -5 -and -5 -lt $playerUpdateOrder)) {
    throw "Mounted input redirect order is invalid: ComponentInput=$inputUpdateOrder, redirect=-5, ComponentPlayer=$playerUpdateOrder."
}
foreach ($methodName in @('AddUpdateable', 'RemoveUpdateable')) {
    if (-not $subsystemUpdate.GetMethod($methodName, [Reflection.BindingFlags]'Public,Instance')) {
        throw "SubsystemUpdate.$methodName required by two-seat helper scheduling was not found."
    }
}
if (-not $packageManager.GetMethod('RegisterPackage', [Reflection.BindingFlags]'Public,Static')) {
    throw 'PackageManager.RegisterPackage required by the ATV seat association was not found.'
}
$nativePackageIds = @()
foreach ($type in $loadedTypes) {
    if ($packageInterface.IsAssignableFrom($type) -and -not $type.IsInterface -and -not $type.IsAbstract) {
        try { $nativePackageIds += [int]([Activator]::CreateInstance($type).ID) } catch { }
    }
}
foreach ($reservedPackageId in @(221, 222, 223, 224, 225, 226, 227, 228, 229, 230, 231, 232, 233, 234, 235, 236, 238, 239, 240, 241, 242, 243, 244, 245, 246, 247, 248, 249, 250, 251, 252, 253, 254)) {
    if ($nativePackageIds -contains $reservedPackageId) {
        throw "SCIE-Port package ID $reservedPackageId conflicts with a native x25.01.17 package."
    }
}
if (-not $assembly.GetType('Game.NetWork.Client', $true).GetProperty('PlayerData')) {
    throw 'Client.PlayerData required for authenticated tank fire requests was not found.'
}
$clientType = $assembly.GetType('Game.NetWork.Client', $true)
if ($clientType.GetProperty('Peer').PropertyType -ne $transportAssembly.GetType('LiteNetLib.NetPeer', $true) -or
    -not $clientType.GetProperty('TokenId') -or -not $assembly.GetType('Game.NetWork.NetNode', $true).GetField('Clients')) {
    throw 'Missing registered-server transport/session ABI.'
}
if (-not $clientType.GetProperty('GUID')) {
    throw 'Client.GUID required as the per-player vehicle activation session key was not found.'
}
$netNodeType = $assembly.GetType('Game.NetWork.NetNode', $true)
if (-not $netNodeType.GetProperty('Server')) {
    throw 'NetNode.Server required to route a client activation request and reply was not found.'
}
if (-not ($netNodeType.GetMethods() | Where-Object { $_.Name -eq 'QueuePackage' -and $_.GetParameters().Count -eq 1 })) {
    throw 'NetNode.QueuePackage(IPackage) required for vehicle activation request/reply was not found.'
}
$keyboardType = $engineAssembly.GetType('Engine.Input.Keyboard', $true)
$actionStringType = [Action[string]]
$showKeyboard = @($keyboardType.GetMethods([Reflection.BindingFlags]'Public,Static') | Where-Object {
    $_.Name -eq 'ShowKeyboard' -and
    (($_.GetParameters() | ForEach-Object { $_.ParameterType }).Count -eq 6) -and
    (($_.GetParameters()[0].ParameterType -eq [string]) -and
     ($_.GetParameters()[1].ParameterType -eq [string]) -and
     ($_.GetParameters()[2].ParameterType -eq [string]) -and
     ($_.GetParameters()[3].ParameterType -eq [bool]) -and
     ($_.GetParameters()[4].ParameterType -eq $actionStringType) -and
     ($_.GetParameters()[5].ParameterType -eq [Action]))
})
if ($showKeyboard.Count -eq 0) {
    throw 'Engine.Input.Keyboard.ShowKeyboard(string,string,string,bool,Action<string>,Action) required for the touch password popup was not found.'
}
$engineTimeType = $engineAssembly.GetType('Engine.Time', $true)
$realTimeProperty = $engineTimeType.GetProperty('RealTime', [Reflection.BindingFlags]'Public,Static')
if (-not $realTimeProperty -or $realTimeProperty.PropertyType -ne [double]) {
    throw 'Engine.Time.RealTime static double required to throttle vehicle activation prompts was not found.'
}
$packageWriterType = $assembly.GetType('Game.NetWork.PackageStreamWriter', $true)
if ($packageWriterType.BaseType -ne [IO.BinaryWriter] -or
    -not [IO.BinaryWriter].GetMethod('Write', [Reflection.BindingFlags]'Public,Instance', $null, @([string]), $null)) {
    throw 'PackageStreamWriter.Write(string) (inherited from BinaryWriter) required to serialize the activation code was not found.'
}
$packageReaderType = $assembly.GetType('Game.NetWork.PackageStreamReader', $true)
if ($packageReaderType.BaseType -ne [IO.BinaryReader] -or
    -not [IO.BinaryReader].GetMethod('ReadString', [Reflection.BindingFlags]'Public,Instance', $null, @(), $null)) {
    throw 'PackageStreamReader.ReadString() (inherited from BinaryReader) required to deserialize the activation code was not found.'
}
if (-not $componentBody.GetField('m_childBodies', [Reflection.BindingFlags]'Public,Instance')) {
    throw 'ComponentBody.m_childBodies required to keep the two-seat driver first was not found.'
}
foreach ($propertyName in @('ParentBodyPositionOffset', 'ParentBodyRotationOffset')) {
    $property = $componentBody.GetProperty($propertyName)
    if (-not $property -or -not $property.CanWrite) {
        throw "ComponentBody.$propertyName writable property required by stable independent seats was not found."
    }
}
foreach ($fieldName in @('m_riderOffset', 'm_targetPositionOffset', 'm_targetRotationOffset')) {
    if (-not $componentRider.GetField($fieldName, [Reflection.BindingFlags]'Public,Instance')) {
        throw "ComponentRider.$fieldName required by discrete ATV seat assignment was not found."
    }
}
if (-not $playerInput.GetField('Hit', [Reflection.BindingFlags]'Public,Instance')) {
    throw 'PlayerInput.Hit touch/attack ray required by the tank main gun was not found.'
}
if (-not ($subsystemProjectiles.GetMethods() | Where-Object { $_.Name -eq 'FireProjectile' -and $_.GetParameters().Count -eq 5 })) {
    throw 'SubsystemProjectiles.FireProjectile(value, position, velocity, angularVelocity, owner) was not found.'
}
$vec3 = $engineAssembly.GetType('Engine.Vector3', $true)
$shotArgs = [Type[]]@([int], $vec3, $vec3, $vec3, $assembly.GetType('Game.ComponentCreature', $true))
$addProjectile = $subsystemProjectiles.GetMethod('AddProjectile', $shotArgs)
if ($null -eq $addProjectile -or $addProjectile.ReturnType.FullName -ne 'Game.Projectile') {
    throw 'Missing the native AddProjectile overload used to replicate tank shells with driver ownership.'
}
if (-not ($subsystemExplosions.GetMethods() | Where-Object { $_.Name -eq 'AddExplosion' -and $_.GetParameters().Count -eq 7 })) {
    throw 'SubsystemExplosions.AddExplosion required by tank shell impacts was not found.'
}
$snowballIndex = $snowballBlock.GetField('Index', [Reflection.BindingFlags]'Public,Static,FlattenHierarchy')
if ($null -eq $snowballIndex -or $snowballIndex.GetRawConstantValue() -ne 85) {
    throw 'The audited native SnowballBlock.Index 85 used by the tank-shell sphere is unavailable.'
}
if (-not ($creatureSpawn.GetMethods() | Where-Object { $_.Name -eq 'SpawnCreature' })) {
    throw 'SubsystemCreatureSpawn.SpawnCreature was not found.'
}
foreach ($propertyName in @('IsGravityEnabled', 'IsGroundDragEnabled', 'IsSmoothRiseEnabled', 'MaxSmoothRiseHeight', 'StandingOnValue', 'StandingOnBody', 'Velocity', 'Rotation', 'ImmersionFactor')) {
    if (-not $componentBody.GetProperty($propertyName)) {
        throw "ComponentBody.$propertyName required by the airship was not found."
    }
}
if (-not $componentModel.GetProperty('TextureOverride')) {
    throw 'ComponentModel.TextureOverride required by the airship was not found.'
}
if (-not ($componentModel.GetMethods() | Where-Object { $_.Name -eq 'SetBoneTransform' -and $_.GetParameters().Count -eq 2 })) {
    throw 'ComponentModel.SetBoneTransform required by tank turret articulation was not found.'
}
if ($null -eq $subsystemAudio.GetMethod('CreateSound', [Type[]]@([string])) -or
    $null -eq $subsystemAudio.GetMethod('CalculateListenerDistance', [Type[]]@($engineAssembly.GetType('Engine.Vector3', $true))) -or
    $null -eq $subsystemAudio.GetMethod('CalculateVolume', [Type[]]@([float], [float], [float]))) {
    throw 'SubsystemAudio looping sound creation or distance attenuation API required by helicopter V0.4 was not found.'
}
foreach ($soundProperty in @('State','Volume','Pitch','IsLooped','DisposeOnStop')) {
    if ($null -eq $sound.GetProperty($soundProperty)) {
        throw "Engine.Audio.Sound.$soundProperty required by helicopter V0.4 was not found."
    }
}
foreach ($soundMethod in @('Play','Stop','Dispose')) {
    if ($null -eq $sound.GetMethod($soundMethod, [Type[]]@())) {
        throw "Engine.Audio.Sound.$soundMethod() required by helicopter lifecycle cleanup was not found."
    }
}
$componentCreatureModel = $assembly.GetType('Game.ComponentCreatureModel', $true)
if (-not $componentCreatureModel.GetProperty('EyeRotation')) {
    throw 'ComponentCreatureModel.EyeRotation required by the tank spawn orientation was not found.'
}
$componentCreature = $assembly.GetType('Game.ComponentCreature', $true)
$fourLeggedModel = $assembly.GetType('Game.ComponentFourLeggedModel', $true)
if (-not $componentCreature.GetProperty('ConstantSpawn') -or -not $componentCreature.GetProperty('ComponentCreatureModel')) {
    throw 'ComponentCreature persistence/model API required by the fox was not found.'
}
if ($fourLeggedModel.BaseType -ne $componentCreatureModel -or
    -not $fourLeggedModel.GetMethod('SetModel', [Reflection.BindingFlags]'Public,Instance') -or
    -not $fourLeggedModel.GetField('m_bodyBone', [Reflection.BindingFlags]'Public,Instance')) {
    throw 'Native ComponentFourLeggedModel bone animation API required by the fox was not found.'
}
$spawnSignature = @($creatureSpawn.GetMethods() | Where-Object {
    $_.Name -eq 'SpawnCreature' -and
    $_.GetParameters().Count -eq 3 -and
    $_.GetParameters()[0].ParameterType.FullName -eq 'System.String' -and
    $_.GetParameters()[1].ParameterType.FullName -eq 'Engine.Vector3' -and
    $_.GetParameters()[2].ParameterType.FullName -eq 'System.Boolean'
}) | Select-Object -First 1
if ($null -eq $spawnSignature) {
    throw 'SubsystemCreatureSpawn.SpawnCreature(string, Vector3, bool) required by the manual fox spawner was not found.'
}

$modelWidget = $assembly.GetType('Game.ModelWidget', $true)
$playerModelWidget = $assembly.GetType('Game.PlayerModelWidget', $true)
$clothingWidget = $assembly.GetType('Game.ClothingWidget', $true)
$drawContext = $assembly.GetType('Game.Widget+DrawContext', $true)
$previewDraw = $modelWidget.GetMethod('Draw', [Type[]]@($drawContext))
if ($modelWidget.IsSealed -or -not $previewDraw.IsVirtual -or $previewDraw.IsFinal) {
    throw 'ModelWidget.Draw must allow the native clothing-preview extension.'
}
foreach ($fieldName in @('m_boneTransforms','m_absoluteBoneTransforms','m_shader','m_shaderAlpha')) {
    if (-not $modelWidget.GetField($fieldName, [Reflection.BindingFlags]'Public,Instance,Static')) {
        throw "Missing ModelWidget preview field: $fieldName"
    }
}
if ($playerModelWidget.GetField('m_modelWidget').FieldType -ne $modelWidget -or
    $clothingWidget.GetField('m_outerClothingModelWidget').FieldType -ne $playerModelWidget -or
    -not $clothingWidget.GetField('m_componentPlayer')) {
    throw 'ClothingWidget/PlayerModelWidget mannequin ownership contract changed.'
}
$childrenType = $assembly.GetType('Game.ContainerWidget', $true).GetField('Children').FieldType
foreach ($methodName in @('IndexOf','Insert','Remove')) {
    if (-not ($childrenType.GetMethods() | Where-Object Name -eq $methodName)) {
        throw "Missing widget child replacement method: $methodName"
    }
}
Write-Host 'Native clothing-preview ModelWidget.Draw, bone arrays, shader and owner/child replacement ABI passed.'

Write-Host "SCNET: $gamePath"
Write-Host "Assembly version: $($assemblyName.Version)"
Write-Host 'API marker: 1.42; SC marker: 2.4.10.6; target: .NET Framework 4.7.2'
Write-Host "Native block IDs discovered: $($nativeIds.Count); maximum: $(($nativeIds | Measure-Object -Maximum).Maximum)"
Write-Host 'Loader, block registration, creature/four-legged model, Kelly plant, industrial furniture, mounted-input/seat scheduling, tank durability, water/rail/land transport mount-spawn-body, helicopter audio lifecycle/attenuation, vehicle activation popup/network ABI (Client.GUID, NetNode.Server/QueuePackage, Keyboard.ShowKeyboard, Engine.Time.RealTime, package payload) and reserved ID checks passed.'

# Helicopter V0.5 uses these exact widget/touch surfaces rather than a guessed drag API.
$widget = $assembly.GetType('Game.Widget', $true)
$widgetInput = $assembly.GetType('Game.WidgetInput', $true)
$touchLocation = $engineAssembly.GetType('Engine.Input.TouchLocation', $true)
foreach ($member in @('ScreenToWidget','WidgetToScreen','HitTestGlobal','UpdateCeases')) {
    if (-not @($widget.GetMethods() | Where-Object Name -eq $member).Count) { throw "Missing flight HUD Widget.$member" }
}
if (-not $widgetInput.GetProperty('TouchLocations') -or -not $touchLocation.GetField('Id') -or -not $touchLocation.GetField('State')) {
    throw 'Missing per-finger touch ABI for collective control.'
}
Write-Host 'Helicopter V0.5 per-finger touch and coordinate-transform ABI passed.'
