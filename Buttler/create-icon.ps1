# PowerShell script to create a simple Buttler icon

Add-Type -AssemblyName System.Drawing

# Create a 256x256 bitmap
$bmp = New-Object System.Drawing.Bitmap(256, 256)
$g = [System.Drawing.Graphics]::FromImage($bmp)

# Enable anti-aliasing
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAlias

# Draw blue background circle
$brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(33, 150, 243))
$g.FillEllipse($brush, 10, 10, 236, 236)

# Draw white "B" letter
$font = New-Object System.Drawing.Font('Arial', 140, [System.Drawing.FontStyle]::Bold)
$whiteBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
$g.DrawString('B', $font, $whiteBrush, 55, 30)

# Clean up graphics object
$g.Dispose()

# Save as PNG first (better quality)
$pngPath = "Resources\buttler_temp.png"
$bmp.Save($pngPath, [System.Drawing.Imaging.ImageFormat]::Png)

# Convert to ICO using .NET Icon class
$icon = [System.Drawing.Icon]::FromHandle($bmp.GetHicon())
$stream = [System.IO.File]::Create("Resources\buttler.ico")
$icon.Save($stream)
$stream.Close()

# Clean up
$bmp.Dispose()
Remove-Item $pngPath -ErrorAction SilentlyContinue

Write-Host "? Icon created successfully at: Resources\buttler.ico" -ForegroundColor Green
Write-Host "Rebuild your project to use the new icon!" -ForegroundColor Yellow
