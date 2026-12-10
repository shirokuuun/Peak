param([string]$OutputRoot = (Join-Path $PSScriptRoot '../../../artifacts/social/2026-12-10'))
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

function New-ReviewSheet([string]$Folder, [string]$Destination, [int]$Columns, [int]$CellWidth, [int]$CellHeight) {
    $peakFrames = @(Get-ChildItem -LiteralPath $Folder -Filter 'element-*.png' | Sort-Object Name)
    if (!$peakFrames.Count) { throw "No review frames in $Folder" }
    $peakRows = [int][Math]::Ceiling($peakFrames.Count / [double]$Columns)
    $peakSheet = [Drawing.Bitmap]::new($Columns * $CellWidth, $peakRows * ($CellHeight + 34))
    $peakGraphics = [Drawing.Graphics]::FromImage($peakSheet)
    $peakFont = [Drawing.Font]::new('Segoe UI', 12)
    try {
        $peakGraphics.Clear([Drawing.Color]::FromArgb(222,222,216))
        $peakGraphics.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        for ($i = 0; $i -lt $peakFrames.Count; $i++) {
            $peakImage = [Drawing.Image]::FromFile($peakFrames[$i].FullName)
            try {
                $peakScale = [Math]::Min(($CellWidth-12)/$peakImage.Width, ($CellHeight-12)/$peakImage.Height)
                $peakWidth = [int]($peakImage.Width * $peakScale)
                $peakHeight = [int]($peakImage.Height * $peakScale)
                $peakX = [int](($i % $Columns) * $CellWidth + ($CellWidth-$peakWidth)/2)
                $peakY = [int]([Math]::Floor($i / [double]$Columns) * ($CellHeight+34) + 6)
                $peakGraphics.DrawImage($peakImage, $peakX, $peakY, $peakWidth, $peakHeight)
                $peakFrame = [int]($peakFrames[$i].BaseName -replace 'element-', '')
                $peakLabel = ('{0:0.00}s / frame {1}' -f ($peakFrame/30), $peakFrame)
                $peakGraphics.DrawString($peakLabel, $peakFont, [Drawing.Brushes]::Black, [single]$peakX, [single]($peakY+$CellHeight))
            } finally { $peakImage.Dispose() }
        }
        $peakSheet.Save($Destination, [Drawing.Imaging.ImageFormat]::Jpeg)
        Write-Output $Destination
    } finally { $peakFont.Dispose(); $peakGraphics.Dispose(); $peakSheet.Dispose() }
}

New-ReviewSheet (Join-Path $OutputRoot 'review-wide') (Join-Path $OutputRoot 'Storyboard-Wide.jpg') 3 640 360
New-ReviewSheet (Join-Path $OutputRoot 'review-vertical') (Join-Path $OutputRoot 'Storyboard-Vertical.jpg') 5 270 480
