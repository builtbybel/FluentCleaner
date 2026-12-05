<#
.SYNOPSIS
  Builds both Store packages (x64 + ARM64). See tools\STORE.md.

.EXAMPLE
  .\tools\build-store.ps1
#>
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$proj = Join-Path $root 'FluentCleaner\FluentCleaner.csproj'

# NativeAOT looks for vswhere.exe on PATH; a plain shell doesn't have it
$vsInstaller = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer"
if ($env:PATH -notlike "*$vsInstaller*") { $env:PATH = "$vsInstaller;$env:PATH" }

foreach ($platform in 'x64', 'ARM64') {
    Write-Host "`n  Building $platform ..." -ForegroundColor Cyan
    dotnet publish $proj -c Release -p:Platform=$platform -p:StoreBuild=true -nologo -v:minimal
    if ($LASTEXITCODE -ne 0) { Write-Host "  $platform failed." -ForegroundColor Red; Read-Host '  Enter to close'; exit 1 }
}

$version = [regex]::Match((Get-Content (Join-Path $root 'FluentCleaner\Package.appxmanifest') -Raw), '<Identity[^>]*?\sVersion="([^"]+)"').Groups[1].Value
$packages = Get-ChildItem (Join-Path $root 'FluentCleaner\bin\store') -Recurse -Filter "FluentCleaner_${version}_*.msix" |
    Where-Object { $_.DirectoryName -notlike '*Dependencies*' }

Write-Host "`n  Ready for Partner Center ($version):" -ForegroundColor Green
$packages | ForEach-Object { Write-Host "    $($_.FullName)" }
Write-Host ""

if ($packages) { explorer.exe "/select,`"$($packages[0].FullName)`"" }
Read-Host '  Enter to close'
