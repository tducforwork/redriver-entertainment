<#
.SYNOPSIS
    Nén ảnh demo trước khi tải lên Media (P09-T02). Đọc ảnh gốc từ thư mục dữ liệu cũ (ngoài Git), ghi bản nén vào thư mục đích.
.DESCRIPTION
    Cạnh dài tối đa 2400 px, JPEG chất lượng 82, xoay theo EXIF rồi bỏ toàn bộ metadata (gồm GPS). Chỉ dùng System.Drawing
    (Windows), không thêm gói. Thư mục đích phải nằm ngoài repo.
.EXAMPLE
    ./scripts/prepare-demo-images.ps1 -Output $env:TEMP\demo-images
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Output,
    [string]$Source = 'C:\asp\redriver-entertainment-du-lieu-cu',
    [int]$MaxEdge = 2400,
    [ValidateRange(1, 100)][int]$Quality = 82,
    [string]$List = (Join-Path $PSScriptRoot 'demo-images.json')
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$repo = Split-Path $PSScriptRoot
$outFull = [IO.Path]::GetFullPath($Output)
if ($outFull.StartsWith($repo, [StringComparison]::OrdinalIgnoreCase)) { throw 'Thư mục đích phải nằm ngoài repo.' }
New-Item -ItemType Directory -Force -Path $outFull | Out-Null

$jpeg = [Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object MimeType -eq 'image/jpeg'
$params = [Drawing.Imaging.EncoderParameters]::new(1)
$params.Param[0] = [Drawing.Imaging.EncoderParameter]::new([Drawing.Imaging.Encoder]::Quality, [long]$Quality)

function Get-Rotation([Drawing.Image]$image) {
    $item = $image.PropertyItems | Where-Object Id -eq 0x0112 | Select-Object -First 1
    if (-not $item) { return [Drawing.RotateFlipType]::RotateNoneFlipNone }
    switch ([BitConverter]::ToUInt16($item.Value, 0)) {
        3 { [Drawing.RotateFlipType]::Rotate180FlipNone }
        6 { [Drawing.RotateFlipType]::Rotate90FlipNone }
        8 { [Drawing.RotateFlipType]::Rotate270FlipNone }
        default { [Drawing.RotateFlipType]::RotateNoneFlipNone }
    }
}

$images = Get-Content -Raw -Encoding UTF8 $List | ConvertFrom-Json
foreach ($entry in $images) {
    $path = Join-Path $Source $entry.source
    $target = Join-Path $outFull ($entry.key + '.jpg')
    $image = [Drawing.Image]::FromFile($path)
    try {
        $rotation = Get-Rotation $image
        if ($rotation -ne [Drawing.RotateFlipType]::RotateNoneFlipNone) { $image.RotateFlip($rotation) }
        $scale = [Math]::Min(1.0, $MaxEdge / [Math]::Max($image.Width, $image.Height))
        $width = [int][Math]::Round($image.Width * $scale)
        $height = [int][Math]::Round($image.Height * $scale)
        $bitmap = [Drawing.Bitmap]::new($width, $height)
        try {
            $graphics = [Drawing.Graphics]::FromImage($bitmap)
            $graphics.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
            $graphics.DrawImage($image, 0, 0, $width, $height)
            $graphics.Dispose()
            $bitmap.Save($target, $jpeg, $params)
        }
        finally { $bitmap.Dispose() }
    }
    finally { $image.Dispose() }
    $before = (Get-Item $path).Length
    $after = (Get-Item $target).Length
    '{0,-22} {1,6:N0} KB -> {2,5:N0} KB  ({3}x{4})' -f $entry.key, ($before / 1KB), ($after / 1KB), $width, $height
}
