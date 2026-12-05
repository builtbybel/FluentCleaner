<#
.SYNOPSIS
  Keeps the version number in one place instead of three.

.DESCRIPTION
  The version lives in FluentCleaner.csproj, in FluentCleaner.Classic.csproj and in
  docs/versions.json, which the update page reads. They drift: on 2026-11-15 the page still
  offered 26.09.01 while the app was 26.11.03, and Classic 1.18.250 while it was 1.19.269.
  Anyone who checked for updates was told they were up to date.

  Started without arguments it shows where things stand and then asks what to set. Enter
  keeps a version as it is, so looking is always safe.

.EXAMPLE
  .\tools\release.ps1
  Shows both projects and the page, then asks.

.EXAMPLE
  .\tools\release.ps1 -Modern 26.11.03
  Sets the WinUI version and writes both editions into docs/versions.json. No questions.

.EXAMPLE
  .\tools\release.ps1 -Sync
  Leaves the projects alone and copies their versions into docs/versions.json.
#>
[CmdletBinding()]
param(
    # New version for the WinUI edition, date based: YY.MM.DD
    [string]$Modern,
    # New version for the Classic edition: Major.Minor.Build
    [string]$Classic,
    # Write the projects' current versions into docs/versions.json without changing them
    [switch]$Sync,
    # Never ask, even without arguments. For scripts and scheduled runs.
    [switch]$NoPrompt
)

$ErrorActionPreference = 'Stop'

$root        = Split-Path $PSScriptRoot -Parent
$modernProj  = Join-Path $root 'FluentCleaner\FluentCleaner.csproj'
$classicProj = Join-Path $root 'FluentCleaner.Classic\FluentCleaner.Classic.csproj'
$versions    = Join-Path $root 'docs\versions.json'

foreach ($f in @($modernProj, $classicProj, $versions)) {
    if (-not (Test-Path $f)) { throw "Not found: $f" }
}

# --- reading ---------------------------------------------------------------

function Get-ProjectVersion([string]$path) {
    $m = [regex]::Match((Get-Content $path -Raw), '<AssemblyVersion>([^<]+)</AssemblyVersion>')
    if (-not $m.Success) { throw "No <AssemblyVersion> in $path" }
    return $m.Groups[1].Value
}

# Classic's csproj carries a four part version, the app shows three: AppInfo formats it as
# Major.Minor(2 digits).Build(3 digits), so 1.19.269.0 is displayed as 1.19.269. The page has
# to compare against what the app reports, not against what the csproj stores.
function Get-ClassicDisplayVersion([string]$raw) {
    $p = $raw.Split('.')
    if ($p.Count -lt 3) { return $raw }
    return '{0}.{1:D2}.{2:D3}' -f [int]$p[0], [int]$p[1], [int]$p[2]
}

function Test-ModernFormat([string]$v)  { return $v -match '^\d{2}\.\d{2}\.\d{2}$' }
function Test-ClassicFormat([string]$v) { return $v -match '^\d+\.\d+\.\d+$' }

# --- writing ---------------------------------------------------------------

# Writes the value into whichever of the three tags the project already has. Adding a tag
# that was not there would change how the project builds, so missing ones stay missing.
function Set-ProjectVersion([string]$path, [string]$version) {
    $text = Get-Content $path -Raw
    $before = $text
    foreach ($tag in 'AssemblyVersion', 'FileVersion', 'Version') {
        $text = [regex]::Replace($text, "<$tag>[^<]+</$tag>", "<$tag>$version</$tag>")
    }
    if ($text -ne $before) {
        # UTF-8 with BOM, which is what both csproj files already are.
        [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding $true))
        return $true
    }
    return $false
}

# --- where things stand ----------------------------------------------------

$json    = Get-Content $versions -Raw | ConvertFrom-Json
$pageMod = $json.modern.version
$pageCls = $json.classic.version

function Show-State {
    $m = Get-ProjectVersion $modernProj
    $c = Get-ClassicDisplayVersion (Get-ProjectVersion $classicProj)
    Write-Host ""
    Write-Host "  FluentCleaner (WinUI)     $m"
    Write-Host "  FluentCleaner Classic     $c"
    Write-Host "  docs\versions.json        modern $pageMod, classic $pageCls"
    Write-Host ""
    if ($pageMod -ne $m -or $pageCls -ne $c) {
        Write-Host "  The page disagrees with the projects." -ForegroundColor Red
        Write-Host "  Users checking for updates are being told the wrong thing."
        Write-Host ""
        return $true
    }
    Write-Host "  Everything agrees." -ForegroundColor Green
    Write-Host ""
    return $false
}

# --- asking ----------------------------------------------------------------

$asked  = $false
$canAsk = $true

# PowerShell started with -NonInteractive still reports UserInteractive as true and only
# throws once Read-Host is reached, so the attempt itself is the test. A run that cannot be
# answered falls back to reporting rather than failing.
function Ask([string]$label) {
    if (-not $script:canAsk) { return "" }
    try { return (Read-Host $label).Trim() }
    catch { $script:canAsk = $false; return "" }
}

