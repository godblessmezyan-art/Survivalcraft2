param([Parameter(Mandatory)][string]$GameDir, [Parameter(Mandatory)][string]$AssemblyPath)
$ErrorActionPreference = 'Stop'
foreach ($file in 'Engine.dll','EntitySystem.dll','LiteNetLib.dll','Survivalcraft.exe') {
    [void][Reflection.Assembly]::LoadFrom((Join-Path $GameDir $file))
}
$mod = [Reflection.Assembly]::LoadFrom((Resolve-Path $AssemblyPath))
$behaviorType = $mod.GetType('SCIEPort.Features.Tanks.SubsystemTankShellBlockBehavior', $true)
$shells = [Activator]::CreateInstance($behaviorType)
$instance = [Reflection.BindingFlags]'Instance, NonPublic, Public'
$fire = $behaviorType.GetMethod('TryFire', $instance)
$active = $behaviorType.GetMethod('HasActiveShell', $instance)
$removed = $behaviorType.GetMethod('OnProjectileRemoved', $instance)
$checks = 0
function Check([bool]$ok, [string]$message) {
    $script:checks++
    if (!$ok) { throw $message }
}

# All data in this probe lives in this process, including the native packet queue.
$terrain = [Game.SubsystemTerrain]::new()
$terrain.Terrain = [Game.Terrain]::new()
[void]$terrain.Terrain.AllocateChunk(0,0)
$bodies = [Game.SubsystemBodies]::new()
$projectiles = [Game.SubsystemProjectiles]::new()
$projectiles.m_subsystemTerrain = $terrain
$projectiles.m_subsystemGameInfo = [Game.SubsystemGameInfo]::new()
$explosions = [Game.SubsystemExplosions]::new()
$explosions.m_subsystemBodies = $bodies
[Game.SubsystemBlockBehavior].GetProperty('SubsystemTerrain').SetValue($shells,$terrain)
$behaviorType.GetField('m_projectiles',$instance).SetValue($shells,$projectiles)
$behaviorType.GetField('m_explosions',$instance).SetValue($shells,$explosions)
$behaviorType.GetField('m_bodies',$instance).SetValue($shells,$bodies)
[Game.BlocksManager]::Blocks[1] = [Game.GraniteBlock]::new()
[Game.BlocksManager]::Blocks[1].IsCollidable = $true
[Game.BlocksManager]::Blocks[926] = [Activator]::CreateInstance($mod.GetType('SCIEPort.Features.Tanks.TankShellBlock'))
[Game.BlocksManager]::Blocks[926].ProjectileTipOffset = .45
$player = [Game.ComponentPlayer]::new()
$entity = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([GameEntitySystem.Entity])
$entity.EntityId = 27
[GameEntitySystem.Component].GetField('m_entity',$instance).SetValue($player,$entity)
$player.PlayerData = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([Game.PlayerData])
$player.m_subsystemPlayerStats = [Game.SubsystemPlayerStats]::new()
$player.ComponentBody = [Game.ComponentBody]::new()
$tank = [Game.ComponentBody]::new()
$pivot = [Engine.Vector3]::new(.5,8.5,.5)
$muzzle = [Engine.Vector3]::new(3.5,8.5,.5)
$tank.Position = [Engine.Vector3]::new(.5,7,.5)
$tank.BoxSize = [Engine.Vector3]::new(3.6,2.1,5.9)
$player.ComponentBody.Position = [Engine.Vector3]::new(.5,8,.5)
$player.ComponentBody.BoxSize = [Engine.Vector3]::new(.7,1.8,.7)
$bodies.AddBody($tank)
$bodies.AddBody($player.ComponentBody)
$source = [object]::new()
$arguments = [object[]]@($source,$player,$tank,$pivot,$muzzle,[Engine.Vector3]::UnitX)
$face = [Game.CellFace]::new(12,8,0,3)
$body = [Game.ComponentBody]::new()
$body.BoxSize = [Engine.Vector3]::new(1,1,1)
$body.Position = [Engine.Vector3]::new(8.9,8,.5)

