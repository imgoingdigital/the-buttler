# Buttler - Game Server Manager

A Windows Forms application for managing game servers with Discord bot integration and system tray support.

## Features

### 1. Server Management Tool
- **Register Game Servers**: Add game servers by specifying executable or batch files
- **Start/Stop Servers**: Control servers via intuitive UI
- **Server Status Monitoring**: Automatically tracks server process status
- **Persistent Configuration**: Server configurations are saved and loaded automatically

### 2. Discord Bot Integration
- **Remote Server Control**: Start and stop servers via Discord slash commands
- **Server Status**: Check server status from Discord
- **List Servers**: View all registered servers
- **Secure Configuration**: Bot token and guild ID configuration

### 3. System Tray Support
- **Minimize to Tray**: Application runs in the background without cluttering taskbar
- **Quick Access**: Double-click tray icon or right-click for menu
- **Run Headless**: Perfect for dedicated server machines

## Discord Commands

Once the Discord bot is enabled, you can use these slash commands:

- `/servers` - List all registered game servers
- `/start <server>` - Start a specific game server
- `/stop <server>` - Stop a running game server
- `/status <server>` - Check the status of a server

## Setup Instructions

### 1. Install NuGet Packages

The project requires several NuGet packages. To install them:

1. **Right-click on the solution** in Visual Studio
2. Select **"Restore NuGet Packages"**

Or manually install via Package Manager Console:
```powershell
Install-Package Discord.Net -Version 3.12.0
Install-Package Newtonsoft.Json -Version 13.0.3
```

### 2. Configure Discord Bot (Optional)

To use the Discord integration:

1. Go to [Discord Developer Portal](https://discord.com/developers/applications)
2. Create a new application
3. Go to the "Bot" section and create a bot
4. Copy the bot token
5. Enable the following **Privileged Gateway Intents**:
   - Message Content Intent (if needed)
6. Go to OAuth2 > URL Generator
   - Select scopes: `bot`, `applications.commands`
   - Select permissions: `Send Messages`, `Use Slash Commands`
7. Use the generated URL to invite the bot to your server
8. Copy your Discord Server (Guild) ID:
   - Enable Developer Mode in Discord (User Settings > Advanced)
   - Right-click your server icon > Copy ID

### 3. Project File Update

Since the `.csproj` file is currently open in Visual Studio, you need to update it manually:

1. **Close Visual Studio**
2. Open `Buttler.csproj` in a text editor
3. Replace the `<ItemGroup>` containing `<Compile Include=...>` with:

```xml
  <ItemGroup>
    <Compile Include="Forms\AddServerDialog.cs">
      <SubType>Form</SubType>
    </Compile>
    <Compile Include="Forms\AddServerDialog.Designer.cs">
      <DependentUpon>AddServerDialog.cs</DependentUpon>
    </Compile>
    <Compile Include="Forms\MainForm.cs">
      <SubType>Form</SubType>
    </Compile>
    <Compile Include="Forms\MainForm.Designer.cs">
      <DependentUpon>MainForm.cs</DependentUpon>
    </Compile>
    <Compile Include="Models\GameServer.cs" />
    <Compile Include="Program.cs" />
    <Compile Include="Properties\AssemblyInfo.cs" />
    <Compile Include="Services\DiscordBotService.cs" />
    <Compile Include="Services\GameServerManager.cs" />
  </ItemGroup>
```

4. Add after the `<None Include=...>` section:

```xml
  <ItemGroup>
    <EmbeddedResource Include="Forms\AddServerDialog.resx">
      <DependentUpon>AddServerDialog.cs</DependentUpon>
    </EmbeddedResource>
    <EmbeddedResource Include="Forms\MainForm.resx">
      <DependentUpon>MainForm.cs</DependentUpon>
    </EmbeddedResource>
  </ItemGroup>
```

5. Add these references to the `<ItemGroup>` containing `<Reference Include="System"...>`:

```xml
    <Reference Include="System.Drawing" />
    <Reference Include="System.Windows.Forms" />
```

6. **Reopen Visual Studio** and reload the project

## Usage

### Adding a Game Server

1. Click **"Add"** button
2. Enter a friendly name for your server
3. Browse and select the executable or batch file
4. (Optional) Add command-line arguments
5. (Optional) Set a custom working directory
6. Click **"OK"**

### Starting/Stopping Servers

1. Select a server from the list
2. Click **"Start"** to launch the server
3. Click **"Stop"** to terminate the server
4. Monitor the log window for status updates

### Enabling Discord Bot

1. Enter your Discord bot token
2. (Optional) Enter your Guild ID for faster command registration
3. Check **"Enable Discord Bot"**
4. Wait for the log to confirm bot connection
5. Use slash commands in Discord to control servers

### System Tray

- Click the **X** button to minimize to system tray
- Double-click the tray icon to restore the window
- Right-click the tray icon for quick menu:
  - **Show**: Restore the main window
  - **Exit**: Close the application completely

## Configuration Files

Server configurations are stored in:
```
%AppData%\Buttler\servers.json
```

This file is automatically created and updated when you add, edit, or remove servers.

## Troubleshooting

### Discord Bot Not Connecting
- Verify your bot token is correct
- Check that the bot has been invited to your server
- Ensure your internet connection is active

### Server Won't Start
- Verify the executable path is correct
- Check file permissions
- Review the log window for error messages
- Ensure no other process is using required ports

### Application Crashes on Startup
- Make sure all NuGet packages are restored
- Check that .NET Framework 4.7.2 is installed
- Review Visual Studio error list for compilation errors

## Technical Details

- **Framework**: .NET Framework 4.7.2
- **UI**: Windows Forms
- **Discord Integration**: Discord.Net 3.12.0
- **JSON Serialization**: Newtonsoft.Json 13.0.3
- **Process Management**: System.Diagnostics

## Project Structure

```
Buttler/
??? Forms/
?   ??? MainForm.cs              # Main application window
?   ??? MainForm.Designer.cs
?   ??? MainForm.resx
?   ??? AddServerDialog.cs       # Dialog for adding/editing servers
?   ??? AddServerDialog.Designer.cs
?   ??? AddServerDialog.resx
??? Models/
?   ??? GameServer.cs            # Server configuration model
??? Services/
?   ??? GameServerManager.cs     # Server process management
?   ??? DiscordBotService.cs     # Discord bot integration
??? Program.cs                    # Application entry point
??? packages.config               # NuGet package references
```

## Future Enhancements

Potential features to add:
- Server console output capture
- Scheduled server restarts
- Multiple Discord bot commands (restart, custom commands)
- Server performance monitoring (CPU, memory usage)
- Automatic crash detection and restart
- Web-based dashboard
- Multi-server start/stop profiles

## License

This is a personal utility tool. Modify and use as needed for your home server setup.