if (-not $Modern -and -not $Classic -and -not $Sync) {
    $drift = Show-State

    # Only a person gets asked. A scheduled or piped run reports and stops, so this script
    # can never sit there waiting for an answer nobody is there to give.
    if ($NoPrompt -or -not [Environment]::UserInteractive) { return }

    Write-Host "  Enter keeps a version as it is." -ForegroundColor DarkGray
    $Modern  = Ask "  New version for FluentCleaner (YY.MM.DD)"
    $Classic = Ask "  New version for Classic (Major.Minor.Build)"
    if (-not $canAsk) { return }   # nobody there to answer; the report above is the output
    $asked = $true
    Write-Host ""

    if (-not $Modern -and -not $Classic) {
        if (-not $drift) { Write-Host "  Nothing to do." -ForegroundColor DarkGray; return }
        # The projects are right and only the page lags, which is the one case worth
        # offering without being asked for it.
        if ((Ask "  Fix docs\versions.json from the projects? (y/N)") -notmatch '^(y|j)') {
            Write-Host "  Left alone." -ForegroundColor DarkGray
            return
        }
        $Sync = $true
    }
}

# --- apply -----------------------------------------------------------------

$changed = $false

if ($Modern) {
    if (-not (Test-ModernFormat $Modern)) {
        throw "Modern version must look like 26.11.03 (YY.MM.DD), got '$Modern'."
    }
    if (Set-ProjectVersion $modernProj $Modern) {
        Write-Host "  FluentCleaner.csproj          -> $Modern" -ForegroundColor Green
        $changed = $true
    }
    else {
        Write-Host "  FluentCleaner.csproj          already $Modern" -ForegroundColor DarkGray
    }

    # Store package: four parts, last one 0 (Store rule), no leading zeros. 26.12.01 -> 26.12.1.0
    $manifest = Join-Path $root 'FluentCleaner\Package.appxmanifest'
    if (Test-Path $manifest) {
        $v = ($Modern.Split('.') | ForEach-Object { [int]$_ }) -join '.'
        $text = Get-Content $manifest -Raw
        $text = [regex]::Replace($text, '(<Identity[^>]*?\sVersion=")[^"]+', "`${1}$v.0")
        [IO.File]::WriteAllText($manifest, $text, (New-Object Text.UTF8Encoding $true))
        Write-Host "  Package.appxmanifest          -> $v.0" -ForegroundColor Green
    }
}

if ($Classic) {
    if (-not (Test-ClassicFormat $Classic)) {
        throw "Classic version must look like 1.19.269 (Major.Minor.Build), got '$Classic'."
    }
    # Four parts, the shape the Classic project already uses; AppInfo shows the first three.
    if (Set-ProjectVersion $classicProj "$Classic.0") {
        Write-Host "  FluentCleaner.Classic.csproj  -> $Classic" -ForegroundColor Green
        $changed = $true
    }
    else {
        Write-Host "  FluentCleaner.Classic.csproj  already $Classic" -ForegroundColor DarkGray
    }
}

# Naming a version is the intent, whether or not the file had to be touched: the project may
# already say 26.11.10 because it was set by hand, and the page still has to be told. Treating
# "nothing changed" as "nothing to do" is what left the page two releases behind once.
$requested = [bool]$Modern -or [bool]$Classic

if (-not $changed -and -not $requested -and -not $Sync) {
    if (-not $asked) { Show-State } else { Write-Host "  Nothing changed." -ForegroundColor DarkGray }
    return
}

# Whatever the projects now say is the truth the page has to repeat.
$modernNow  = Get-ProjectVersion $modernProj
$classicNow = Get-ClassicDisplayVersion (Get-ProjectVersion $classicProj)

# Written by hand rather than with ConvertTo-Json, which aligns the colons into a shape
# nobody would type. The page fetches this file; it should stay readable enough to fix
# by hand in a pinch.
# keep the "What's new" box of the update page, it used to get wiped here
function Esc([string]$s) { $s.Replace('\', '\\').Replace('"', '\"') }
$w = $json.whatsNew
$whatsNew = if ($w) { @"
,
  "whatsNew": {
    "tag": "$(Esc $w.tag)",
    "title": "$(Esc $w.title)",
    "text": "$(Esc $w.text)",
    "url": "$(Esc $w.url)"
  }
"@ } else { '' }
$out = @"
{
  "classic": {
    "version": "$classicNow",
    "downloadUrl": "$($json.classic.downloadUrl)"
  },
  "modern": {
    "version": "$modernNow",
    "downloadUrl": "$($json.modern.downloadUrl)"
  }$whatsNew
}

"@
[IO.File]::WriteAllText($versions, $out, (New-Object Text.UTF8Encoding $false))
Write-Host "  docs\versions.json            -> modern $modernNow, classic $classicNow" -ForegroundColor Green

Write-Host ""
Write-Host "  Now rebuild, publish the release assets, and push docs\versions.json." -ForegroundColor Yellow
Write-Host "  The update page only tells the truth once that file is live."
Write-Host ""
