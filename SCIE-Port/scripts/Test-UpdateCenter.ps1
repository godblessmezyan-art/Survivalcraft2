param(
    [Parameter(Mandatory = $true)][string]$GameDir,
    [switch]$CheckPublicFeeds
)
$ErrorActionPreference = 'Stop'
$dll = (Resolve-Path (Join-Path $PSScriptRoot '../src/SCIEPort/bin/Release/net472/SCIEPort.dll')).Path
Add-Type -AssemblyName System.IO.Compression
foreach ($assemblyName in @('Newtonsoft.Json.dll', 'Engine.dll', 'Survivalcraft.exe')) {
    $null = [Reflection.Assembly]::LoadFrom((Join-Path $GameDir $assemblyName))
}
$assembly = [Reflection.Assembly]::LoadFrom($dll)
$release = $assembly.GetType('SCIEPort.Features.Updates.ReleaseUpdates', $true)
$files = $assembly.GetType('SCIEPort.Features.Updates.ModUpdateFiles', $true)
$flags = [Reflection.BindingFlags]'Static,NonPublic'
$root = Join-Path ([IO.Path]::GetTempPath()) ('scnet-update-tests-' + [Guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path $root

function Verify($Actual, $Expected, [string]$Case) {
    if ($Actual -ne $Expected) { throw ('{0}: expected {1}, got {2}' -f $Case, $Expected, $Actual) }
}
function Make-Package([string]$Path, [string]$Package, [string]$Version, [string]$Api) {
    $stream = [IO.File]::Open($Path, [IO.FileMode]::CreateNew)
    $archive = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Create)
    try {
        $info = @{ PackageName=$Package; Version=$Version; ApiVersion=$Api; ScVersion='2.4.10.6' }
        $payloads = @{ 'modinfo.json'=($info | ConvertTo-Json -Compress); 'Assets/example.txt'='fixture' }
        foreach ($item in $payloads.GetEnumerator()) {
            $writer = [IO.StreamWriter]::new($archive.CreateEntry($item.Key).Open())
            try { $writer.Write($item.Value) } finally { $writer.Dispose() }
        }
    }
    finally { $archive.Dispose() }
}

try {
    $repo = $release.GetMethod('Repository', $flags)
    Verify ($repo.Invoke($null, @('https://github.com/owner/repo/tree/main'))) 'owner/repo' 'GitHub source'
    Verify ($repo.Invoke($null, @('https://github.com.example.org/owner/repo'))) $null 'foreign source'
    $find = $release.GetMethod('FindAssets', $flags)
    $current = [version]'1.15.3.0'
    $next = [version]'1.15.4.0'
    $asset = @{
        name='WildernessExplorer.netmod'; size=100; digest='sha256:' + ('a' * 64)
        browser_download_url='https://github.com/owner/repo/releases/download/wilderness-explorer-v1.15.4/WildernessExplorer.netmod'
    }
    $json = ConvertTo-Json -InputObject @(@{
        draft=$false; prerelease=$true; tag_name='wilderness-explorer-v1.15.4'; assets=@($asset)
    }) -Depth 5
    $feed = [Newtonsoft.Json.Linq.JArray]::Parse($json)
    Verify ($find.Invoke($null, @($feed, 'owner/repo', $current, $false, $true))).Count 1 'new release'
    Verify ($find.Invoke($null, @($feed, 'owner/repo', $next, $false, $true))).Count 0 'no downgrade'
    $renamed = [Newtonsoft.Json.Linq.JArray]::Parse(($json -replace 'WildernessExplorer.netmod', '-1.15.4.netmod'))
    Verify ($find.Invoke($null, @($renamed, 'owner/repo', $current, $false, $true))).Count 1 'normalized release filename'
    $foreign = [Newtonsoft.Json.Linq.JArray]::Parse(($json -replace '/owner/repo/', '/other/repo/'))
    Verify ($find.Invoke($null, @($foreign, 'owner/repo', $current, $false, $true))).Count 0 'bound to repository'
    $missing = [Newtonsoft.Json.Linq.JArray]::Parse(($json -replace ('sha256:' + ('a' * 64)), ''))
    Verify ($find.Invoke($null, @($missing, 'owner/repo', $current, $false, $true))).Count 0 'require SHA-256'

    $cloudFind = $release.GetMethod('FindCloudAssets', $flags)
    $cloudPackage = @{ packageName='SCIEPort'; version='1.15.5'; filename='WildernessExplorer-1.15.5.netmod'
        size=100; sha256=('a' * 64); apiVersion='1.42'; scVersion='2.4.10.6'; preview=$true
        url='https://other.example/unsafe.netmod' }
    $cloudFeed = [Newtonsoft.Json.Linq.JObject]::Parse((@{ releases=@(
        $cloudPackage
        $cloudPackage
        @{ packageName='OtherMod'; version='2.0'; filename='Other.netmod'; size=100; sha256=('b' * 64); apiVersion='1.42'; scVersion='2.4.10.6' }
    ) } | ConvertTo-Json -Depth 5))
    $cloud = $cloudFind.Invoke($null, @($cloudFeed, 'SCIEPort', $current, '1.42', '2.4.10.6'))
    Verify $cloud.Count 1 'cloud deduplicates and binds package identity'
    $assetFlags = [Reflection.BindingFlags]'Instance,NonPublic'
    $cloudAsset = $cloud[0]
    $download = $cloudAsset.GetType().GetField('Download', $assetFlags).GetValue($cloudAsset)
    Verify $download.AbsoluteUri 'https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.15.5/netmod' 'cloud download route'
    Verify ($cloudAsset.GetType().GetField('Preview', $assetFlags).GetValue($cloudAsset)) $true 'cloud prerelease label'
    Verify ($cloudFind.Invoke($null, @($cloudFeed, 'SCIEPort', [version]'1.15.5.0', '1.42', '2.4.10.6'))).Count 0 'cloud no downgrade'
    Verify ($cloudFind.Invoke($null, @($cloudFeed, 'SCIEPort', $current, '1.43', '2.4.10.6'))).Count 0 'cloud filters game API'
    $cloudPackage.sha256 = ''
    $cloudMissing = [Newtonsoft.Json.Linq.JObject]::Parse((@{ releases=@($cloudPackage) } | ConvertTo-Json -Depth 5))
    Verify ($cloudFind.Invoke($null, @($cloudMissing, 'SCIEPort', $current, '1.42', '2.4.10.6'))).Count 0 'cloud requires SHA-256'

    $payload = New-Object byte[] 131079
    ([Random]::new(24)).NextBytes($payload)
    $inputStream = [IO.MemoryStream]::new($payload)
    $outputStream = [IO.MemoryStream]::new()
    $hasher = [Security.Cryptography.SHA256]::Create()
    $expectedHasher = [Security.Cryptography.SHA256]::Create()
    try {
        $copy = $release.GetMethod('CopyAsync', $flags)
        $count = $copy.Invoke($null, @($inputStream, $outputStream, [long]$payload.Length, [Threading.CancellationToken]::None, $hasher)).GetAwaiter().GetResult()
        $null = $hasher.TransformFinalBlock([byte[]]@(), 0, 0)
        Verify $count $payload.Length 'download byte count'
        Verify ([Convert]::ToBase64String($hasher.Hash)) ([Convert]::ToBase64String($expectedHasher.ComputeHash($payload))) 'streaming download SHA-256'
        Verify ([Convert]::ToBase64String($outputStream.ToArray())) ([Convert]::ToBase64String($payload)) 'download retains package bytes'
    }
    finally { $inputStream.Dispose(); $outputStream.Dispose(); $hasher.Dispose(); $expectedHasher.Dispose() }

    $mods = Join-Path $root 'NetMods'
    $null = New-Item -ItemType Directory -Path $mods
    $local = Join-Path $mods 'Explorer.netmod'
    $other = Join-Path $mods 'Other.netmod'
    Make-Package $local SCIEPort 1.15.3 1.41
    Make-Package $other OtherMod 1.0.0 1.42
    $before = (Get-FileHash -LiteralPath $local).Hash
    $otherBefore = (Get-FileHash -LiteralPath $other).Hash
    $work = $files.GetMethod('WorkDirectory', $flags).Invoke($null, @($mods.PSObject.BaseObject))
    $install = $files.GetMethod('Install', $flags)
    foreach ($fixture in @(@('wrong-package', 'OtherMod', '1.42'), @('wrong-api', 'SCIEPort', '1.43'))) {
        $wrong = Join-Path $work ($fixture[0] + '.download')
        Make-Package $wrong $fixture[1] 1.15.4 $fixture[2]
        $rejected = $false
        try { $install.Invoke($null, @($wrong.PSObject.BaseObject, $local.PSObject.BaseObject, $work, 'SCIEPort', $current, $next)) }
        catch {
            if ($_.Exception.GetBaseException() -isnot [IO.InvalidDataException]) { throw }
            $rejected = $true
        }
        Verify $rejected $true $fixture[0]
    }
    Verify (Get-FileHash -LiteralPath $local).Hash $before 'rejection leaves old mod intact'
    $valid = Join-Path $work 'valid.download'
    Make-Package $valid SCIEPort 1.15.4 1.42
    $expected = (Get-FileHash -LiteralPath $valid).Hash
    $install.Invoke($null, @($valid.PSObject.BaseObject, $local.PSObject.BaseObject, $work, 'SCIEPort', $current, $next))
    Verify (Get-FileHash -LiteralPath $local).Hash $expected 'verified asset installed'
    Verify (Get-FileHash -LiteralPath (Join-Path $work 'SCIEPort.previous')).Hash $before 'backup preserved'
    Verify (Get-FileHash -LiteralPath $other).Hash $otherBefore 'unrelated package preserved'

    if ($CheckPublicFeeds) {
        $check = $release.GetMethod('CheckAsync', $flags)
        $timeout = [Threading.CancellationTokenSource]::new([TimeSpan]::FromSeconds(35))
        try {
            $explorer = $check.Invoke($null, @('godblessmezyan-art/Survivalcraft2', [version]'0.0.0.0',
                $false, $true, $timeout.Token)).GetAwaiter().GetResult()
            $games = $check.Invoke($null, @('survivalcraft-net/survivalcraft-net', [version]'25.1.17.0',
                $true, $false, $timeout.Token)).GetAwaiter().GetResult()
            if ($explorer.Count -eq 0 -or $games.Count -eq 0) { throw 'Public release assets missing.' }
            Write-Host ('Public release discovery: {0} Explorer packages and {1} Android APKs.' -f $explorer.Count, $games.Count)
        }
        finally { $timeout.Dispose() }
    }
    Write-Host 'Update Center release selection, mod identity, replacement and backup checks passed.'
}
finally {
    Get-ChildItem -LiteralPath $root -Directory | ForEach-Object {
        Get-ChildItem -LiteralPath $_.FullName -File | Remove-Item
        Remove-Item -LiteralPath $_.FullName
    }
    Remove-Item -LiteralPath $root
}
