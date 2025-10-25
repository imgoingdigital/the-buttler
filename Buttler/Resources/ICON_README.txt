# Buttler Application Icon

## Current Status
A default icon file `buttler.ico` has been created and placed in the `Resources` folder.

## Icon Location
- **File:** `Resources/buttler.ico`
- **Usage:** System tray icon and application icon

## Default Icon
The default icon is a simple game controller design. To customize:

### Option 1: Use Online Icon Generator
1. Go to https://www.favicon-generator.org/ or https://iconverticons.com/
2. Upload an image (PNG/JPG recommended, 256x256 or higher)
3. Download as `.ico` file
4. Replace `Resources/buttler.ico` with your new icon

### Option 2: Use Photoshop/GIMP
1. Create/edit image (256x256 px recommended)
2. Save as `.ico` format with multiple sizes:
   - 256x256 (Vista/7/8/10/11)
   - 128x128 (High DPI)
   - 64x64 (Standard)
   - 48x48 (Windows)
   - 32x32 (Small)
   - 16x16 (Tiny)
3. Replace `Resources/buttler.ico`

### Option 3: Quick ASCII Icon
The default icon includes a game controller symbol (??) design.

## Usage in Code
The icon is referenced in:
- **MainWindow.xaml:** `Icon="Resources/buttler.ico"` (window icon)
- **MainWindow.xaml:** `IconSource="Resources/buttler.ico"` (tray icon)

## Requirements
- **Format:** `.ico` file
- **Recommended Size:** 256x256 pixels
- **Transparency:** Supported
- **Color Depth:** 32-bit recommended

## Icon Design Tips
For a game server manager, consider:
- ?? Game controller
- ??? Server/computer
- ? Power/control symbol
- ?? Target/management
- ?? Tools/settings

## Build Integration
The icon is automatically included in the build output via:
```xml
<Resource Include="Resources\buttler.ico" />
```

No additional configuration needed - just replace the file and rebuild!

## Testing
After replacing the icon:
1. **Clean solution:** Build ? Clean Solution
2. **Rebuild:** Build ? Rebuild Solution  
3. **Run application:** F5
4. Check window title bar icon
5. Check system tray icon
6. Check exe file icon in Explorer

---

**Need Help?** Check online icon generators or use free icon sites like:
- https://www.flaticon.com/
- https://icons8.com/
- https://www.iconfinder.com/
