param([Parameter(Mandatory=$true)][string]$GameDir,[string]$AssemblyPath,[string]$Package,[string]$MeshOutput)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
foreach($file in @('Engine.dll','EntitySystem.dll','Survivalcraft.exe')){[void][Reflection.Assembly]::LoadFrom((Join-Path $GameDir $file))}
$csvPaths=@('Architecture.csv','AzureArchitecture.csv') | ForEach-Object { Join-Path $root ('src/SCIEPort/Assets/Blocks/'+$_) }
$atlas=Join-Path $root 'src/SCIEPort/Assets/Textures/AzureArchitecture.png'
$atlasStream=[IO.File]::OpenRead($atlas)
try{$atlasImage=[Engine.Media.Image]::Load($atlasStream)}finally{$atlasStream.Dispose()}
if($atlasImage.Width -ne 64 -or $atlasImage.Height -ne 16 -or $atlasImage.GetPixel(8,8).R -ne 255 -or $atlasImage.GetPixel(24,8).R -ge 255){
    throw 'Azure architecture atlas has invalid dimensions or swatches'
}
$rows=@(Import-Csv -LiteralPath $csvPaths -Delimiter ';' -Encoding UTF8)
if($rows.Count -ne 22){throw 'Architecture needs all twenty-two families'}
$ids=@{}
foreach($type in [Game.Block].Assembly.GetTypes()){
    if(-not $type.IsSubclassOf([Game.Block])){continue}
    $field=$type.GetField('Index');if($field -and $field.IsLiteral){$ids[[int]$field.GetRawConstantValue()]=$type.FullName}
}
foreach($row in $rows){
    $id=[int]$row.DisplayOrder
    if(($id -notin (865..879) -and $id -notin (1014..1020)) -or $ids.ContainsKey($id)){throw "Architectural ID $id conflicts with target native blocks"}
    $behavior=if($id -in @(865,866,867,868,874,875,876,878)){'SCIEPortHomeFurniture'}else{''}
    $placeable=if($id -eq 866){'FALSE'}else{'TRUE'}
    if($row.DefaultCategory -ne 'SCIEPort.Structures' -or [string]$row.Behaviors -ne $behavior -or $row.DefaultCreativeData -ne '0' -or $row.IsPlaceable -ne $placeable){throw "Invalid architectural registration $id"}
}

