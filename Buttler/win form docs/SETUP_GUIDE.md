# SETUP GUIDE - IMPORTANT

## Quick Setup Steps

Since Visual Studio has the project file open, please follow these steps:

### Step 1: Close Visual Studio
Close Visual Studio completely to unlock the project file.

### Step 2: Update Project File
1. Navigate to: `D:\VSWorkspace\Game\Buttler\Buttler\`
2. **Backup your current `Buttler.csproj`** (rename it to `Buttler.csproj.backup`)
3. Rename `Buttler.csproj.new` to `Buttler.csproj`
4. Delete the old Service1 files (they're no longer needed):
   - `Service1.cs`
   - `Service1.Designer.cs`

### Step 3: Restore NuGet Packages
1. Reopen Visual Studio
2. Open the solution
3. Right-click on the solution in Solution Explorer
4. Select **"Restore NuGet Packages"**
5. Wait for all packages to download and install

### Step 4: Build the Project
1. Press `Ctrl+Shift+B` or go to **Build > Build Solution**
2. Fix any errors if they appear (shouldn't be any)

### Step 5: Configure Discord Bot (Optional)
1. Run the application
2. In the "Discord Bot" section:
   - Enter your Discord Bot Token
   - (Optional) Enter your Guild/Server ID
   - Check "Enable Discord Bot"

### Step 6: Add Your First Server
1. Click the "Add" button
2. Enter a server name
3. Browse to your game server executable or batch file
4. Click OK

### Step 7: Test
1. Select your server from the list
2. Click "Start" to launch it
3. Check the log window for status
4. Try Discord commands if you enabled the bot

## Alternative: Manual Project File Edit

If you prefer to edit the project file manually without replacing it:

1. Close Visual Studio
2. Open `Buttler.csproj` in a text editor
3. Replace the entire `<ItemGroup>` section that contains `<Compile Include=...>` with the content from `Buttler.csproj.new`
4. Make sure these are included in references:
   - `System.Drawing`
   - `System.Windows.Forms`
5. Remove references to:
   - `System.ServiceProcess` (no longer needed)
6. Add the `<EmbeddedResource>` section for the .resx files
7. Save and reopen in Visual Studio

## Troubleshooting

### "Cannot find Discord.Net assemblies"
- Make sure you've restored NuGet packages
- Try cleaning and rebuilding: Build > Clean Solution, then Build > Rebuild Solution

### "Missing references"
- Close Visual Studio
- Delete the `bin` and `obj` folders in the Buttler project directory
- Reopen and restore NuGet packages

### "Form designer errors"
- This is normal during the initial build
- Build the solution first (Ctrl+Shift+B)
- Then close and reopen the designer files

### Application crashes on startup
- Check that all NuGet packages are installed
- Verify .NET Framework 4.7.2 is installed on your machine
- Check the Output window for specific error messages

## Project Structure Created

```
Buttler/
??? Forms/
?   ??? MainForm.cs              ? Created - Main UI
?   ??? MainForm.Designer.cs     ? Created
?   ??? MainForm.resx            ? Created
?   ??? AddServerDialog.cs       ? Created - Server add/edit dialog
?   ??? AddServerDialog.Designer.cs ? Created
?   ??? AddServerDialog.resx     ? Created
??? Models/
?   ??? GameServer.cs            ? Created - Data model
??? Services/
?   ??? GameServerManager.cs     ? Created - Process management
?   ??? DiscordBotService.cs     ? Created - Discord integration
??? Program.cs                    ? Updated - Entry point
??? packages.config              ? Created - NuGet packages
??? Buttler.csproj.new          ? Created - New project file
??? README.md                    ? Created - Documentation
```

## Files to Delete (Old Windows Service Files)
- ? Service1.cs
- ? Service1.Designer.cs

These are no longer needed since we converted from Windows Service to Windows Forms.

## What Was Built

You now have a complete Windows Forms application with:

? **UI Features:**
- Server list with add/edit/remove functionality
- Start/Stop buttons for server control
- System tray support (minimize to tray)
- Real-time log window
- Discord bot configuration panel

? **Server Management:**
- Register any executable or batch file
- Start/stop game servers
- Automatic process monitoring
- Persistent configuration (saved to %AppData%\Buttler)

? **Discord Integration:**
- Slash commands for remote control
- `/servers` - List all servers
- `/start <name>` - Start a server
- `/stop <name>` - Stop a server
- `/status <name>` - Check server status

? **System Tray:**
- Minimize to tray instead of taskbar
- Double-click to restore
- Right-click menu for quick actions

## Next Steps

1. Complete the setup steps above
2. Read the README.md for detailed usage instructions
3. Configure your Discord bot (if needed)
4. Add your game servers
5. Enjoy automated server management!

## Support

If you encounter any issues:
1. Check the log window in the application
2. Review the README.md troubleshooting section
3. Verify all NuGet packages are installed correctly
4. Make sure the project builds without errors first