[Game.NetWork.CommonLib]::WorkType = [Game.NetWork.WorkType]::Client
Check (!($fire.Invoke($shells,$arguments))) 'Client created a local shot'
Check ($projectiles.Projectiles.Count -eq 0) 'Client added a projectile'
[Game.NetWork.CommonLib]::WorkType = [Game.NetWork.WorkType]::Server
$terrain.Terrain.SetCellValueFast(2,8,0,1)
Check ($fire.Invoke($shells,$arguments)) 'Wall inside muzzle clearance swallowed the shot'
Check ($explosions.m_queuedExplosions.Count -eq 1 -and $explosions.m_queuedExplosions[0].X -eq 2) 'Wrong near-wall impact'
Check ($projectiles.Projectiles.Count -eq 0) 'Shell passed through near wall'
$terrain.Terrain.SetCellValueFast(2,8,0,0)
$terrain.Terrain.SetCellValueFast(12,8,0,1)
Check ($fire.Invoke($shells,$arguments)) 'Open-air shot failed'
$shell = $projectiles.Projectiles[0]
Check ($shell.Owner -eq $player -and $shell.Position -eq $muzzle) 'Authority lost shell attribution or relocated muzzle'
$queue = [Game.NetWork.NetNode].GetField('PendingPackages',$instance).GetValue([Game.NetWork.CommonLib]::Net)
$packet = $queue[$queue.Count-1]
Check ($packet.ID -eq 28 -and $packet.m_ownerId -eq 27 -and !$packet.m_isFireProjectile -and $packet.m_position -eq $muzzle) 'Native replication changed position, owner or creation mode'
Check ($player.PlayerStats.RangedAttacks -eq 2) 'Wrong native attack statistic'
Check ($active.Invoke($shells,@($source))) 'Source tank lost its active shot'
Check (!($active.Invoke($shells,@([object]::new())))) 'Unrelated tank blocked by another shot'
[void]$shells.OnHitAsProjectile($face,$body,$shell)
Check ($explosions.m_queuedExplosions[1].X -eq 8 -and $explosions.m_queuedExplosions[1].Miner -eq $player.PlayerData) 'Body in front of terrain hit wrong cell or lost shooter'
[void]$shells.OnHitAsProjectile($face,$body,$shell)
Check ($shell.ToRemove -and $explosions.m_queuedExplosions.Count -eq 2) 'Repeated impact or surviving shell'
Check (!($active.Invoke($shells,@($source)))) 'Impact retained source'
[Game.NetWork.CommonLib]::WorkType = [Game.NetWork.WorkType]::Local
Check ($fire.Invoke($shells,$arguments)) 'Local shot failed'
$body.Position = [Engine.Vector3]::new(15,8,.5)
[void]$shells.OnHitAsProjectile($face,$body,$projectiles.Projectiles[1])
Check ($explosions.m_queuedExplosions[2].X -eq 12) 'Terrain in front of body lost its impact'
[void]$fire.Invoke($shells,$arguments)
$ordinary = $projectiles.Projectiles[2]
[void]$removed.Invoke($shells,@($ordinary))
[void]$shells.OnHitAsProjectile($face,$null,$ordinary)
Check ($explosions.m_queuedExplosions.Count -eq 3 -and !($active.Invoke($shells,@($source)))) 'Ordinary removal or late callback produced explosion'
$body.Position = [Engine.Vector3]::new(3,8,.5)
$bodies.AddBody($body)
Check ($fire.Invoke($shells,$arguments)) 'Close body blocked the shot without a hit'
Check ($explosions.m_queuedExplosions.Count -eq 4 -and $explosions.m_queuedExplosions[3].X -eq 2) 'Close body missed in muzzle sweep'
Check ($player.PlayerStats.RangedHits -eq 1 -and $projectiles.Projectiles.Count -eq 3) 'Close body produced an extra projectile or lost hit statistic'
$shells.Dispose()
Write-Output "Tank native shell probe passed ($checks checks)."