function Test-AzureTerrainLight($assembly, [string]$azureCsv) {
    Add-Type -AssemblyName System.IO.Compression
    $privateStatic = [Reflection.BindingFlags]'NonPublic,Static'
    $decode = [Game.Block].Assembly.GetType('Game.SurvivalCraftModEntity').GetMethod('GetDecipherStream', $privateStatic)
    $content = [IO.File]::OpenRead((Join-Path $GameDir 'Content.scpak'))
    try { $decoded = $decode.Invoke($null, @($content)) } finally { $content.Dispose() }
    $archive = [IO.Compression.ZipArchive]::new($decoded)
    try {
        $reader = [IO.StreamReader]::new($archive.GetEntry('Assets/BlocksData.txt').Open())
        try { $nativeRows = $reader.ReadToEnd() -split '\r?\n' } finally { $reader.Dispose() }
    } finally { $archive.Dispose() }

    $blocks = [Game.BlocksManager]::Blocks
    $previous = $blocks.Clone()
    try {
        $air = [Game.AirBlock]::new()
        for ($i = 0; $i -lt $blocks.Length; $i++) { $blocks[$i] = $air }
        $torch = [Game.TorchBlock]::new()
        $torch.BlockIndex = [Game.TorchBlock]::Index
        $blocks[$torch.BlockIndex] = $torch
        $baseLighting = $nativeRows | Where-Object { $_ -match '^(AirBlock|TorchBlock);' }
        [Game.BlocksManager]::LoadBlocksData((@($nativeRows[0]) + @($baseLighting)) -join "`n")

        $rows = [IO.File]::ReadAllLines($azureCsv)
        $emitters = @($rows | Where-Object { $_ -match '^Azure(Lighting|Storage)Block;' })
        foreach ($row in $emitters) {
            $type = $assembly.GetType('SCIEPort.Features.Architecture.' + $row.Split(';')[0], $true)
            $block = [Activator]::CreateInstance($type)
            $block.BlockIndex = $type.GetField('Index').GetRawConstantValue()
            $blocks[$block.BlockIndex] = $block
        }
        [Game.BlocksManager]::LoadBlocksData((@($rows[0]) + $emitters) -join "`n")

        $flags = [Reflection.BindingFlags]'Public,NonPublic,Instance'
        $updaterType = [Game.TerrainUpdater]
        $terrainField = $updaterType.GetField('m_terrain', $flags)
        $sources = $updaterType.GetField('m_lightSources', $flags)
        $sunlight = $updaterType.GetMethod('GenerateChunkSunLightAndHeight', $flags)
        $collect = $updaterType.GetMethod('GenerateChunkLightSources', $flags)
        $propagate = $updaterType.GetMethod('PropagateLight', $flags)
        function Get-DarkChunkLight([int]$id, [int]$data) {
            $terrain = [Game.Terrain]::new()
            try {
                $chunk = $terrain.AllocateChunk(0, 0)
                # Rebuild with an old saved light value and no sky illumination.
                $chunk.SetCellValueFast(7, 64, 8, [Game.Terrain]::MakeBlockValue($id, 8, $data))
                $updater = [Runtime.Serialization.FormatterServices]::GetUninitializedObject($updaterType)
                $terrainField.SetValue($updater, $terrain)
                $sources.SetValue($updater, [Activator]::CreateInstance($sources.FieldType))
                [void]$sunlight.Invoke($updater, @($chunk, 0))
                [void]$collect.Invoke($updater, @($chunk))
                [void]$propagate.Invoke($updater, @())
                if ([Game.Terrain]::ExtractData($chunk.GetCellValueFast(7, 64, 8)) -ne $data) {
                    throw "Light rebuild changed saved DATA for $id/$data"
                }
                @(7, 8, 11, 14 | ForEach-Object { $chunk.GetCellLightFast($_, 64, 8) })
            } finally { $terrain.Dispose() }
        }

        $reference = (Get-DarkChunkLight $torch.BlockIndex 4) -join ','
        if ($reference -ne '15,14,11,8' -or $torch.DefaultEmittedLightAmount -ne 15) {
            throw "Unexpected native torch baseline: $reference"
        }
        foreach ($id in @(865, 876)) {
            $lastForm = if ($id -eq 865) { 4 } else { 7 }
            foreach ($form in 0..$lastForm) {
                $lights = if ($id -eq 865) { $form -in @(2, 3) } else { $form -ne 3 }
                foreach ($data in ($form * 8), ($form * 8 + 64)) {
                    if ($id -eq 865 -and !$lights -and $data -ge 64) { continue }
                    $expected = if ($lights -and $data -lt 64) { $reference } else { '0,0,0,0' }
                    $profile = (Get-DarkChunkLight $id $data) -join ','
                    if ($profile -ne $expected) { throw "Terrain light $id/$data expected $expected, got $profile" }
                }
            }
        }
        Write-Host "Azure terrain lights match the native torch ($reference). Closed fixtures, chains and unlit cabinets read zero."
    } finally { [Array]::Copy($previous, $blocks, $blocks.Length) }
}

