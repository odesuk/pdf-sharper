# Generates the package icons referenced by the NuGet packages.
#
# The icons are fork-owned artwork (no upstream PDFsharp/MigraDoc logo is used).
# They are committed to the repository so packaging does not depend on the asset CDN.
#
# Run from anywhere:  pwsh ./dev/generate-icons.ps1
# Output:             ./branding/icons/PDFSharper-128x128.png
#                     ./branding/icons/MigraDoc-128x128.png

#Requires -Version 7

Add-Type -AssemblyName System.Drawing

$size = 128
$outDir = Join-Path $PSScriptRoot '..\branding\icons'
New-Item -ItemType Directory -Path $outDir -Force | Out-Null

function New-RoundedRectPath([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $path = [System.Drawing.Drawing2D.GraphicsPath]::new()
    $d = $r * 2
    $path.AddArc($x, $y, $d, $d, 180, 90)
    $path.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $path.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $path.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $path.CloseFigure()
    return $path
}

function New-PolygonPath([System.Drawing.PointF[]]$points) {
    $path = [System.Drawing.Drawing2D.GraphicsPath]::new()
    $path.AddPolygon($points)
    return $path
}

function New-Canvas([string]$top, [string]$bottom) {
    $script:canvasBitmap = [System.Drawing.Bitmap]::new($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $bitmap = $script:canvasBitmap
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $graphics.Clear([System.Drawing.Color]::Transparent)

    $tile = New-RoundedRectPath 0 0 $size $size 26
    $brush = [System.Drawing.Drawing2D.LinearGradientBrush]::new(
        [System.Drawing.RectangleF]::new(0, 0, $size, $size),
        [System.Drawing.ColorTranslator]::FromHtml($top),
        [System.Drawing.ColorTranslator]::FromHtml($bottom),
        90.0)
    $graphics.FillPath($brush, $tile)
    $brush.Dispose()
    $tile.Dispose()

    return $graphics
}

function Save-Canvas($graphics, [string]$fileName) {
    $graphics.Dispose()
    $path = Join-Path $outDir $fileName
    $script:canvasBitmap.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $script:canvasBitmap.Dispose()
    $path
}

$white = [System.Drawing.Color]::White
$shadow = [System.Drawing.Color]::FromArgb(70, 0, 0, 0)
$teal = [System.Drawing.ColorTranslator]::FromHtml('#38E1C8')
$slate = [System.Drawing.ColorTranslator]::FromHtml('#DCE5F0')
$ink = [System.Drawing.ColorTranslator]::FromHtml('#8C9AAE')

# ---------------------------------------------------------------- PDFSharper
# A page sliced by one clean diagonal cut, with a bright seam along the cut.
$g = New-Canvas '#101B2E' '#2B4C7E'

$pageShadow = New-RoundedRectPath 36 21 60 92 5
$g.FillPath([System.Drawing.SolidBrush]::new($shadow), $pageShadow)
$pageShadow.Dispose()

$upper = New-PolygonPath ([System.Drawing.PointF[]]@(
        [System.Drawing.PointF]::new(34, 18),
        [System.Drawing.PointF]::new(94, 18),
        [System.Drawing.PointF]::new(94, 52),
        [System.Drawing.PointF]::new(34, 84)))
$lower = New-PolygonPath ([System.Drawing.PointF[]]@(
        [System.Drawing.PointF]::new(36, 88),
        [System.Drawing.PointF]::new(96, 56),
        [System.Drawing.PointF]::new(96, 110),
        [System.Drawing.PointF]::new(36, 110)))

$upperBrush = [System.Drawing.SolidBrush]::new($white)
$lowerBrush = [System.Drawing.SolidBrush]::new($slate)
$upperBrush.Color = [System.Drawing.ColorTranslator]::FromHtml('#FFFFFF')
$g.FillPath($lowerBrush, $lower)
$g.FillPath($upperBrush, $upper)

# The sharp edge of the cut.
$seam = [System.Drawing.Pen]::new($teal, 2.6)
$seam.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$seam.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$g.DrawLine($seam, [System.Drawing.PointF]::new(34, 84), [System.Drawing.PointF]::new(94, 52))
$seam.Dispose()

$seam2 = [System.Drawing.Pen]::new([System.Drawing.Color]::FromArgb(120, $teal), 1.4)
$g.DrawLine($seam2, [System.Drawing.PointF]::new(36, 90), [System.Drawing.PointF]::new(96, 58))
$seam2.Dispose()

$upperBrush.Dispose()
$lowerBrush.Dispose()
$upper.Dispose()
$lower.Dispose()

Save-Canvas $g 'PDFSharper-128x128.png'

# ------------------------------------------------------------------- MigraDoc
# Stacked pages with a table grid and a warm accent spine.
$g = New-Canvas '#241C14' '#7A5423'

$amber = [System.Drawing.ColorTranslator]::FromHtml('#E8A33D')
$backPage = New-RoundedRectPath 40 12 62 92 5
$g.FillPath([System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(90, 255, 255, 255)), $backPage)
$backPage.Dispose()

$frontShadow = New-RoundedRectPath 26 22 62 92 5
$g.FillPath([System.Drawing.SolidBrush]::new($shadow), $frontShadow)
$frontShadow.Dispose()

$front = New-RoundedRectPath 24 20 62 92 5
$g.FillPath([System.Drawing.SolidBrush]::new($white), $front)

$g.SetClip($front)
$g.FillRectangle([System.Drawing.SolidBrush]::new($amber), 24, 20, 8, 92)
$g.ResetClip()

$grid = [System.Drawing.Pen]::new($ink, 1.2)
foreach ($y in 42, 54, 66, 78) {
    $g.DrawLine($grid, [System.Drawing.PointF]::new(40, $y), [System.Drawing.PointF]::new(78, $y))
}
foreach ($x in 53, 66) {
    $g.DrawLine($grid, [System.Drawing.PointF]::new($x, 30), [System.Drawing.PointF]::new($x, 78))
}
$grid.Dispose()

$textBrush = [System.Drawing.SolidBrush]::new($ink)
$g.FillRectangle($textBrush, 40, 88, 34, 4)
$g.FillRectangle($textBrush, 40, 97, 26, 4)
$textBrush.Dispose()

$front.Dispose()

Save-Canvas $g 'MigraDoc-128x128.png'
