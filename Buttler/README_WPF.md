# Buttler - Game Server Manager (WPF/MVVM Edition)

## ?? Overview

Buttler is a modern WPF application for managing multiple game servers with Discord bot integration. This is the WPF/MVVM version, converted from the original WinForms application.

## ? Features

- **Server Management**
  - Add, edit, and remove game servers
  - Start and stop servers with one click
  - Automatic process monitoring
  - Persistent configuration storage

- **Discord Bot Integration**
  - Remote server control via Discord slash commands
  - `/servers` - List all servers
  - `/start` - Start a server
  - `/stop` - Stop a server
  - `/status` - Check server status

- **System Tray Support**
  - Minimize to tray instead of closing
  - Quick access from system tray
  - Context menu with show/exit options

- **Modern UI**
  - Clean, modern design with WPF
  - Color-coded server status
  - Real-time log display
  - Responsive layout

## ?? Quick Start

### Prerequisites

- Windows 10 or later
- .NET 8 SDK installed
- Visual Studio 2022 (recommended) or VS Code

### Installation

1. **Clone or download the project**
2. **Open in Visual Studio**
   ```
   Open Buttler.sln
   ```

3. **Replace MainWindow.xaml**
   - Copy content from `MainWindow_CORRECTED.xaml`
   - Paste into `MainWindow.xaml`
   - Save the file

4. **Build the project**
   ```powershell
   dotnet build
   ```

5. **Run the application**
   ```powershell
   dotnet run
   ```
   Or press F5 in Visual Studio

## ?? Project Structure

```
Buttler/
??? Models/
?   ??? GameServer.cs                 # Server model with INotifyPropertyChanged
??? Services/
?   ??? GameServerManager.cs          # Process management & persistence
?   ??? DiscordBotService.cs          # Discord API integration
??? ViewModels/
?   ??? MainViewModel.cs              # Main window ViewModel
??? Views/
?   ??? AddServerDialog.xaml          # Add/Edit server dialog
?   ??? AddServerDialog.xaml.cs
??? Converters/
?   ??? ValueConverters.cs            # UI value converters
??? win form docs/
?   ??? WPF_MIGRATION_COMPLETE.md     # Migration guide
?   ??? ARCHITECTURE.md               # Original WinForms architecture
?   ??? ...other docs
??? MainWindow.xaml                    # Main window UI
??? MainWindow.xaml.cs                 # Main window code-behind
??? MainWindow_CORRECTED.xaml          # Corrected version (use this!)
??? App.xaml                           # Application resources
??? Buttler.csproj                     # Project file
```

## ?? Configuration

### Server Configuration

Servers are stored in:
```
%AppData%\Buttler\servers.json
```

### Discord Bot Setup

1. Create a bot at [Discord Developer Portal](https://discord.com/developers/applications)
2. Copy the bot token
3. Invite the bot to your server with these permissions:
   - Send Messages
   - Use Slash Commands
4. In Buttler:
   - Paste the bot token
   - (Optional) Enter Guild ID for instant command registration
   - Check "Enable Discord Bot"

## ?? Usage

### Adding a Server

1. Click "? Add"
2. Enter server name
3. Browse to executable (.exe, .bat, .cmd)
4. Optionally add arguments and working directory
5. Click OK

### Starting/Stopping Servers

1. Select a server from the list
2. Click "?? Start Server" or "?? Stop Server"
3. Monitor status in the log window

### Discord Commands

- `/servers` - List all registered servers
- `/start server:ServerName` - Start a specific server
- `/stop server:ServerName` - Stop a specific server
- `/status server:ServerName` - Check server status

### System Tray

- Click **[X]** to minimize to tray
- Double-click tray icon to restore
- Right-click for context menu

## ??? Architecture (MVVM)

### Model
- `GameServer` - Represents server configuration
- Implements `INotifyPropertyChanged` for data binding

### View
- `MainWindow.xaml` - Main UI
- `AddServerDialog.xaml` - Server configuration dialog
- Declarative XAML with data binding

### ViewModel
- `MainViewModel` - Handles UI logic and commands
- Exposes properties and commands for binding
- Coordinates between Model and Services

### Services
- `GameServerManager` - Process management
- `DiscordBotService` - Discord integration
- Business logic separated from UI

## ?? Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| Discord.Net | 3.12.0 | Discord API integration |
| Newtonsoft.Json | 13.0.3 | JSON serialization |
| Hardcodet.NotifyIcon.Wpf | 1.1.0 | System tray support |
| CommunityToolkit.Mvvm | 8.2.2 | MVVM helpers (RelayCommand) |

## ?? Troubleshooting

### Build Errors

**"The resource 'StatusToColorConverter' could not be resolved"**
- Solution: Replace MainWindow.xaml with content from `MainWindow_CORRECTED.xaml`

**"Ambiguity between 'MainWindow.notifyIcon'"**
- Solution: Delete `MainWindow_new.xaml` if it exists
- Make sure only one MainWindow.xaml exists

### Runtime Issues

**Discord bot not connecting**
- Verify bot token is correct
- Check internet connection
- Review log window for errors

**Server won't start**
- Verify executable path exists
- Check file permissions
- Review log window for details

**Servers don't persist**
- Check `%AppData%\Buttler\` folder exists
- Verify write permissions

## ?? Documentation

- [WPF_MIGRATION_COMPLETE.md](win%20form%20docs/WPF_MIGRATION_COMPLETE.md) - Full migration guide
- [ARCHITECTURE.md](win%20form%20docs/ARCHITECTURE.md) - Original WinForms architecture
- [DISCORD_COMMANDS.md](win%20form%20docs/DISCORD_COMMANDS.md) - Discord command reference

## ?? Customization

### Changing Colors

Edit MainWindow.xaml button styles:
- `#007ACC` - Primary blue
- `#D32F2F` - Danger red
- `#E0E0E0` - Secondary gray

### Adding Features

1. Add business logic to Services
2. Expose via ViewModel properties/commands
3. Bind in XAML View
4. Follow MVVM pattern

## ?? Known Issues

- Folder browser uses file selection workaround (OpenFolderDialog requires Windows 11)
- System tray icon doesn't show custom icon (add icon.ico to project)

## ?? Future Enhancements

- [ ] Console output capture
- [ ] Scheduled server restarts
- [ ] Resource monitoring (CPU/RAM)
- [ ] Auto-restart on crash
- [ ] Multiple server profiles
- [ ] Dark mode theme
- [ ] Export/import configurations

## ?? Contributing

This is a personal project, but suggestions and improvements are welcome!

## ?? License

This project is for personal use. Adjust licensing as needed.

## ?? Author

Created as a WPF/MVVM conversion of the original WinForms Buttler application.

---

## ?? IMPORTANT: First-Time Setup

**Before running the application, you MUST:**

1. Copy content from `MainWindow_CORRECTED.xaml`
2. Replace all content in `MainWindow.xaml`
3. Save the file
4. Build the project: `dotnet build`
5. Run: `dotnet run` or F5

This fixes the DataTrigger issues and removes converter dependencies.

---

**Happy Gaming! ??**