if($AssemblyPath){
    $assembly=[Reflection.Assembly]::LoadFrom([IO.Path]::GetFullPath($AssemblyPath));$flags=[Reflection.BindingFlags]'Static,NonPublic'
    $geometry=$assembly.GetType('SCIEPort.Features.Architecture.ArchitectureGeometry',$true)
    $build=$geometry.GetMethod('Build',$flags);$samples=@();$all=@{}
    foreach($type in $assembly.GetTypes()){
        if($type.IsAbstract -or -not $type.IsSubclassOf([Game.Block])){continue}
        $field=$type.GetField('Index');if($field -and $field.IsLiteral){$id=[int]$field.GetRawConstantValue();if($all.ContainsKey($id)){throw "Duplicate owned ID $id"};$all[$id]=$type.FullName}
    }
    foreach($row in $rows){
        $type=$assembly.GetType('SCIEPort.Features.Architecture.'+$row.'Class Name',$true);$block=[Activator]::CreateInstance($type)
        $id=[int]$type.GetField('Index').GetRawConstantValue();$block.BlockIndex=$id
        if($id -ne [int]$row.DisplayOrder){throw 'Architecture CSV/id mismatch'}
        foreach($value in $block.GetCreativeValues()){
            $data=[Game.Terrain]::ExtractData($value);$shape=$build.Invoke($null,@($id,$data))
            $expected=0
            if($id -eq 1017){$expected=12}
            if($id -eq 876 -and ($data -shr 3) -ne 3){$expected=15}
            if($id -eq 877 -and $data -eq 0){$expected=13}
            if($id -eq 865 -and ($data -shr 3) -in @(2,3)){$expected=15}
            if($block.GetEmittedLightAmount($value) -ne $expected){throw "Architecture native lighting mismatch for $id/$data"}
            if($MeshOutput -and ($data -band 7) -eq 0){
                $parts=@()
                foreach($part in @('Opaque','Glass')){
                    $mesh=$shape.GetType().GetField($part,[Reflection.BindingFlags]'Instance,NonPublic').GetValue($shape)
                    $vertices=@();for($i=0;$i -lt $mesh.Vertices.Count;$i++){$v=$mesh.Vertices.Array[$i];$vertices+=,@($v.Position.X,$v.Position.Y,$v.Position.Z,[int]$v.Color.R,[int]$v.Color.G,[int]$v.Color.B,[int]$v.Color.A)}
                    $indices=@();for($i=0;$i -lt $mesh.Indices.Count;$i++){$indices+=[int]$mesh.Indices.Array[$i]}
                    $parts+=@{vertices=$vertices;indices=$indices}
                }
                $samples+=@{id=$id;data=$data;name=$block.GetDisplayName($null,$value);parts=$parts}
            }
        }
    }
    foreach($name in @('SCIEPort.Features.Home.BookshelfBlock','SCIEPort.Features.Home.BookcaseBlock','SCIEPort.Features.Fishing.FishingRodBlock','SCIEPort.Features.CelestialCodex.Mod.CelestialCodexBlock')){
        if(-not $assembly.GetType($name)){throw "Shared main feature lost: $name"}
    }
    Test-AzureTerrainLight $assembly $csvPaths[1]
    if($MeshOutput){$samples | ConvertTo-Json -Depth 12 -Compress | Set-Content -LiteralPath $MeshOutput -Encoding UTF8}
}
if($Package){
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip=[IO.Compression.ZipFile]::OpenRead([IO.Path]::GetFullPath($Package))
    try{
        foreach($csv in $csvPaths){
            $entry=$zip.GetEntry('Assets/Blocks/'+[IO.Path]::GetFileName($csv))
            if(-not $entry){throw "Missing packaged architectural suite: $csv"}
            $sha=[Security.Cryptography.SHA256]::Create();$stream=$entry.Open()
            try{$hash=[BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-','')}finally{$stream.Dispose();$sha.Dispose()}
            if($hash -ne (Get-FileHash -LiteralPath $csv).Hash){throw "Stale architecture CSV in package: $csv"}
        }
        $entry=$zip.GetEntry('Assets/Textures/AzureArchitecture.png')
        if(-not $entry){throw 'Missing Azure architecture atlas'}
        $sha=[Security.Cryptography.SHA256]::Create();$stream=$entry.Open()
        try{$hash=[BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-','')}finally{$stream.Dispose();$sha.Dispose()}
        if($hash -ne (Get-FileHash -LiteralPath $atlas).Hash){throw 'Stale Azure architecture atlas in package'}
    }finally{$zip.Dispose()}
}
Write-Host 'Architecture: twenty-two IDs verified, dedicated category and exact native registration.'
