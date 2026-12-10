param([string]$YushangArcGISHome = '', [switch]$YushangBuildOnly)
$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
$SrcDir = Join-Path $Root "src"
$ImgDir = Join-Path $Root "Images"
$BuildDir = Join-Path $Root "build"
$InstallStageDir = Join-Path $BuildDir "Install"
$DllOut = Join-Path $InstallStageDir "AutoSave108.AddIn.dll"
$AddInOut = Join-Path $Root "AutoSave108.esriAddIn"

New-Item -ItemType Directory -Force -Path $ImgDir | Out-Null
New-Item -ItemType Directory -Force -Path $InstallStageDir | Out-Null

Write-Host "[1/4] Generating crisp toolbar PNG icons..."
Add-Type -AssemblyName System.Drawing

function New-IconBitmap {
    param([int]$Size = 32)
    $bmp = New-Object System.Drawing.Bitmap($Size, $Size)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([System.Drawing.Color]::Transparent)
    return ,@($bmp, $g)
}

function Save-FloppyBase {
    param($g, [System.Drawing.Color]$BodyColor)
    $bodyBrush = New-Object System.Drawing.SolidBrush($BodyColor)
    $darkPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(40, 60, 90), 1.5)
    $whiteBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
    $lightBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(230, 238, 248))

    $pts = @(
        (New-Object System.Drawing.Point(4, 4)),
        (New-Object System.Drawing.Point(23, 4)),
        (New-Object System.Drawing.Point(28, 9)),
        (New-Object System.Drawing.Point(28, 28)),
        (New-Object System.Drawing.Point(4, 28))
    )
    $g.FillPolygon($bodyBrush, $pts)
    $g.DrawPolygon($darkPen, $pts)
    $g.FillRectangle($lightBrush, 9, 5, 12, 8)
    $g.FillRectangle($bodyBrush, 17, 6, 3, 6)
    $g.FillRectangle($whiteBrush, 8, 17, 16, 10)

    $bodyBrush.Dispose()
    $darkPen.Dispose()
    $whiteBrush.Dispose()
    $lightBrush.Dispose()
}

# 1. autosave_main.png (blue floppy + green badge)
$res = New-IconBitmap 32
$bmp = $res[0]; $g = $res[1]
Save-FloppyBase $g ([System.Drawing.Color]::FromArgb(37, 99, 235))
$greenBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(22, 163, 74))
$whitePen = New-Object System.Drawing.Pen([System.Drawing.Color]::White, 2.0)
$g.FillEllipse($greenBrush, 16, 16, 14, 14)
$g.DrawArc($whitePen, 19, 19, 8, 8, 30, 280)
$bmp.Save((Join-Path $ImgDir "autosave_main.png"), [System.Drawing.Imaging.ImageFormat]::Png)
$greenBrush.Dispose(); $whitePen.Dispose(); $g.Dispose(); $bmp.Dispose()

# 2. autosave_toggle.png (green circle + checkmark)
$res = New-IconBitmap 32
$bmp = $res[0]; $g = $res[1]
$greenBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(22, 163, 74))
$darkGreenPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(20, 83, 45), 1.5)
$checkPen = New-Object System.Drawing.Pen([System.Drawing.Color]::White, 3.0)
$g.FillEllipse($greenBrush, 3, 3, 26, 26)
$g.DrawEllipse($darkGreenPen, 3, 3, 26, 26)
$g.DrawLines($checkPen, @(
    (New-Object System.Drawing.Point(9, 16)),
    (New-Object System.Drawing.Point(14, 21)),
    (New-Object System.Drawing.Point(23, 11))
))
$bmp.Save((Join-Path $ImgDir "autosave_toggle.png"), [System.Drawing.Imaging.ImageFormat]::Png)
$greenBrush.Dispose(); $darkGreenPen.Dispose(); $checkPen.Dispose(); $g.Dispose(); $bmp.Dispose()

# 3. autosave_timer.png (clock)
$res = New-IconBitmap 32
$bmp = $res[0]; $g = $res[1]
$bgBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(245, 248, 255))
$rimPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(37, 99, 235), 2.5)
$handPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(30, 41, 59), 2.2)
$g.FillEllipse($bgBrush, 4, 4, 24, 24)
$g.DrawEllipse($rimPen, 4, 4, 24, 24)
$g.DrawLine($handPen, 16, 16, 16, 9)
$g.DrawLine($handPen, 16, 16, 22, 18)
$bmp.Save((Join-Path $ImgDir "autosave_timer.png"), [System.Drawing.Imaging.ImageFormat]::Png)
$bgBrush.Dispose(); $rimPen.Dispose(); $handPen.Dispose(); $g.Dispose(); $bmp.Dispose()

# 4. autosave_now.png (classic save floppy)
$res = New-IconBitmap 32
$bmp = $res[0]; $g = $res[1]
Save-FloppyBase $g ([System.Drawing.Color]::FromArgb(14, 116, 144))
$bmp.Save((Join-Path $ImgDir "autosave_now.png"), [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()

# 5. autosave_settings.png (gear)
$res = New-IconBitmap 32
$bmp = $res[0]; $g = $res[1]
$gearBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(71, 85, 105))
$whiteBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
for ($i = 0; $i -lt 8; $i++) {
    $angle = $i * 45.0 * [Math]::PI / 180.0
    $cx = 16 + [int]([Math]::Round([Math]::Cos($angle) * 10.5))
    $cy = 16 + [int]([Math]::Round([Math]::Sin($angle) * 10.5))
    $g.FillEllipse($gearBrush, $cx - 3, $cy - 3, 6, 6)
}
$g.FillEllipse($gearBrush, 7, 7, 18, 18)
$g.FillEllipse($whiteBrush, 12, 12, 8, 8)
$bmp.Save((Join-Path $ImgDir "autosave_settings.png"), [System.Drawing.Imaging.ImageFormat]::Png)
$gearBrush.Dispose(); $whiteBrush.Dispose(); $g.Dispose(); $bmp.Dispose()


& (Join-Path $PSScriptRoot 'yushang_build.ps1') -YushangArcGISHome $YushangArcGISHome -YushangInstall:(-not $YushangBuildOnly)
