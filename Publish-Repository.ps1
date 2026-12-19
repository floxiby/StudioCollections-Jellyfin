param(
  [string]$Repository = 'floxiby/StudioCollections-Jellyfin',
  [string]$Tag = ''
)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$meta = Get-Content (Join-Path $root 'meta.json') -Raw | ConvertFrom-Json
if (!$Tag) { $Tag = 'v' + (($meta.version -split '\.')[0..2] -join '.') }
$dll = Join-Path $root 'bin/Release/net10.0/Jellyfin.Plugin.StudioCollections.dll'
if (!(Test-Path $dll)) { throw 'Compiler avec dotnet build -c Release avant publication.' }
if (Test-Path (Join-Path $root 'presets')) {
  throw 'Public release blocked: presets/ contains third-party media. Build a clean source checkout without presets/ before distributing.'
}
$out = Join-Path $root 'repository'
New-Item -ItemType Directory -Force $out | Out-Null
$zipName = 'StudioCollections-' + $meta.version + '.zip'
$zip = Join-Path $out $zipName
$files = @($dll, (Join-Path $root 'meta.json'), (Join-Path $root 'thumb.png'), (Join-Path $root 'icon.png'))
Compress-Archive -Path $files -DestinationPath $zip -Force
$base = 'https://github.com/' + $Repository
$sourceUrl = $base + '/releases/download/' + $Tag + '/' + $zipName
$img = 'https://raw.githubusercontent.com/' + $Repository + '/main/thumb.png'
$release = [ordered]@{
  version = $meta.version
  targetAbi = $meta.targetAbi
  sourceUrl = $sourceUrl
  checksum = (Get-FileHash $zip -Algorithm MD5).Hash.ToLowerInvariant()
  timestamp = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ')
  changelog = $meta.changelog
}
$plugin = [ordered]@{
  guid = $meta.guid
  name = $meta.name
  overview = $meta.overview
  description = $meta.description
  owner = $meta.owner
  category = $meta.category
  imageUrl = $img
  versions = @($release)
}
ConvertTo-Json -InputObject @($plugin) -Depth 10 | Set-Content (Join-Path $out 'manifest.json') -Encoding utf8
Write-Host ('Package: ' + $zip)
Write-Host ('Manifest: ' + (Join-Path $out 'manifest.json'))
Write-Warning 'Do not publish manifest.json until the exact ZIP has been uploaded to the GitHub release.'
