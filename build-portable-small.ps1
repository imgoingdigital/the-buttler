# Buttler - Build Framework-Dependent Portable Executable
# Requires .NET 8 Desktop Runtime on target machine

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Buttler Small Build (Framework-Dependent)" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "??  NOTE: This build requires .NET 8 Desktop Runtime" -ForegroundColor Yellow
Write-Host "   Users must install: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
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

# Publish as framework-dependent single-file
Write-Host "[4/4] Publishing small portable executable..." -ForegroundColor Yellow
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=false -o "bin\Publish\PortableSmall"

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  Build Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

# Show output file info
$exePath = "bin\Publish\PortableSmall\Buttler.exe"
if (Test-Path $exePath) {
    $fileInfo = Get-Item $exePath
    $fileSizeMB = [math]::Round($fileInfo.Length / 1MB, 2)
    
    Write-Host "Executable Location:" -ForegroundColor Cyan
    Write-Host "  $((Get-Location).Path)\$exePath" -ForegroundColor White
    Write-Host ""
    Write-Host "File Size:" -ForegroundColor Cyan
    Write-Host "  $fileSizeMB MB (vs 71 MB self-contained)" -ForegroundColor White
    Write-Host ""
    Write-Host "??  REQUIREMENT:" -ForegroundColor Yellow
    Write-Host "  Users MUST have .NET 8 Desktop Runtime installed!" -ForegroundColor Yellow
    Write-Host "  Download: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Gray
    Write-Host ""
    Write-Host "Comparison:" -ForegroundColor Cyan
    Write-Host "  Self-Contained:      71 MB (no runtime needed)" -ForegroundColor Gray
    Write-Host "  Framework-Dependent: $fileSizeMB MB (requires .NET 8)" -ForegroundColor Green
    Write-Host ""
    
    # Ask if user wants to open the folder
    $openFolder = Read-Host "Open output folder? (Y/N)"
    if ($openFolder -eq "Y" -or $openFolder -eq "y") {
        explorer.exe "bin\Publish\PortableSmall"
    }
} else {
    Write-Host "Error: Build failed or executable not found!" -ForegroundColor Red
}

Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
