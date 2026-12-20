param([Parameter(Mandatory=$true)][string]$GameDir,[string]$AssemblyPath,[string]$Package)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
foreach($file in @('Engine.dll','EntitySystem.dll','Survivalcraft.exe','LiteNetLib.dll')){[void][Reflection.Assembly]::LoadFrom((Join-Path $GameDir $file))}
$assets=Join-Path $root 'src/SCIEPort/Assets'
$all=@{}
foreach($t in [Game.Block].Assembly.GetTypes()) {if($t.IsSubclassOf([Game.Block])){$f=$t.GetField('Index');if($f -and $f.IsLiteral){$all[[int]$f.GetRawConstantValue()]=$t.FullName}}}
if($all.ContainsKey(1021)){throw 'Cat ID 1021 conflicts with native target'}
$models=@{Fox=6;Rabbit=6;Chicken=7;Cat=6}
foreach($name in $models.Keys){
    $path=Join-Path $assets ('Models/'+$name+'.dae')
    $stream=[IO.File]::OpenRead($path)
    try{$model=[Engine.Media.ModelData]::Load($stream)}finally{$stream.Dispose()}
    if($model.Bones.Count -ne $models[$name] -or $model.Meshes.Count -ne $models[$name]){throw "Native model shape failed: $name"}
    $required=if($name -eq 'Chicken'){@('Body','Neck','Head','Leg1','Leg2','Wing1','Wing2')}else{@('Body','Head','Leg1','Leg2','Leg3','Leg4')}
    foreach($bone in $required){if($model.Bones.Name -notcontains $bone){throw "Missing native bone $name/$bone"}}
    [xml]$dae=Get-Content -LiteralPath $path -Raw -Encoding UTF8
    $triangles=0;foreach($tri in $dae.SelectNodes("//*[local-name()='triangles']")){$triangles += [int]$tri.count}
    if($triangles -lt 400 -or $triangles -gt 1000){throw "Wildlife triangle budget failed: $name/$triangles"}
    Write-Host "Wildlife native import: $name $($model.Bones.Count) bones/$($model.Meshes.Count) meshes/$triangles triangles"
}
$arthropods=@{SandScorpion=14;FiddlerCrab=11}
$worldModels=@{}
foreach($name in $arthropods.Keys){
    $path=Join-Path $assets ('Models/'+$name+'.dae')
    $stream=[IO.File]::OpenRead($path)
    try{$model=[Engine.Media.ModelData]::Load($stream)}finally{$stream.Dispose()}
    $worldModels[$name]=$model
    if($model.Bones.Count -ne $arthropods[$name] -or $model.Meshes.Count -ne $arthropods[$name]){
        throw "Arthropod bones/native meshes failed: $name"
    }
    foreach($side in @('L','R')){
        if($model.Bones.Name -notcontains "Claw$side"){throw "Missing $name claw $side"}
        foreach($i in 1..4){if($model.Bones.Name -notcontains "Leg$side$i"){throw "Missing $name leg $side$i"}}
    }
    if($name -eq 'SandScorpion'){
        foreach($i in 1..3){if($model.Bones.Name -notcontains "Tail$i"){throw "Missing scorpion tail bone $i"}}
    }
    [xml]$dae=Get-Content -LiteralPath $path -Raw -Encoding UTF8
    $triangles=($dae.SelectNodes("//*[local-name()='triangles']") | ForEach-Object {[int]$_.count} | Measure-Object -Sum).Sum
    if($triangles -gt 1450 -or $triangles -lt 500){throw "Arthropod triangle budget failed: $name/$triangles"}
    Write-Host "Arthropod native import: $name $($model.Bones.Count) bones/$($model.Meshes.Count) meshes/$triangles triangles"
}
$large=@{
    MossbackTurtle=@('Body','Head','Tail','LegL1','LegR1','LegL2','LegR2')
    Anubis=@('Body','Head','Leg1','Leg2','Hand1','Hand2')
    Ammit=@('Body','Head','Jaw','Leg1','Leg2','Leg3','Leg4')
    Yeti=@('Body','Head','Leg1','Leg2','Hand1','Hand2')
    CloudwingRay=@('Body','WingL','WingR','WingTipL','WingTipR','Tail1','Tail2')
    RoyalGuard=@('Body','Torso','Head','ArmL','ArmR','ForearmR','Cape','LegL','LegR')
    CastleGuard=@('Body','Torso','Head','ArmL','ArmR','ForearmR','Cape','LegL','LegR','Spear')
    RoyalArcher=@('Body','Torso','Head','ArmL','ArmR','ForearmR','Cape','LegL','LegR','Bow','StringUpper','StringLower')
}
foreach($name in $large.Keys){
    $file=Join-Path $assets ('Models/'+$name+'.dae')
    $inputStream=[IO.File]::OpenRead($file)
    try{$model=[Engine.Media.ModelData]::Load($inputStream)}finally{$inputStream.Dispose()}
    if ($name -in @('Yeti','Anubis')) {
        $body=$model.Bones[0]
        if($body.Name -ne 'Body' -or $body.ParentBoneIndex -ne -1 -or $body.Transform.M23 -ne -1 -or $body.Transform.M32 -ne 1){
            throw 'Yeti must map the native HumanModel local Z axis to world up'
        }
        foreach($bone in $model.Bones){
            if($bone.Name -ne 'Body' -and $bone.ParentBoneIndex -ne 0){throw "Yeti detached bone $($bone.Name)"}
        }
    }
    $worldModels[$name]=$model
    $requiredBones=$large[$name].Count
    if($model.Bones.Count -ne $requiredBones -or $model.Meshes.Count -ne $requiredBones){throw "Wildlife model shape failed: $name"}
    foreach($bone in $large[$name]){if($model.Bones.Name -notcontains $bone){throw "Missing $name/$bone"}}
    [xml]$dae=Get-Content -LiteralPath $file -Raw -Encoding UTF8
    $triangleCount=($dae.SelectNodes("//*[local-name()='triangles']") | ForEach-Object {[int]$_.count} | Measure-Object -Sum).Sum
    $limit=if($name -in @('CastleGuard','RoyalArcher')){3900}else{2750}
    if($triangleCount -lt 900 -or $triangleCount -gt $limit){throw "Large wildlife triangle budget failed: $name/$triangleCount"}
    Write-Host "Wildlife native import: $name, $requiredBones bones, $triangleCount triangles"
}
if($all.ContainsKey(861)){throw 'Anubis heart ID conflict'}
$heartStream=[IO.File]::OpenRead((Join-Path $assets 'Models/AnubisHeart.dae'))
try{$heart=[Engine.Media.ModelData]::Load($heartStream)}finally{$heartStream.Dispose()}
if($heart.Bones.Count -ne 1 -or $heart.Meshes.Count -ne 1){throw 'Invalid Anubis heart'}
if($all.ContainsKey(891)){throw 'Large wildlife spawner ID 891 conflicts with native target'}
if($all.ContainsKey(864) -or $all.ContainsKey(863) -or $all.ContainsKey(862)){throw 'Guard spawner conflict with native target'}
foreach($id in 887..889){if($all.ContainsKey($id)){throw "Arthropod block ID $id conflicts with native target"}}
$rows=@(Import-Csv -LiteralPath (Join-Path $assets 'Blocks/Creatures.csv') -Delimiter ';' -Encoding UTF8)
foreach($name in $models.Keys){$row=@($rows|Where-Object {$_.'Class Name' -eq ($name+'SpawnBlock')});if($row.Count -ne 1 -or $row[0].DefaultCategory -ne 'SCIEPort.Nature' -or $row[0].Behaviors -ne ('SCIEPort'+$name+'SpawnBehavior')){throw "Creative item mapping failed $name"}}
$heartRow=@($rows|Where-Object {$_.'Class Name' -eq 'AnubisHeartBlock'})
if($heartRow.Count -ne 1 -or $heartRow[0].DefaultCategory -ne 'SCIEPort.Nature' -or $heartRow[0].IsPlaceable -ne 'FALSE'){throw 'Heart category'}
$largeSpawner=@($rows|Where-Object {$_.'Class Name' -eq 'LargeWildlifeSpawnBlock'})
if($largeSpawner.Count -ne 1 -or $largeSpawner[0].DefaultCategory -ne 'SCIEPort.Nature' -or
    $largeSpawner[0].Behaviors -ne 'SCIEPortLargeWildlifeSpawnBehavior' -or $largeSpawner[0].IsPlaceable -ne 'FALSE'){
    throw 'Large wildlife creative entry failed'
}
$guardSpawner=@($rows|Where-Object {$_.'Class Name' -eq 'RoyalGuardSpawnBlock'})
if($guardSpawner.Count -ne 1 -or $guardSpawner[0].DefaultCategory -ne 'SCIEPort.Nature' -or
    $guardSpawner[0].Behaviors -ne 'SCIEPortRoyalGuardSpawnBehavior' -or $guardSpawner[0].IsPlaceable -ne 'FALSE' -or
    $guardSpawner[0].DefaultCreativeData -ne '0'){throw 'Royal guard creative entry failed'}
