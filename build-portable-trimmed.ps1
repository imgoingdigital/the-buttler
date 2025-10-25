# Buttler - Build Trimmed Portable Executable
# Self-contained but removes unused code (~40-50 MB)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Buttler Trimmed Build" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "??  WARNING: Trimming can cause runtime errors!" -ForegroundColor Yellow
Write-Host "   Test thoroughly before distributing!" -ForegroundColor Yellow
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

# Publish with trimming
Write-Host "[4/4] Publishing trimmed executable..." -ForegroundColor Yellow
Write-Host "    (This may take longer due to analysis...)" -ForegroundColor Gray
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=true -p:TrimMode=partial -o "bin\Publish\PortableTrimmed"

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  Build Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

# Show output file info
$exePath = "bin\Publish\PortableTrimmed\Buttler.exe"
if (Test-Path $exePath) {
    $fileInfo = Get-Item $exePath
    $fileSizeMB = [math]::Round($fileInfo.Length / 1MB, 2)
    
    Write-Host "Executable Location:" -ForegroundColor Cyan
    Write-Host "  $((Get-Location).Path)\$exePath" -ForegroundColor White
    Write-Host ""
    Write-Host "File Size:" -ForegroundColor Cyan
    Write-Host "  $fileSizeMB MB (vs 71 MB untrimmed)" -ForegroundColor White
    Write-Host ""
    Write-Host "??  IMPORTANT - TEST THOROUGHLY!" -ForegroundColor Yellow
    Write-Host "  Trimming can break:" -ForegroundColor Yellow
    Write-Host "  • Reflection-based features" -ForegroundColor Gray
    Write-Host "  • Dynamic loading" -ForegroundColor Gray
    Write-Host "  • Some WPF features" -ForegroundColor Gray
    Write-Host ""
    Write-Host "  Test all features before distributing!" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Comparison:" -ForegroundColor Cyan
    Write-Host "  Untrimmed:  71 MB" -ForegroundColor Gray
    Write-Host "  Trimmed:    $fileSizeMB MB" -ForegroundColor Green
    Write-Host "  Savings:    $([math]::Round(71 - $fileSizeMB, 2)) MB" -ForegroundColor Green
    Write-Host ""
    
    # Ask if user wants to open the folder
    $openFolder = Read-Host "Open output folder? (Y/N)"
    if ($openFolder -eq "Y" -or $openFolder -eq "y") {
        explorer.exe "bin\Publish\PortableTrimmed"
    }
} else {
    Write-Host "Error: Build failed or executable not found!" -ForegroundColor Red
}

Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
