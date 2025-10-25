# ?? BUTTLER - QUICK REFERENCE CARD

## ?? SETUP (DO THIS FIRST)

```
???????????????????????????????????????????????
?  1. Close Visual Studio                     ?
?  2. Run setup.bat                           ?
?  3. Reopen Visual Studio                    ?
?  4. Right-click solution ? Restore NuGet    ?
?  5. Press F6 (Build)                        ?
?  6. Press F5 (Run)                          ?
???????????????????????????????????????????????
```

## ?? MAIN FEATURES

| Feature | How to Use |
|---------|------------|
| **Add Server** | Click "Add" ? Browse executable ? Enter name ? OK |
| **Start Server** | Select server ? Click "Start" |
| **Stop Server** | Select server ? Click "Stop" |
| **Edit Server** | Select server ? Click "Edit" |
| **Remove Server** | Select server ? Click "Remove" |
| **Minimize to Tray** | Click X button |
| **Restore from Tray** | Double-click tray icon |
| **Enable Discord** | Enter bot token ? Check "Enable Discord Bot" |

## ?? DISCORD COMMANDS

```
/servers              ? List all servers
/start server:<name>  ? Start a server
/stop server:<name>   ? Stop a server
/status server:<name> ? Check server status
```

## ?? FILE LOCATIONS

| What | Where |
|------|-------|
| **Server Config** | `%AppData%\Buttler\servers.json` |
| **Application** | `D:\VSWorkspace\Game\Buttler\` |
| **Executable** | `bin\Debug\Buttler.exe` (after build) |

## ?? KEYBOARD SHORTCUTS

| Key | Action |
|-----|--------|
| `F5` | Run application (VS) |
| `F6` | Build solution (VS) |
| `Ctrl+Shift+B` | Build (VS) |
| `Esc` | Close dialogs |

## ?? COMMON ISSUES & FIXES

| Problem | Solution |
|---------|----------|
| Compilation errors | Follow setup steps, restore NuGet packages |
| Discord bot won't start | Check token, verify bot is invited to server |
| Server won't start | Verify executable path, check permissions |
| Can't find tray icon | Check system tray overflow area |

## ?? DOCUMENTATION FILES

| File | Purpose |
|------|---------|
| `_START_HERE.md` | ?? **READ THIS FIRST** |
| `SETUP_GUIDE.md` | Step-by-step setup |
| `README.md` | Full user manual |
| `DISCORD_COMMANDS.md` | Discord bot guide |
| `ARCHITECTURE.md` | Technical details |

## ?? UI BUTTON QUICK GUIDE

```
Server List Buttons:
[Add]    - Register new game server
[Edit]   - Modify selected server
[Remove] - Delete selected server
[Start]  - Launch selected server (enabled when stopped)
[Stop]   - Terminate selected server (enabled when running)

Discord Section:
? Enable Discord Bot - Toggle bot on/off
Bot Token - Your Discord bot token
Guild ID - Your Discord server ID (optional)
```

## ?? SERVER CONFIGURATION FIELDS

| Field | Required? | Example |
|-------|-----------|---------|
| **Name** | ? Yes | "Minecraft Server" |
| **Executable** | ? Yes | `C:\servers\mc\start.bat` |
| **Arguments** | ? No | `-Xmx4G -jar server.jar` |
| **Working Dir** | ? No | `C:\servers\mc\` |

## ?? DISCORD BOT SETUP CHECKLIST

```
? Create bot at discord.com/developers
? Copy bot token
? Enable these intents (if needed):
   ? Message Content Intent
? Generate invite URL with:
   ? bot scope
   ? applications.commands scope
? Invite bot to your Discord server
? Copy Guild/Server ID (right-click server icon)
? Enter token in Buttler
? Enter Guild ID (optional, but faster)
? Check "Enable Discord Bot"
? Test with /servers command
```

## ?? TYPICAL WORKFLOW

### Starting Game Session:
```
1. Open Buttler
2. Select "Minecraft Server"
3. Click [Start]
4. Check log: "Server 'Minecraft Server' started"
5. Minimize to tray
6. Game!
```

### Stopping Game Session:
```
1. Restore from tray (double-click)
2. Select running server
3. Click [Stop]
4. Confirm in log: "Server stopped"
```

### Remote Control via Discord:
```
1. Enable Discord bot once
2. In Discord, type: /start server:Minecraft Server
3. Bot responds: ? Server started!
4. Later: /stop server:Minecraft Server
5. Bot responds: ? Server stopped!
```

## ? POWER USER TIPS

```
? Auto-detect crashes
   - App checks every 5 seconds if servers still running
   - Status automatically updates in UI

? Multiple servers
   - Add as many as you want
   - Start/stop independently
   - All from one interface

? Batch file support
   - Use .bat files for complex startup sequences
   - Include environment setup
   - Chain multiple commands

? Working directory
   - Leave empty to use executable's folder
   - Set custom for special cases
   - Important for relative paths

? Discord Guild ID
   - Speeds up command registration (instant vs 1 hour)
   - Optional but recommended
   - One per Discord server
```

## ?? EMERGENCY TROUBLESHOOTING

```
?? App won't build?
   ? Clean solution (Build > Clean)
   ? Restore NuGet (right-click solution)
   ? Rebuild (Build > Rebuild)

?? Server won't start?
   ? Check log window for error message
   ? Verify executable exists
   ? Test executable manually first
   ? Check file permissions

?? Discord bot offline?
   ? Verify token is correct
   ? Check "Enable Discord Bot" is checked
   ? Look for errors in log window
   ? Verify bot is invited to server

?? Can't find system tray icon?
   ? Check overflow area (^ arrow)
   ? May be hidden by Windows
   ? Hover to find "Buttler" tooltip
```

## ?? STATUS INDICATORS

```
?? Running  - Server is active with process ID
?? Stopped  - Server is not running
```

## ?? LEARNING PATH

```
Beginner ? Intermediate ? Advanced
   ?            ?              ?
   ?? Setup     ?? Add server  ?? Discord bot
   ?? Build     ?? Start/Stop  ?? Custom args
   ?? Run       ?? Monitor     ?? Batch files
                ?? Tray usage
```

## ?? GETTING HELP

```
Step 1: Check the log window (app shows errors there)
Step 2: Read SETUP_GUIDE.md troubleshooting section
Step 3: Read README.md for detailed usage
Step 4: Check ARCHITECTURE.md for technical details
Step 5: Verify all setup steps completed
```

## ? SUCCESS CHECKLIST

After setup, you should be able to:
```
? Application builds without errors
? Application runs and shows main window
? Can add a new server
? Can start the server
? See "Server started" in log
? Can stop the server
? Can minimize to system tray
? Can restore from system tray
? (Optional) Discord bot connects
? (Optional) Discord commands work
```

## ?? YOU'RE READY!

```
??????????????????????????????????????????
?  If you can check all items above,    ?
?  you're ready to manage your game     ?
?  servers like a pro!                   ?
?                                        ?
?  Happy Gaming! ??                      ?
??????????????????????????????????????????
```

---

**Print this page for quick reference while using Buttler!**
