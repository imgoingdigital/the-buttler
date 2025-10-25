@echo off
echo Creating Buttler Icon...
echo.
echo This script creates a simple icon file for Buttler.
echo.
echo For best results, use one of these online tools:
echo   - https://www.favicon-generator.org/
echo   - https://iconverticons.com/
echo   - https://www.icoconverter.com/
echo.
echo Steps:
echo 1. Create or find a PNG/JPG image (256x256 recommended)
echo 2. Upload to one of the sites above
echo 3. Download the generated .ico file
echo 4. Save it as: Resources\buttler.ico
echo 5. Rebuild the project
echo.
echo Alternative: Use this PowerShell script to create a basic icon
echo.
pause

REM Create a basic icon using PowerShell
powershell -Command "Add-Type -AssemblyName System.Drawing; $bmp = New-Object System.Drawing.Bitmap(256, 256); $g = [System.Drawing.Graphics]::FromImage($bmp); $g.Clear([System.Drawing.Color]::FromArgb(33, 150, 243)); $font = New-Object System.Drawing.Font('Arial', 120, [System.Drawing.FontStyle]::Bold); $brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White); $g.DrawString('B', $font, $brush, 50, 40); $g.Dispose(); $icon = [System.Drawing.Icon]::FromHandle($bmp.GetHicon()); $stream = [System.IO.File]::Create('Resources\buttler.ico'); $icon.Save($stream); $stream.Close(); Write-Host 'Icon created successfully!'"

echo.
echo Icon created at: Resources\buttler.ico
echo Rebuild your project to use the new icon!
pause
