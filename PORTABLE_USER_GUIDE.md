# Buttler - Portable Edition

## About

**Buttler** is a modern game server management tool with Discord integration.

This is the **portable edition** - a single executable file that requires no installation!

## Quick Start

### Running Buttler

1. **Double-click** `Buttler.exe`
2. That's it! No installation needed.

### First-Time Setup

When you run Buttler for the first time:

1. The app will create configuration files in `%AppData%\Buttler\`
2. Add your first game server using the **"[+] Add"** button
3. (Optional) Configure Discord bot via **Tools ? Discord Settings**

## System Requirements

- **OS:** Windows 10 (version 1607+) or Windows Server 2016+
- **Architecture:** x64 (64-bit)
- **RAM:** 100 MB minimum
- **Disk Space:** ~150 MB (executable + config files)

## Features

? **Game Server Management**
- Start/Stop game servers
- Monitor server status
- Port monitoring and connectivity checks
- Support for Minecraft, 7 Days to Die, and more

?? **Discord Integration**
- Control servers remotely via Discord commands
- Automatic status updates
- Real-time notifications

??? **System Tray**
- Minimize to system tray
- Start/stop servers from tray menu
- Quick access to settings

?? **Port Monitoring**
- Check if server is reachable
- Verify port forwarding
- Monitor localhost, public IP, and domain connectivity

## Basic Usage

### Managing Servers

1. **Add a Server:**
   - Click **[+] Add** or use **File ? Add Server** (Ctrl+N)
   - Fill in server details
   - Click **OK**

2. **Start a Server:**
   - Select server from the list
   - Click **[+] Start Server**
   - Server will run hidden in the background

3. **Stop a Server:**
   - Select running server
   - Click **[X] Stop Server**

### Discord Bot Setup

1. Go to **Tools ? Discord Settings** (Ctrl+D)
2. Enter your Discord bot token
3. Enter Guild ID (optional, but recommended)
4. Set status channel ID (for auto-updates)
5. Click **Save & Close**
6. Check **"Enable Discord Bot"** in the main window

### Discord Commands

Once the bot is running:
- `/servers` - List all servers
- `/start server:ServerName` - Start a server
- `/stop server:ServerName` - Stop a server
- `/status server:ServerName` - Get server status

### System Tray

Minimize Buttler to the system tray:
- **View ? Minimize to Tray** from menu
- Or configure **Tools ? Application Settings** to minimize on close

Right-click the tray icon for quick actions!

## Configuration Files

Buttler stores configuration in:
```
%AppData%\Buttler\
```

Files stored:
- `servers.json` - Your server configurations
- `discord-config.json` - Discord bot settings
- `app-settings.json` - Application preferences

### Backup Your Configuration

To backup your servers and settings:
1. Press `Win+R`, type `%AppData%\Buttler`, press Enter
2. Copy all `.json` files to a safe location
3. To restore, copy them back to the same folder

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| **Ctrl+N** | Add new server |
| **Ctrl+D** | Discord settings |
| **Ctrl+P** | Application settings |
| **Alt+F4** | Exit application |

## Troubleshooting

### Buttler won't start
- Make sure you're running Windows 10 version 1607 or later
- Try running as Administrator
- Check antivirus isn't blocking it

### Server won't start
- Verify the executable path is correct
- Check if the port is already in use
- Look at the log window for error messages

### Discord bot not connecting
- Verify bot token is correct
- Make sure bot is invited to your Discord server
- Check internet connection
- Look at logs for specific errors

### "Port already in use" error
- Another program is using that port
- Stop the conflicting program first
- Or change the port in your server's configuration

### Servers run as hidden windows
This is intentional! Servers run in the background without visible console windows. Use Buttler to monitor their status.

## Tips

?? **Auto-start on Windows Startup**
- Press `Win+R`, type `shell:startup`, press Enter
- Create a shortcut to `Buttler.exe` in this folder
- In Application Settings, enable "Start minimized to tray"

?? **Monitor-Only Mode**
- Use this for servers you started externally
- Buttler will monitor status but won't start/stop them
- Enable in server settings

?? **Port Monitoring**
- Enable for batch file servers
- Provides more accurate status detection
- Allows checking network connectivity

?? **Discord Reporting Per-Server**
- Enable for important servers
- Get notifications when they start/stop
- Auto-updating status messages

## Support

### Getting Help

1. Check the logs in the main window
2. Review error messages carefully
3. Make sure all paths are correct
4. Try restarting the application

### Common Issues

**Q: Where did my servers go?**  
A: They're saved in `%AppData%\Buttler\servers.json`. If you copied Buttler.exe to a new computer, you need to copy this file too.

**Q: Can I run this on a server/VPS?**  
A: Yes! Buttler works on Windows Server 2016+ as well.

**Q: Does this phone home?**  
A: No. Buttler only makes network connections for:
- Discord bot (if enabled)
- Port monitoring (checking if your servers are reachable)
- Public IP detection (for connectivity status)

**Q: How do I uninstall?**  
A: Just delete `Buttler.exe` and (optionally) the config folder at `%AppData%\Buttler\`.

## Updates

Check the GitHub repository for new versions:
https://github.com/imgoingdigital/the-buttler

Download the latest `Buttler.exe` and replace your old one. Your configuration will be preserved.

## Credits

**Buttler - Game Server Manager**  
Version: 1.0.0  
Platform: .NET 8 / WPF  
© 2024 - Built with ??

### Technologies Used
- .NET 8
- WPF (Windows Presentation Foundation)
- Discord.Net
- Hardcodet.NotifyIcon.Wpf

## License

This software is provided "as-is" without any warranty.

---

**Enjoy managing your game servers!** ????
