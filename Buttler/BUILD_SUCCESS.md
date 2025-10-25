# ? WPF Migration Complete - SUCCESS!

## ?? Status: BUILD SUCCESSFUL

Your Buttler application has been successfully converted from WinForms to WPF with MVVM architecture!

## ?? What Was Created

### Core Architecture Files

? **Models/**
- `GameServer.cs` - Server configuration model with INotifyPropertyChanged

? **Services/**
- `GameServerManager.cs` - Process management and configuration persistence
- `DiscordBotService.cs` - Discord bot with slash commands integration

? **ViewModels/**
- `MainViewModel.cs` - MVVM ViewModel with commands and data binding

? **Views/**
- `AddServerDialog.xaml` + `.xaml.cs` - Add/Edit server dialog

? **Converters/**
- `ValueConverters.cs` - Value converters for UI (StatusToColor, StatusToText, NullToBool)

? **Updated Files:**
- `MainWindow.xaml` - Modern UI with data binding (using DataTriggers instead of converters)
- `MainWindow.xaml.cs` - ViewModel integration and system tray support
- `App.xaml` - Application resources with converters

## ?? Features Implemented

### ? Server Management
- Add, edit, remove servers
- Start/stop with process monitoring  
- Auto-detect server crashes
- Persistent configuration (`%AppData%\Buttler\servers.json`)
- Support for .exe, .bat, .cmd files

### ? Discord Bot Integration
- **Slash Commands:**
  - `/servers` - List all servers
  - `/start server:Name` - Start a server
  - `/stop server:Name` - Stop a server
  - `/status server:Name` - Check server status
- Guild-specific or global command registration
- Real-time status updates
- Error handling and logging

### ? System Tray
- Minimize to tray instead of closing
- Double-click to restore window
- Context menu (Show/Exit)
- Balloon notifications

### ? Modern UI
- Clean WPF design with rounded corners
- Color-coded server status (Green=Running, Gray=Stopped)
- Responsive layout
- Real-time log window
- Modern button styles

## ?? Technology Stack

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 8.0 | Target framework |
| WPF | Built-in | UI framework |
| MVVM | Pattern | Architecture |
| Discord.Net | 3.12.0 | Discord API |
| Newtonsoft.Json | 13.0.3 | JSON serialization |
| Hardcodet.NotifyIcon.Wpf | 1.1.0 | System tray |
| CommunityToolkit.Mvvm | 8.2.2 | MVVM helpers |

## ?? How to Run

### Option 1: Visual Studio
1. Open `Buttler.sln`
2. Press **F5**

### Option 2: Command Line
```powershell
cd "D:\VSWorkspace\Game\Buttler\Buttler"
dotnet run
```

### Option 3: Build Release
```powershell
dotnet publish -c Release
# Output in: bin\Release\net8.0-windows\publish\
```

## ?? Usage Guide

### Adding a Server
1. Click **? Add** button
2. Enter server name (e.g., "Minecraft Server")
3. Browse to executable (e.g., `start.bat`)
4. Optionally add command-line arguments
5. Optionally set working directory
6. Click **OK**

### Starting/Stopping Servers
1. Select a server from the list
2. Click **?? Start Server** or **?? Stop Server**
3. View status in real-time (green badge = running)
4. Monitor log window for detailed info

### Discord Bot Setup
1. Go to [Discord Developer Portal](https://discord.com/developers/applications)
2. Create a new application
3. Go to "Bot" section, create a bot
4. Copy the bot token
5. Invite bot to your server with:
   - Bot permission
   - `applications.commands` scope
   - "Send Messages" and "Use Slash Commands" permissions
6. In Buttler:
   - Paste bot token in "Bot Token" field
   - (Optional) Enter Guild ID for instant commands
   - Check "Enable Discord Bot"
7. Wait 1-2 minutes for commands to register
8. Test in Discord: `/servers`

### System Tray
- Click **[X]** window button ? Minimizes to tray
- Double-click tray icon ? Restores window
- Right-click tray icon ? Show/Exit menu

## ??? Architecture Highlights

### MVVM Pattern
```
View (XAML)
    ? Data Binding
ViewModel (MainViewModel)
    ? Business Logic
Model (GameServer) + Services (GameServerManager, DiscordBotService)
```

### Key Design Principles
- **Separation of Concerns:** UI, logic, and data are separate
- **Data Binding:** No manual UI updates needed
- **Commands:** Button clicks handled via ICommand
- **Events:** Services notify ViewModel of changes
- **Observable Collections:** UI automatically updates when data changes

### File Organization
```
Buttler/
??? Models/           # Data models
??? Services/         # Business logic
??? ViewModels/       # UI logic & commands
??? Views/            # XAML dialogs
??? Converters/       # Value converters
??? MainWindow.*      # Main UI
??? App.*             # Application entry
```

## ?? Data Storage

**Configuration File:**
```
%AppData%\Buttler\servers.json
```

**Example:**
```json
[
  {
    "Id": "uuid-here",
    "Name": "Minecraft Server",
    "ExecutablePath": "C:\\servers\\minecraft\\start.bat",
    "Arguments": "",
    "WorkingDirectory": "C:\\servers\\minecraft",
    "IsRunning": false,
    "ProcessId": null,
    "LastStarted": null
  }
]
```

## ?? Differences from WinForms

| Aspect | WinForms (Old) | WPF/MVVM (New) |
|--------|----------------|----------------|
| UI Framework | Windows Forms | WPF (XAML) |
| Architecture | Event-driven | MVVM Pattern |
| UI Updates | Manual (`textBox.Text = ...`) | Data Binding |
| Styling | Limited | Highly customizable |
| Code-behind | Heavy | Minimal |
| Testability | Difficult | Easy (ViewModels) |
| Modern Look | Basic | Modern with styles |

## ?? Customization Ideas

### Change Colors
Edit `MainWindow.xaml` resources:
```xaml
<Setter Property="Background" Value="#007ACC"/>  <!-- Primary -->
<Setter Property="Background" Value="#D32F2F"/>  <!-- Danger -->
<Setter Property="Background" Value="#4CAF50"/>  <!-- Success -->
```

### Add New Discord Commands
1. Edit `DiscordBotService.cs`
2. Add new command in `OnReady()`:
```csharp
var myCommand = new SlashCommandBuilder()
    .WithName("mycommand")
    .WithDescription("My custom command");
await guild.CreateApplicationCommandAsync(myCommand.Build());
```
3. Handle in `OnSlashCommandExecuted()`

### Add Server Profiles
1. Add `ProfileId` property to `GameServer`
2. Create `ServerProfile` model
3. Update UI to show profile selector
4. Modify `GameServerManager` to filter by profile

## ?? Known Limitations

1. **Folder Browser:** Uses file selection workaround (OpenFolderDialog requires Windows 11)
2. **System Tray Icon:** No custom icon (add `icon.ico` to project root)
3. **Console Output:** Server console output not captured (future enhancement)
4. **Auto-Restart:** Crashed servers don't auto-restart (future enhancement)

## ?? Documentation Files

- ? `README_WPF.md` - This file! Complete guide
- ? `WPF_MIGRATION_COMPLETE.md` - Migration details
- ? Original WinForms docs in `win form docs/` folder

## ?? Future Enhancement Ideas

- [ ] Capture and display server console output
- [ ] Scheduled server restarts (cron-like)
- [ ] Resource monitoring (CPU/RAM usage)
- [ ] Auto-restart on crash detection
- [ ] Multiple server profiles/groups
- [ ] Dark mode theme toggle
- [ ] Export/import server configurations
- [ ] Server backup automation
- [ ] Player count monitoring (game-specific)
- [ ] Web dashboard for remote management

## ? Testing Checklist

Before deploying, test these scenarios:

- [ ] Add a new server
- [ ] Edit existing server
- [ ] Remove a server
- [ ] Start a server (verify process starts)
- [ ] Stop a server (verify process terminates)
- [ ] Server crashes (verify status updates)
- [ ] Minimize to tray
- [ ] Restore from tray
- [ ] Enable Discord bot
- [ ] Use `/servers` command in Discord
- [ ] Use `/start` command in Discord
- [ ] Use `/stop` command in Discord
- [ ] Use `/status` command in Discord
- [ ] Configuration persists after restart

## ?? Learning Resources

### WPF/MVVM
- [Microsoft WPF Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [MVVM Pattern Guide](https://docs.microsoft.com/en-us/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern)

### Discord.Net
- [Discord.Net Documentation](https://discordnet.dev/)
- [Discord Developer Portal](https://discord.com/developers/docs)

### .NET 8
- [.NET 8 Documentation](https://docs.microsoft.com/en-us/dotnet/)

## ?? Credits

- **Discord.Net** - For Discord API integration
- **Hardcodet.NotifyIcon.Wpf** - For system tray support
- **CommunityToolkit.Mvvm** - For MVVM helpers
- **Newtonsoft.Json** - For JSON serialization

---

## ?? Congratulations!

You now have a fully functional WPF/MVVM game server manager with:
- ? Modern, clean UI
- ? Discord bot integration
- ? System tray support
- ? Persistent configuration
- ? Professional architecture
- ? Extensible codebase

**The application is ready to use!** Press F5 and enjoy your new WPF Buttler! ??

---

**Questions or Issues?**
- Review the log window for detailed error messages
- Check `%AppData%\Buttler\servers.json` for configuration issues
- Verify Discord bot token is correct
- Ensure .NET 8 SDK is installed

**Happy Server Management! ??**
