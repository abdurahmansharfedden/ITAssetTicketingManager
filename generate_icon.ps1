Add-Type -AssemblyName System.Drawing
$bmp = New-Object System.Drawing.Bitmap(64, 64)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.Clear([System.Drawing.Color]::Transparent)

# Draw Monitor
$g.FillRectangle([System.Drawing.Brushes]::DarkSlateGray, 8, 8, 48, 32)
$g.FillRectangle([System.Drawing.Brushes]::LightCyan, 12, 12, 40, 24)
# Draw Stand
$g.FillRectangle([System.Drawing.Brushes]::Gray, 28, 40, 8, 12)
$g.FillRectangle([System.Drawing.Brushes]::DarkGray, 20, 52, 24, 4)

$iconHandle = $bmp.GetHicon()
$icon = [System.Drawing.Icon]::FromHandle($iconHandle)
if (-not (Test-Path 'Resources')) { New-Item -ItemType Directory -Path 'Resources' | Out-Null }
$stream = New-Object System.IO.FileStream('Resources\app_icon.ico', [System.IO.FileMode]::Create)
$icon.Save($stream)
$stream.Close()
$bmp.Dispose()