$patrolSpawner=@($rows|Where-Object {$_.'Class Name' -eq 'CastleGuardSpawnBlock'})
if($patrolSpawner.Count -ne 1 -or $patrolSpawner[0].DefaultCategory -ne 'SCIEPort.Nature' -or
    $patrolSpawner[0].Behaviors -ne 'SCIEPortRoyalGuardSpawnBehavior' -or $patrolSpawner[0].IsPlaceable -ne 'FALSE' -or
    $patrolSpawner[0].DefaultCreativeData -ne '0'){throw 'Castle guard creative entry failed'}
$archerSpawner=@($rows|Where-Object {$_.'Class Name' -eq 'RoyalArcherSpawnBlock'})
if($archerSpawner.Count -ne 1 -or $archerSpawner[0].DefaultCategory -ne 'SCIEPort.Nature' -or
    $archerSpawner[0].Behaviors -ne 'SCIEPortRoyalGuardSpawnBehavior' -or $archerSpawner[0].IsPlaceable -ne 'FALSE' -or
    $archerSpawner[0].DefaultCreativeData -ne '0'){throw 'Royal archer creative entry failed'}
Add-Type -AssemblyName System.Drawing
$yeti=[Drawing.Bitmap]::FromFile((Join-Path $assets 'Textures/Yeti.png'))
try{
    if($yeti.Width -ne 128 -or $yeti.Height -ne 128){throw 'Yeti coat atlas dimensions'}
    for($y=0;$y -lt 128;$y++){for($x=0;$x -lt 128;$x++){if($yeti.GetPixel($x,$y).A -ne 255){throw 'Yeti texture must be opaque'}}}
}finally{$yeti.Dispose()}
$largeImage=[Drawing.Bitmap]::FromFile((Join-Path $assets 'Textures/LargeWildlife.png'))
try{
    if($largeImage.Width -ne 128 -or $largeImage.Height -ne 32){throw 'Large wildlife texture atlas dimensions'}
    for($y=0;$y -lt 32;$y++){for($x=0;$x -lt 128;$x++){if($largeImage.GetPixel($x,$y).A -ne 255){throw 'Large wildlife atlas must be opaque'}}}
}finally{$largeImage.Dispose()}
$image=[Drawing.Bitmap]::FromFile((Join-Path $assets 'Textures/WildlifePalette.png'))
try{if($image.Width -ne 128 -or $image.Height -ne 8){throw 'Wildlife atlas dimensions changed'};for($y=0;$y -lt 8;$y++){for($x=0;$x -lt 128;$x++){if($image.GetPixel($x,$y).A -ne 255){throw 'Wildlife atlas must be opaque'}}}}finally{$image.Dispose()}
if($AssemblyPath){
    $mod=[Reflection.Assembly]::LoadFrom([IO.Path]::GetFullPath($AssemblyPath))
    $compiler=New-Object Microsoft.CSharp.CSharpCodeProvider
    $options=New-Object System.CodeDom.Compiler.CompilerParameters;$options.GenerateInMemory=$true
    foreach($file in @('Engine.dll','EntitySystem.dll','Survivalcraft.exe','LiteNetLib.dll')){[void]$options.ReferencedAssemblies.Add((Join-Path $GameDir $file))}
    foreach($file in @('System.dll','System.Core.dll','System.Xml.dll','System.Xml.Linq.dll')){[void]$options.ReferencedAssemblies.Add($file)}
    $sources=[string[]]@((Join-Path $root 'tests/SCIEPort.DevouringEye.Tests/NativeApiProbe.cs'),(Join-Path $root 'tests/SCIEPort.Ecology.Tests/WildlifeNativeProbe.cs'),(Join-Path $root 'tests/SCIEPort.Creatures.NativeTests/IdleMotionNativeProbe.cs'))
    $result=$compiler.CompileAssemblyFromFile($options,$sources)
    if($result.Errors.HasErrors){throw (($result.Errors|ForEach-Object ToString)-join "`n")}
    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.Xml.Linq
    $bytes=$result.CompiledAssembly.GetType('DevouringNativeApiProbe').GetMethod('DecodeContent').Invoke($null,@(,[IO.File]::ReadAllBytes((Join-Path $GameDir 'Content.scpak'))))
    $stream=[IO.MemoryStream]::new($bytes);$zip=[IO.Compression.ZipArchive]::new($stream)
    try{
        $reader=[IO.StreamReader]::new($zip.GetEntry('Assets/Database.xml').Open());try{$xml=[System.Xml.Linq.XElement]::Parse($reader.ReadToEnd())}finally{$reader.Dispose()}
        foreach($xdb in Get-ChildItem (Join-Path $assets 'Database') -Filter *.xdb){$s=$xdb.OpenRead();try{[ModsManager]::CombineDataBase($xml,$s)}finally{$s.Dispose()}}
        $checks=$result.CompiledAssembly.GetType('WildlifeNativeProbe').GetMethod('Run').Invoke($null,@($xml,$mod,$worldModels['RoyalGuard'],$worldModels['SandScorpion'],$worldModels['CastleGuard'],$worldModels['RoyalArcher'],([string]$assets)))
        Write-Host "Wildlife native database, behavior and world shader capacity checks: $checks"
    }finally{$zip.Dispose();$stream.Dispose()}
}
if($Package){
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip=[IO.Compression.ZipFile]::OpenRead([IO.Path]::GetFullPath($Package))
    try{
        foreach($name in @($models.Keys) + @($arthropods.Keys) + @($large.Keys)){
            if(-not $zip.GetEntry('Assets/Models/'+$name+'.dae')){throw "Packaged wildlife missing $name"}
        }
        foreach($entry in @('Assets/Textures/WildlifePalette.png','Assets/Textures/WildArthropods.png','Assets/Database/WildArthropods.xdb','Assets/Textures/LargeWildlife.png','Assets/Textures/Yeti.png','Assets/Database/Yeti.xdb','Assets/Database/Anubis.xdb','Assets/Models/AnubisHeart.dae','Assets/Textures/Anubis.png','Assets/Database/LargeWildlife.xdb','Assets/Textures/RoyalGuard.png','Assets/Database/RoyalGuard.xdb','Assets/Textures/CastleGuard.png','Assets/Textures/RoyalArcher.png')){
            if(-not $zip.GetEntry($entry)){throw "Packaged wildlife missing $entry"}
        }
    }finally{$zip.Dispose()}
}
