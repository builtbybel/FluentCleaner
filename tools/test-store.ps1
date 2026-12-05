<#
.SYNOPSIS
  Installs the freshly built Store package locally for testing. Run after build-store.ps1.

.DESCRIPTION
  The .msix is unsigned (the Store signs it on upload), so Windows won't install it as is.
  With Developer Mode on it can register an unpacked copy instead. This does that in one go:
  removes the old test install, unpacks the current version into its own folder, registers it.

.EXAMPLE
  .\tools\test-store.ps1
#>
$ErrorActionPreference = 'Stop'
$root  = Split-Path $PSScriptRoot -Parent
$store = Join-Path $root 'FluentCleaner\bin\store'

# the version build-store.ps1 just made, for this PC's architecture
$version = [regex]::Match((Get-Content (Join-Path $root 'FluentCleaner\Package.appxmanifest') -Raw), '<Identity[^>]*?\sVersion="([^"]+)"').Groups[1].Value
$arch = if ($env:PROCESSOR_ARCHITECTURE -eq 'ARM64') { 'arm64' } else { 'x64' }
$msix = Join-Path $store "FluentCleaner_${version}_${arch}_Test\FluentCleaner_${version}_${arch}.msix"
if (-not (Test-Path $msix)) { Write-Host "`n  No package for $version ($arch). Run build-store.ps1 first." -ForegroundColor Red; Read-Host '  Enter to close'; exit 1 }

# a running FCleaner holds the files. ask, don't kill
while (Get-Process FCleaner -ErrorAction SilentlyContinue) {
    Read-Host "`n  FCleaner is still running. Close it, then press Enter"
}

# old test install out (both the current and the very first identity), then its folders
Get-AppxPackage | Where-Object { $_.Name -in '36220Builtbybel.FluentCleaner', 'Builtbybel.FluentCleaner' } | Remove-AppxPackage
Get-ChildItem $store -Directory -Filter 'layout*' | Remove-Item -Recurse -Force

# unpack into a fresh folder named after the version, a stale folder can't sneak in that way
$layout = Join-Path $store "layout-$version-$arch"
New-Item -ItemType Directory $layout | Out-Null
tar -xf $msix -C $layout
if ($LASTEXITCODE -ne 0) { Write-Host '  Unpacking failed.' -ForegroundColor Red; Read-Host '  Enter to close'; exit 1 }

try { Add-AppxPackage -Register (Join-Path $layout 'AppxManifest.xml') }
catch {
    Write-Host "`n  Register failed: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host '  Developer Mode on? Settings > System > For developers.' -ForegroundColor Yellow
    Read-Host '  Enter to close'; exit 1
}

Write-Host "`n  Installed $version ($arch) from $layout" -ForegroundColor Green
Write-Host '  Keep that folder while the test install is there, the app runs from it.'
Read-Host '  Enter to close'
