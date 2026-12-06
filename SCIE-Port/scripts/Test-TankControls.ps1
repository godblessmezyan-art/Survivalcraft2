[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$GameDir,
    [Parameter(Mandatory)][string]$AssemblyPath
)

$ErrorActionPreference = 'Stop'
foreach ($name in @('Engine.dll', 'EntitySystem.dll', 'Survivalcraft.exe')) {
    [void][Reflection.Assembly]::LoadFrom((Join-Path $GameDir $name))
}
$mod = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $AssemblyPath).Path)
$privateInstance = [Reflection.BindingFlags]'Instance,NonPublic'
function Assert-True([bool]$Result, [string]$Check) { if (-not $Result) { throw $Check } }

$targetType = $mod.GetType('SCIEPort.Features.Tanks.TankFireHud+FireTouchTarget', $true)
$target = [Activator]::CreateInstance($targetType, $true)
$consume = $targetType.GetMethod('ConsumePress', $privateInstance)
$root = [Game.CanvasWidget]::new()
$root.WidgetsHierarchyInput = [Game.WidgetInput]::new([Game.WidgetInputDevice]::Touch)
$root.IsHitTestVisible = $false
$movement = [Game.TouchInputWidget]::new()
$moveSlot = [Game.CanvasWidget]::new()
$moveSlot.Size = [Engine.Vector2]::new(100, 100)
$moveSlot.Children.Add($movement)
$fireSlot = [Game.CanvasWidget]::new()
$fireSlot.Size = [Engine.Vector2]::new(76, 76)
$root.Children.Add($moveSlot)
$root.Children.Add($fireSlot)
$root.SetWidgetPosition($moveSlot, [Engine.Vector2]::Zero)
$root.SetWidgetPosition($fireSlot, [Engine.Vector2]::new(420, 240))
$fireSlot.Children.Add($target)
$root.Measure([Engine.Vector2]::new(640, 360))
$root.Arrange([Engine.Vector2]::Zero, [Engine.Vector2]::new(640, 360))

$touches = [Engine.Input.Touch].GetField('m_touchLocations').GetValue($null)
function Add-Touch([int]$Id, [Engine.Input.TouchLocationState]$State, [float]$X, [float]$Y) {
    $touches.Add((New-Object Engine.Input.TouchLocation -Property @{
        Id = $Id; State = $State; Position = [Engine.Vector2]::new($X, $Y)
    }))
}
try {
    Add-Touch 1 Moved 50 50
    Add-Touch 2 Pressed 458 278
    $target.Update()
    Assert-True ($consume.Invoke($target, $null)) 'Driver can fire while the other finger moves the joystick.'
    Assert-True (!$consume.Invoke($target, $null)) 'A second simulation step must not replay the same press.'
    foreach ($state in @('Moved', 'Released')) {
        $touches.Clear()
        Add-Touch 2 $state 460 281
        $target.Update()
        Assert-True (!$consume.Invoke($target, $null)) "Fire must not repeat on $state."
    }
    $touches.Clear()
    Add-Touch 1 Pressed 50 50
    $target.Update()
    Assert-True (!$consume.Invoke($target, $null)) 'A press on the movement control must not fire.'
    $touches.Clear()
    Add-Touch 3 Pressed 458 278
    $target.Update()
    $target.UpdateCeases()
    Assert-True (!$consume.Invoke($target, $null)) 'Hiding the control must clear a pending press.'
} finally {
    $touches.Clear()
}

$driveType = $mod.GetType('SCIEPort.Features.Tanks.ComponentTankDrive', $true)
$drive = [Activator]::CreateInstance($driveType)
$turretType = $driveType.GetNestedType('TurretUpdate', 'NonPublic')
$turret = $turretType.GetConstructors($privateInstance)[0].Invoke(@($drive))
Assert-True ([int]$drive.UpdateOrder -gt [int][Game.UpdateOrder]::Input -and
    [int]$drive.UpdateOrder -lt [int][Game.UpdateOrder]::Default) 'Mounted input must be consumed before ComponentPlayer.'
Assert-True ([int]$turret.UpdateOrder -gt [int][Game.UpdateOrder]::Views) 'Turret aiming must use the updated camera and body poses.'
Write-Host 'Native tank touch and update order checks passed.'
