# Discord Bot Commands Reference

## Available Slash Commands

Once your Discord bot is enabled and connected, you can use these commands from any channel in your Discord server:

### `/servers` - List All Servers
Shows all registered game servers and their current status.

**Usage:**
```
/servers
```

**Example Response:**
```
?? Registered Game Servers
?????????????????????
Minecraft Server
?? Running
Last started: 1/15/2024 3:30 PM

Valheim Server
?? Stopped

ARK Server
?? Running
Last started: 1/15/2024 2:15 PM
```

---

### `/start` - Start a Server
Starts a stopped game server.

**Usage:**
```
/start server:<server-name>
```

**Examples:**
```
/start server:Minecraft Server
/start server:Valheim Server
/start server:ARK Server
```

**Success Response:**
```
? Server 'Minecraft Server' started successfully!
```

**Error Response:**
```
? Failed to start server 'Minecraft Server': Server is already running
```

---

### `/stop` - Stop a Server
Stops a running game server.

**Usage:**
```
/stop server:<server-name>
```

**Examples:**
```
/stop server:Minecraft Server
/stop server:Valheim Server
/stop server:ARK Server
```

**Success Response:**
```
? Server 'Minecraft Server' stopped successfully!
```

**Error Response:**
```
? Failed to stop server 'Minecraft Server': Server is not running
```

---

### `/status` - Check Server Status
Displays detailed status information for a specific server.

**Usage:**
```
/status server:<server-name>
```

**Examples:**
```
/status server:Minecraft Server
/status server:Valheim Server
```

**Example Response:**
```
?? Server Status: Minecraft Server
?????????????????????
Status: ?? Running
Executable: C:\Servers\Minecraft\start.bat
Last Started: 1/15/2024 3:30 PM
Process ID: 12345
```

---

## Bot Setup Checklist

Before using commands, make sure:

? Bot is created in Discord Developer Portal
? Bot token is entered in the application
? "Enable Discord Bot" checkbox is checked
? Bot is invited to your Discord server with proper permissions:
   - Send Messages
   - Use Slash Commands
? Application shows "Discord bot enabled" in the log

---

## Tips & Best Practices

### Server Names
- Use the exact server name as shown in the application
- Server names are case-insensitive
- Example: "minecraft server", "Minecraft Server", and "MINECRAFT SERVER" all work

### Permissions
- Only users with proper Discord permissions can use bot commands
- Consider creating a dedicated channel for server management
- Use Discord's role permissions to restrict who can start/stop servers

### Command Cooldowns
- Commands execute immediately
- No built-in cooldown, but consider implementing one for production
- Starting a server may take a few seconds depending on the game

### Monitoring
- All Discord commands are logged in the application
- Check the application log window for command activity
- Monitor server status directly in Discord

---

## Example Workflow

**Starting Your Game Night:**

1. Check what's available:
   ```
   /servers
   ```

2. Start your main server:
   ```
   /start server:Minecraft Server
   ```

3. Verify it's running:
   ```
   /status server:Minecraft Server
   ```

4. Start additional servers as needed:
   ```
   /start server:Valheim Server
   ```

**Ending Your Game Night:**

1. Stop all running servers:
   ```
   /stop server:Minecraft Server
   /stop server:Valheim Server
   ```

2. Verify everything is stopped:
   ```
   /servers
   ```

---

## Troubleshooting Commands

### "Interaction Failed"
- Bot may have disconnected
- Check if "Enable Discord Bot" is still checked
- Verify bot token is correct
- Check application log for Discord errors

### "Unknown Command"
- Commands may not be registered yet
- Wait 1-2 minutes after enabling bot
- Try using commands again
- Restart the application if needed

### "Server Not Found"
- Check server name spelling
- Use `/servers` to see exact names
- Server names must match exactly (case-insensitive)

### Command Doesn't Appear
- Guild ID may be incorrect or missing
- Bot may need "applications.commands" scope
- Try re-inviting the bot with updated permissions
- Check bot permissions in Discord server settings

---

## Advanced: Guild vs Global Commands

### Guild Commands (Recommended)
- Register instantly (1-2 seconds)
- Specific to your Discord server
- Requires Guild ID configuration
- Use when: Managing your own servers

**Setup:**
- Enter your Guild/Server ID in the application
- Enable Discord bot
- Commands appear immediately

### Global Commands
- Register slowly (up to 1 hour)
- Available in all servers bot is in
- No Guild ID needed
- Use when: Bot is public/multi-server

**Setup:**
- Leave Guild ID empty
- Enable Discord bot
- Wait up to 1 hour for commands to appear

---

## Security Notes

?? **Protect Your Bot Token**
- Never share your bot token
- Don't commit it to version control
- Regenerate if accidentally exposed

?? **Discord Permissions**
- Limit bot commands to trusted users
- Use Discord roles and permissions
- Consider a dedicated admin channel

?? **Server Access**
- Bot commands execute with application's user permissions
- Ensure proper file system security
- Don't run as Administrator unnecessarily

---

## Sample Discord Server Setup

**Recommended Channel Structure:**

```
?? Server Management
  ?? ?? bot-commands
     (Use bot commands here)
  ?? ?? server-status
     (Pin status messages here)
  ?? ?? server-logs
     (Forward logs here - future feature)
```

**Recommended Roles:**

```
?? Server Admin
   - Can start/stop any server
   - All bot commands

?? Game Master
   - Can start/stop assigned servers
   - View status commands

?? Players
   - Can view server status
   - Cannot start/stop
```

---

## Future Command Ideas

Potential future enhancements:

- `/restart <server>` - Restart a server
- `/schedule <server> <time>` - Schedule server start
- `/backup <server>` - Trigger backup
- `/console <server> <command>` - Send console command
- `/stats <server>` - View performance stats
- `/players <server>` - List connected players

---

**Happy Gaming! ??**

For more information, see:
- README.md - Full application documentation
- SETUP_GUIDE.md - Installation and setup
- PROJECT_SUMMARY.md - Project overview
