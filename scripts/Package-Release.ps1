$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

dotnet restore RavexNexus.sln
dotnet build RavexNexus.sln -c Release --no-restore
dotnet publish src/Ravex.Nexus.App/Ravex.Nexus.App.csproj `
  -c Release -r win-x64 --self-contained false `
  -p:PublishSingleFile=false -o artifacts/RAVEX-NEXUS

$zip = Join-Path $root "RAVEX-NEXUS-Final.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path artifacts/RAVEX-NEXUS/* -DestinationPath $zip
Write-Host "Created $zip"
