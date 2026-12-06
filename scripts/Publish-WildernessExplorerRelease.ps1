#Requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Package,
    [string]$Notes = '',
    [switch]$Stable,
    [switch]$Direct,
    [pscredential]$Credential
)

$ErrorActionPreference = 'Stop'
$baseUrl = 'https://wxhappylife.top/digital-study'
$network = @{}
if ($Direct) { $network.NoProxy = $true }
$file = Get-Item -LiteralPath $Package
if ($file -isnot [IO.FileInfo] -or $file.Extension -ne '.netmod') { throw '请选择 .netmod 安装包。' }
$archive = [IO.Compression.ZipFile]::OpenRead($file.FullName)
try {
    $entry = $archive.GetEntry('modinfo.json')
    if (-not $entry -or $entry.Length -gt 65536) { throw '包内缺少有效的 modinfo.json。' }
    $reader = [IO.StreamReader]::new($entry.Open())
    try { $info = $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
    if ($info.PackageName -cne 'SCIEPort' -or $info.Version -notmatch '\A[0-9]+(?:\.[0-9]+){1,3}\z') {
        throw '请选择荒野探险家的统一安装包。'
    }
}
finally { $archive.Dispose() }
$expected = (Get-FileHash -LiteralPath $file.FullName).Hash.ToLowerInvariant()

if (-not $Credential) {
    $Credential = Get-Credential -Message '云天幻境管理员账号'
    if (-not $Credential) { throw '需要云天幻境管理员账号。' }
}
$login = @{ username = $Credential.UserName; password = $Credential.GetNetworkCredential().Password } | ConvertTo-Json -Compress
try {
    $account = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method Post -ContentType 'application/json' -Body $login -MaximumRedirection 0 -TimeoutSec 30 @network
}
finally { $login = $null }
if ($account.role -ne 'admin' -or -not $account.token) { throw '登录账号没有发布权限。' }

$form = @{ file = $file; notes = $Notes; preview = (-not $Stable).ToString().ToLowerInvariant() }
$release = Invoke-RestMethod -Uri "$baseUrl/api/admin/game-mods/v1/releases" -Method Post -Form $form -MaximumRedirection 0 -TimeoutSec 180 -Headers @{ Authorization = 'Bearer ' + $account.token } @network
if ($release.packageName -cne 'SCIEPort' -or $release.version -cne $info.Version -or
    $release.sha256 -ne $expected -or $release.size -ne $file.Length) { throw '发布回执和本地安装包不一致。' }

$folder = "$baseUrl/api/game-mods/v1/releases"
$public = Invoke-RestMethod -Uri "${folder}?packageName=SCIEPort" -MaximumRedirection 0 -TimeoutSec 30 -MaximumRetryCount 2 -RetryIntervalSec 2 @network
if (-not ($public.releases | Where-Object { $_.version -eq $release.version -and $_.sha256 -eq $expected })) {
    throw '公开目录中找不到本次发行。'
}
$temp = [IO.Path]::GetTempFileName()
try {
    Invoke-WebRequest -Uri "$folder/SCIEPort/$($release.version)/netmod" -OutFile $temp -MaximumRedirection 0 -TimeoutSec 180 -MaximumRetryCount 2 -RetryIntervalSec 2 @network
    if ((Get-FileHash -LiteralPath $temp).Hash.ToLowerInvariant() -ne $expected) { throw '公开下载文件的 SHA-256 不一致。' }
}
finally { Remove-Item -LiteralPath $temp }

Write-Output "$baseUrl/index.html#mod-updates"
Write-Output "SCIEPort $($release.version) SHA-256 $expected"
