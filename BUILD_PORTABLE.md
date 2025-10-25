# Building Buttler as a Portable Single-File Executable

## Overview

Buttler can be built as a **portable, self-contained, single-file executable** that includes:
- .NET 8 Runtime
- All dependencies (Discord.Net, Newtonsoft.Json, etc.)
- Application resources (icons, etc.)
- No installation required!

## Quick Build

### Method 1: Using the Build Script (Easiest)

Simply double-click:
```
build-portable.bat
```

Or run in PowerShell:
```powershell
.\build-portable.ps1
```

### Method 2: Manual Build

Navigate to the solution directory and run:
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o bin\Publish\Portable
```

## Output

After building, you'll find:
```
Buttler\bin\Publish\Portable\Buttler.exe
```

**File Size:** Approximately 80-120 MB (includes entire .NET runtime)

## Distribution

The `Buttler.exe` file is **completely portable**:

? **No installation required**  
? **No .NET runtime installation needed**  
? **Copy to any Windows x64 machine**  
? **Run from USB drive or network share**  
? **No registry changes**  

### How to Share

1. Build the executable using one of the methods above
2. Copy `Buttler.exe` from `bin\Publish\Portable\`
3. Share this single file with others
4. Recipients can run it immediately!

## Configuration Storage

Even though the executable is portable, configuration files are stored in:
```
%AppData%\Buttler\
```

This includes:
- `servers.json` - Server configurations
- `discord-config.json` - Discord bot settings
- `app-settings.json` - Application settings

### Making Config Files Portable Too (Optional)

If you want truly portable configuration (e.g., for USB deployment), you can modify the code to use:
```csharp
// In GameServerManager.cs, DiscordConfigService.cs, and AppSettingsService.cs
// Change from:
Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)

// To:
AppDomain.CurrentDomain.BaseDirectory
```

This makes config files store next to the .exe instead of in AppData.

## Platform Support

### Current Build
- **Platform:** Windows x64
- **OS Requirement:** Windows 10 version 1607+ or Windows Server 2016+

### Building for Other Platforms

You can build for other Windows architectures:

**Windows ARM64:**
```bash
dotnet publish -c Release -r win-arm64 --self-contained true -p:PublishSingleFile=true
```

**Windows x86 (32-bit):**
```bash
dotnet publish -c Release -r win-x86 --self-contained true -p:PublishSingleFile=true
```

## Build Configuration Details

The project is configured in `Buttler.csproj` with:

```xml
<PublishSingleFile>true</PublishSingleFile>
<SelfContained>true</SelfContained>
<RuntimeIdentifier>win-x64</RuntimeIdentifier>
<IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>
<EnableCompressionInSingleFile>true</EnableCompressionInSingleFile>
```

### What Each Setting Does

| Setting | Purpose |
|---------|---------|
| `PublishSingleFile` | Bundles everything into one .exe |
| `SelfContained` | Includes .NET runtime in the executable |
| `RuntimeIdentifier` | Specifies Windows x64 platform |
| `IncludeNativeLibrariesForSelfExtract` | Bundles native DLLs |
| `EnableCompressionInSingleFile` | Compresses the bundle (smaller file) |
| `DebugType=embedded` | Embeds debug symbols in the .exe |

## Reducing File Size

The executable is large (~100MB) because it includes the entire .NET runtime. Options to reduce size:

### Option 1: Framework-Dependent Build (Requires .NET 8)
Recipients need .NET 8 Desktop Runtime installed, but file size drops to ~5MB:
```bash
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

### Option 2: Enable Trimming (Risky for WPF)
Can reduce size by 30-40% but may break reflection-based features:
```xml
<PublishTrimmed>true</PublishTrimmed>
<TrimMode>partial</TrimMode>
```

?? **Not recommended for WPF applications** - can cause runtime errors.

## Troubleshooting

### Build Fails with "Could not find a part of the path"
- Ensure you're running from the solution root directory
- Check that `Buttler/` folder exists

### Executable is Very Large
- This is normal! Self-contained apps include the entire runtime
- Expected size: 80-120 MB
- Alternative: Use framework-dependent build (see "Reducing File Size")

### "This app can't run on your PC"
- Wrong platform - rebuild with correct RuntimeIdentifier
- For 32-bit Windows, use `win-x86` instead of `win-x64`

### Antivirus Flags the Executable
- Normal for self-contained executables
- Add exception in your antivirus
- Sign the executable with a code signing certificate (for distribution)

## Signing the Executable (For Distribution)

For public distribution, consider code signing:

1. Obtain a code signing certificate
2. Sign the executable:
```powershell
signtool sign /f "certificate.pfx" /p "password" /t http://timestamp.digicert.com Buttler.exe
```

This prevents Windows SmartScreen warnings.

## Testing the Build

After building, test the executable:

1. Copy `Buttler.exe` to a clean Windows machine (or VM)
2. Run the executable
3. Verify all features work:
   - [ ] Application starts
   - [ ] Can add servers
   - [ ] Can start/stop servers
   - [ ] Discord bot connects
   - [ ] System tray works
   - [ ] Settings persist after restart

## Version Management

Current version is set in `Buttler.csproj`:
```xml
<Version>1.0.0</Version>
```

Update this before each release build.

## GitHub Releases

To create a release:

1. Build the portable executable
2. Create a GitHub release tag (e.g., `v1.0.0`)
3. Upload `Buttler.exe` as a release asset
4. Add release notes

Example release notes:
```markdown
## Buttler v1.0.0 - Portable Edition

### Features
- Game server management
- Discord bot integration
- System tray support
- Port monitoring

### Download
- **Buttler.exe** (Windows x64, ~100MB)
  - Self-contained, no installation required
  - Includes .NET 8 runtime

### Requirements
- Windows 10 (1607+) or Windows Server 2016+
- x64 processor

### How to Use
1. Download Buttler.exe
2. Run it - no installation needed!
3. Add your game servers
4. Configure Discord bot (optional)
5. Minimize to system tray
```

## CI/CD Integration

For automated builds, add to GitHub Actions:

```yaml
name: Build Portable Release

on:
  push:
    tags:
      - 'v*'

jobs:
  build:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'
      - name: Publish
        run: dotnet publish Buttler/Buttler.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o output
      - name: Upload Release Asset
        uses: actions/upload-artifact@v3
        with:
          name: buttler-portable
          path: output/Buttler.exe
```

## Summary

? **One-command build** - Just run `build-portable.bat`  
? **Single .exe output** - Easy to distribute  
? **No dependencies** - Includes everything needed  
? **Portable** - Run from anywhere  
? **Professional** - Ready for public release  

---

**Happy Building!** ??

For questions or issues, check the main README or open an issue on GitHub.
