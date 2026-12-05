# no arguments needed: defaults to the repo's AppIcon.png and Assets\Store, wherever you start it from
param(
  [string]$Source = (Join-Path $PSScriptRoot '..\FluentCleaner\Assets\AppIcon.png'),
  [string]$OutDir = (Join-Path $PSScriptRoot '..\FluentCleaner\Assets\Store')
)
$Source = [IO.Path]::GetFullPath($Source); $OutDir = [IO.Path]::GetFullPath($OutDir)
Add-Type -AssemblyName System.Drawing
New-Item -ItemType Directory -Force $OutDir | Out-Null
$full = [System.Drawing.Bitmap]::FromFile($Source)
# the ermine tile sits 4% inside AppIcon.png (rest is shadow room): crop to the tile itself
$m = [int]($full.Width * 0.04)
$crop = New-Object System.Drawing.Rectangle $m, $m, ($full.Width - 2 * $m), ($full.Height - 2 * $m)
$src = $full.Clone($crop, $full.PixelFormat)
$full.Dispose()

function Draw([string]$name, [int]$w, [int]$h, [double]$fill) {
  $bmp = New-Object System.Drawing.Bitmap $w, $h
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
  $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
  $g.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
  $g.Clear([System.Drawing.Color]::Transparent)
  $box = [Math]::Min($w, $h) * $fill
  $scale = [Math]::Min($box / $src.Width, $box / $src.Height)
  $dw = $src.Width * $scale; $dh = $src.Height * $scale
  $g.DrawImage($src, [single](($w - $dw) / 2), [single](($h - $dh) / 2), [single]$dw, [single]$dh)
  $bmp.Save((Join-Path $OutDir $name), [System.Drawing.Imaging.ImageFormat]::Png)
  $g.Dispose(); $bmp.Dispose()
}

foreach ($s in 100, 125, 150, 200, 400) {
  $f = $s / 100
  Draw "StoreLogo.scale-$s.png"         ([int][Math]::Round(50 * $f))  ([int][Math]::Round(50 * $f))  1.0
  Draw "Square44x44Logo.scale-$s.png"   ([int][Math]::Round(44 * $f))  ([int][Math]::Round(44 * $f))  1.0
  Draw "Square150x150Logo.scale-$s.png" ([int][Math]::Round(150 * $f)) ([int][Math]::Round(150 * $f)) 0.75
  Draw "Wide310x150Logo.scale-$s.png"   ([int][Math]::Round(310 * $f)) ([int][Math]::Round(150 * $f)) 0.75
}

# taskbar, start search, alt-tab: fixed pixel sizes, plated and unplated (no colored tile behind)
foreach ($t in 16, 24, 32, 48, 256) {
  Draw "Square44x44Logo.targetsize-$t.png"                         $t $t 1.0
  Draw "Square44x44Logo.targetsize-${t}_altform-unplated.png"      $t $t 1.0
  Draw "Square44x44Logo.targetsize-${t}_altform-lightunplated.png" $t $t 1.0
}
$src.Dispose()
(Get-ChildItem $OutDir).Count
