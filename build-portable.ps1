# Buttler - Build Portable Single-File Executable
# This script builds a self-contained, single-file executable for Windows x64

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Buttler Portable Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Navigate to project directory
$projectPath = "Buttler"
if (Test-Path $projectPath) {
    Set-Location $projectPath
}

# Clean previous builds
Write-Host "[1/4] Cleaning previous builds..." -ForegroundColor Yellow
dotnet clean -c Release | Out-Null

# Restore NuGet packages
Write-Host "[2/4] Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore | Out-Null

# Build the project
Write-Host "[3/4] Building in Release mode..." -ForegroundColor Yellow
dotnet build -c Release | Out-Null

# Publish as single-file executable
Write-Host "[4/4] Publishing portable executable..." -ForegroundColor Yellow
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "bin\Publish\Portable"

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  Build Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

# Show output file info
$exePath = "bin\Publish\Portable\Buttler.exe"
if (Test-Path $exePath) {
    $fileInfo = Get-Item $exePath
    $fileSizeMB = [math]::Round($fileInfo.Length / 1MB, 2)
    
    Write-Host "Executable Location:" -ForegroundColor Cyan
    Write-Host "  $((Get-Location).Path)\$exePath" -ForegroundColor White
    Write-Host ""
    Write-Host "File Size:" -ForegroundColor Cyan
    Write-Host "  $fileSizeMB MB" -ForegroundColor White
    Write-Host ""
    Write-Host "This is a fully portable, self-contained executable!" -ForegroundColor Green
    Write-Host "It includes:" -ForegroundColor Green
    Write-Host "  - .NET 8 Runtime" -ForegroundColor Gray
    Write-Host "  - All dependencies" -ForegroundColor Gray
    Write-Host "  - Application resources" -ForegroundColor Gray
    Write-Host ""
    Write-Host "You can copy this .exe to any Windows x64 machine and run it!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Configuration files will be stored in:" -ForegroundColor Cyan
    Write-Host "  %AppData%\Buttler\" -ForegroundColor White
    Write-Host ""
    
    # Ask if user wants to open the folder
    $openFolder = Read-Host "Open output folder? (Y/N)"
    if ($openFolder -eq "Y" -or $openFolder -eq "y") {
        explorer.exe "bin\Publish\Portable"
    }
} else {
    Write-Host "Error: Build failed or executable not found!" -ForegroundColor Red
}

Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
