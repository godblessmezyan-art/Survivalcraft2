param([Parameter(Mandatory)][string]$GameDir, [Parameter(Mandatory)][string]$AssemblyPath, [string]$Package)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$assets = Join-Path $root 'src/SCIEPort/Assets'
$assembly = (Resolve-Path -LiteralPath $AssemblyPath).Path
$options = New-Object System.CodeDom.Compiler.CompilerParameters
$options.GenerateInMemory = $true
foreach ($file in 'Engine.dll','EntitySystem.dll','Survivalcraft.exe','LiteNetLib.dll') {
    $path = Join-Path $GameDir $file
    [void][Reflection.Assembly]::LoadFrom($path)
    [void]$options.ReferencedAssemblies.Add($path)
}
$mod = [Reflection.Assembly]::LoadFrom($assembly)
foreach ($id in 842..844) {
    $matchesById = foreach ($type in @([Game.Block].Assembly.GetTypes()) + @($mod.GetTypes())) {
        if (!$type.IsSubclassOf([Game.Block])) { continue }
        $index = $type.GetField('Index', [Reflection.BindingFlags]'Public,Static,DeclaredOnly')
        if ($index -and $index.IsLiteral -and $index.GetRawConstantValue() -eq $id) { $type.Name }
    }
    if (@($matchesById).Count -ne 1) { throw "Conflicting Christmas item ID $id." }
}
foreach ($file in 'System.dll','System.Core.dll',$assembly) { [void]$options.ReferencedAssemblies.Add($file) }
$provider = New-Object Microsoft.CSharp.CSharpCodeProvider
$compiled = $provider.CompileAssemblyFromFile($options, [string[]]@((Join-Path $root 'tests/SCIEPort.Santa.NativeTests/ChristmasProbe.cs')))
if ($compiled.Errors.HasErrors) { throw (($compiled.Errors | ForEach-Object ToString) -join [Environment]::NewLine) }
try { $compiled.CompiledAssembly.GetType('ChristmasProbe').GetMethod('Run').Invoke($null,@([string]$assets)) }
catch { Write-Host $_.Exception.ToString(); throw }

if ($Package) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [IO.Compression.ZipFile]::OpenRead([IO.Path]::GetFullPath($Package))
    try {
        foreach ($name in 'Blocks/Christmas.csv','Textures/Christmas.png','Models/ChristmasPresent.dae',
            'Models/ChristmasStocking.dae','Models/ChristmasStockingFull.dae','Models/CandyCane.dae') {
            $stream = $archive.GetEntry("Assets/$name").Open()
            try { $hash = (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash } finally { $stream.Dispose() }
            if ($hash -ne (Get-FileHash -LiteralPath (Join-Path $assets $name)).Hash) { throw "Package differs: $name" }
        }
    } finally { $archive.Dispose() }
    Write-Host 'All six Christmas assets match the package.'
}
