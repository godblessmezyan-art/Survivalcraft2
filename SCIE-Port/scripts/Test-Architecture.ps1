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
    $behavior=if($id -in @(865,866,867,868,874,876,878)){'SCIEPortHomeFurniture'}else{''}
    $placeable=if($id -eq 866){'FALSE'}else{'TRUE'}
    if($row.DefaultCategory -ne 'SCIEPort.Structures' -or [string]$row.Behaviors -ne $behavior -or $row.DefaultCreativeData -ne '0' -or $row.IsPlaceable -ne $placeable){throw "Invalid architectural registration $id"}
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
            if($id -eq 876){$expected=@(15,15,15,0,12,12,8,12)[$data -shr 3]}
            if($id -eq 877 -and $data -eq 0){$expected=13}
            if($id -eq 865 -and ($data -shr 3) -in @(2,3)){$expected=12}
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
