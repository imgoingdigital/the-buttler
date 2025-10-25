# Monitor-Only Mode & Per-Server Discord Notifications Guide

## ?? New Features Overview

Three powerful new features have been added to Buttler:

1. **Monitor-Only Mode** - Track server status without launching/stopping
2. **Per-Server Discord Notifications** - Choose which servers report to Discord
3. **Auto-Detect Public IP** - Automatically fetch your public IP address

---

## 1. Monitor-Only Mode ???

### What Is Monitor-Only Mode?

Monitor-Only mode allows Buttler to **track the status** of a server without actually **launching or stopping** it. This is perfect for:

- ? Servers managed by external tools (Docker, systemd, etc.)
- ? Servers with complex startup procedures
- ? Servers you want to observe but not control
- ? Testing and development environments

### How It Works

When Monitor-Only mode is enabled:
- ? **Buttler tracks** if the server is running (via port monitoring)
- ? **Connection status** is checked (localhost, public IP, domain)
- ? **Discord status commands** still work (`/status`)
- ? **Start/Stop buttons** are disabled in the UI
- ? **Launch commands** from Discord are blocked (`/start`, `/stop`)

### Visual Indicators

Servers in Monitor-Only mode display a **??? eye icon** next to their name:

```
??? My Production Server
C:\Servers\Production\server.exe
Localhost: ? | Public IP: ? | Domain: ?
[Running]
```

### Setting Up Monitor-Only Mode

#### When Adding a New Server:

1. **Click "Add"** in Buttler
2. Enter **Server Name** (e.g., "Docker Minecraft Server")
3. **Uncheck** ? Enable Launching
4. Configure **Port Monitoring**:
   - ? Check "Use Port-Based Monitoring"
   - Enter server port (e.g., 25565)
5. *Optional:* Leave Executable Path blank or point to a dummy file
6. **Click OK**

#### Converting Existing Server to Monitor-Only:

1. **Select the server** in the list
2. **Click ?? Edit**
3. **Uncheck** ? Enable Launching
4. Ensure **Port Monitoring is enabled**
5. **Click OK**

### Configuration Requirements

**Monitor-Only mode REQUIRES port-based monitoring** because:
- Without launching, Buttler can't track the process
- Port monitoring is the only way to detect if the server is running
- Connection status checks need a port to monitor

**Validation:**
```
? Valid: Monitor-Only + Port Monitoring
? Invalid: Monitor-Only + Process Monitoring
```

### Use Cases

#### Use Case 1: Docker-Managed Server

**Scenario:** Minecraft server running in Docker

```
Server Configuration:
  Name: Docker Minecraft SMP
  ? Enable Launching (unchecked)
  ? Use Port-Based Monitoring
  Port: 25565
  Public IP: 203.0.113.42
  Domain: play.myserver.com
```

**Result:**
- Buttler monitors the server via port 25565
- Shows running/stopped status in real-time
- Checks external connectivity
- You manage start/stop via Docker CLI
- Discord `/status` command still works

#### Use Case 2: Systemd Service

**Scenario:** 7 Days to Die server as Linux systemd service

```
Server Configuration:
  Name: Production 7DTD Server
  ? Enable Launching (unchecked)
  ? Use Port-Based Monitoring
  Port: 26900
  Public IP: (auto-detected)
```

**Management:**
```bash
# Start via systemd (not Buttler)
sudo systemctl start 7dtd-server

# Buttler automatically detects it's running
# Shows status in Discord via /status command
```

#### Use Case 3: Development Testing

**Scenario:** Testing a server configuration without auto-launching

```
Server Configuration:
  Name: Test Server Config
  ? Enable Launching (unchecked)
  ? Use Port-Based Monitoring
  Port: 25570
```

**Workflow:**
1. Manually start server with custom parameters
2. Buttler tracks when it comes online
3. Monitor connection status
4. Test changes without Buttler interfering

### Discord Integration with Monitor-Only

#### Commands Still Work:
- ? `/servers` - Lists monitor-only servers with ??? indicator
- ? `/status server:Name` - Shows full status including mode

#### Commands Blocked:
- ? `/start server:Name` - Returns error: "Server is in monitor-only mode"
- ? `/stop server:Name` - Returns error: "Server is in monitor-only mode"

#### Discord Status Display:

```
?? Server Status: Docker Minecraft Server
????????????????????
Status: ?? Running
Executable: N/A
Connection: Localhost: ? | Public IP: ? | Domain: ?
?? Mode: Monitor Only
?? Discord Notifications: Disabled
```

---

## 2. Per-Server Discord Notifications ??

### What Are Per-Server Notifications?

Instead of global Discord bot settings, you can now enable/disable Discord notifications **for each individual server**. This gives you fine-grained control over which servers send updates to Discord.

### How It Works

When Discord Notifications are enabled for a server:
- ? Status changes are reported to Discord (future feature)
- ? Start/stop events can trigger notifications (future feature)
- ? Special Discord indicators in command responses
- ? Server shows ?? icon in the UI

### Visual Indicators

Servers with Discord reporting enabled show a **?? bell icon**:

```
?? Public Minecraft Server
C:\Servers\Minecraft\start.bat
Localhost: ? | Public IP: ? | Domain: ?
[Running]
```

**Both indicators can appear together:**
```
??? ?? Monitored Docker Server
(Monitor-only + Discord notifications)
```

### Enabling Discord Notifications

#### For New Servers:

1. **Click "Add"** in Buttler
2. Configure server normally
3. **Check** ? Enable Discord Notifications for this server
4. **Click OK**

#### For Existing Servers:

1. **Select the server**
2. **Click ?? Edit**
3. **Check** ? Enable Discord Notifications for this server
4. **Click OK**

### Discord Command Responses

#### /servers Command with Notifications:

```
?? Registered Game Servers
????????????????????

**Public Minecraft Server** ??
?? Running
Last started: 1/15/2024 3:30 PM

**Private Test Server**
? Stopped

**Docker Server** ?? ??? (Monitor Only)
?? Running

?? = Discord reporting enabled
??? = Monitor-only mode
```

#### /start Command with Notifications:

**Without Discord Reporting:**
```
? Server 'Test Server' started successfully!
```

**With Discord Reporting:**
```
? Server 'Public Server' started successfully!
?? You will receive status updates for this server.
```

#### /status Command with Notifications:

```
?? Server Status: Public Server
????????????????????
Status: ?? Running
Connection: Localhost: ? | Public IP: ? | Domain: ?
?? Mode: Launch Enabled
?? Discord Notifications: Enabled
```

### Use Cases

#### Use Case 1: Production vs Development

**Production Server:**
```
Name: Production Minecraft
? Enable Discord Notifications
```
? Get notified of all status changes

**Development Server:**
```
Name: Dev Test Server
? Enable Discord Notifications
```
? No spam from frequent restarts

#### Use Case 2: Critical Servers Only

Enable notifications only for mission-critical servers:

```
? Main Game Server (notifications ON)
? Backup Server (notifications ON)
? Test Environment (notifications OFF)
? Experimental Server (notifications OFF)
```

#### Use Case 3: Team Coordination

Different team members responsible for different servers:

```
? Server A (notifications ON) ? Team Lead monitors
? Server B (notifications OFF) ? Individual manages privately
```

### Future Notification Features

**Planned enhancements:**
- [ ] Automatic Discord messages when server starts
- [ ] Automatic Discord messages when server stops
- [ ] Automatic Discord messages on crash detection
- [ ] Customizable notification channels per server
- [ ] @mention notifications for critical events
- [ ] Scheduled status reports

**Current Status:**
- ? UI checkboxes functional
- ? Settings saved per-server
- ? Discord commands show reporting status
- ?? Automatic notifications not yet implemented

---

## 3. Auto-Detect Public IP ??

### What Is Auto-Detect Public IP?

The **Auto-Detect Public IP** button automatically fetches your current public (external) IP address, eliminating the need to look it up manually.

### How It Works

When you click **"Auto-Detect"**:

1. Buttler contacts multiple IP detection services:
   - `api.ipify.org`
   - `icanhazip.com`
   - `ifconfig.me/ip`

2. Tries each service until one responds successfully

3. Validates the returned IP address

4. Auto-fills the Public IP field

5. Caches the result for the session

### Using Auto-Detect Public IP

#### In Add/Edit Server Dialog:

1. **Enable Port Monitoring** (reveals network testing section)
2. In the **Public IP field**, click **"Auto-Detect"** button
3. Wait ~1-3 seconds
4. Your public IP appears: `203.0.113.42`
5. **Success message** confirms detection

#### Visual Feedback:

```
Before:
  Public IP: [___________] [Auto-Detect]

During:
  Public IP: [___________] [Detecting...]

After:
  Public IP: [203.0.113.42] [Auto-Detect]
```

### Benefits

#### No Manual Lookup Required

**Before:**
1. Open browser
2. Go to whatismyip.com
3. Copy IP address
4. Paste into Buttler

**After:**
1. Click "Auto-Detect"
2. Done! ?

#### Handles Dynamic IPs

If your ISP changes your IP:
1. Edit the server
2. Click "Auto-Detect" again
3. New IP auto-populated
4. Click OK to save

#### Multiple Service Fallback

If one service is down, Buttler tries others automatically:
```
1. Try api.ipify.org ? Success ?
   OR
1. Try api.ipify.org ? Failed ?
2. Try icanhazip.com ? Success ?
   OR
1. Try api.ipify.org ? Failed ?
2. Try icanhazip.com ? Failed ?
3. Try ifconfig.me/ip ? Success ?
```

### When to Use Auto-Detect

#### ? Use Auto-Detect When:
- Setting up a new server
- Your public IP changed (dynamic IP)
- You want to test external connectivity
- You don't know your public IP

#### ?? Manual Entry When:
- You have a static IP you already know
- You're behind a proxy/VPN
- You want to test a specific IP
- Corporate network with complex routing

### Troubleshooting

#### "Could not detect public IP"

**Possible Causes:**
1. **No internet connection** ? Check connectivity
2. **Firewall blocking** ? Allow Buttler through firewall
3. **All services down** ? Rare, try manual entry
4. **Proxy/VPN issues** ? May need manual configuration

**Solution:**
- Check internet connection
- Manually enter IP from whatismyip.com
- Try again later

#### Wrong IP Detected

**Possible Causes:**
1. **Behind proxy/VPN** ? Detects VPN IP, not your real IP
2. **Corporate network** ? Detects gateway IP
3. **NAT issues** ? Complex network setup

**Solution:**
- Manually enter your actual public IP
- Check with network administrator
- Use domain name instead of IP

### Technical Details

**Services Used:**
```csharp
var services = new[]
{
    "https://api.ipify.org",      // Primary
    "https://icanhazip.com",       // Fallback 1
    "https://ifconfig.me/ip"       // Fallback 2
};
```

**Timeout:** 5 seconds per service

**Caching:** Public IP cached for the session (until app restart)

**Validation:** Ensures returned value is a valid IP address format

---

## Combined Usage Examples

### Example 1: Docker Server with Discord Notifications

**Perfect for production environments:**

```
Server Configuration:
  Name: Production Minecraft SMP
  ? Enable Launching (monitor-only)
  ? Enable Discord Notifications
  ? Use Port-Based Monitoring
  Port: 25565
  Public IP: (click Auto-Detect) ? 203.0.113.42
  Domain: play.myserver.com

Result:
  ??? ?? Production Minecraft SMP
  Localhost: ? | Public IP: ? | Domain: ?
  [Running]
```

**Benefits:**
- ? Monitor server managed by Docker
- ? Track external connectivity
- ? Get Discord notifications for status
- ? No manual IP lookup needed

### Example 2: Multi-Instance Setup with Selective Notifications

**Multiple Minecraft servers, only notify about main one:**

```
Server 1 (Main):
  Name: Main SMP Server
  ? Enable Launching
  ? Enable Discord Notifications
  Port: 25565

Server 2 (Creative):
  Name: Creative Server
  ? Enable Launching
  ? Enable Discord Notifications
  Port: 25566

Server 3 (Test):
  Name: Test Server
  ? Enable Launching (monitor-only)
  ? Enable Discord Notifications
  Port: 25567
```

**Result:**
- Main server sends Discord updates
- Creative server is quiet
- Test server is just monitored

### Example 3: Development Workflow

**For developers testing server changes:**

```
Server Configuration:
  Name: Dev Test Server
  ? Enable Launching (monitor-only)
  ? Enable Discord Notifications
  ? Use Port-Based Monitoring
  Port: 25570
  Public IP: (auto-detected)

Workflow:
1. Start server manually with debug flags
2. Buttler detects it's running
3. Test external connectivity
4. Check connection status in UI
5. No Discord spam during testing
```

---

## UI Reference

### Server List Indicators

```
Icon | Meaning
-----|------------------
???   | Monitor-only mode
??   | Discord notifications enabled
??   | Server running
?   | Server stopped
```

### Add/Edit Server Dialog

**New Sections:**

1. **Server Mode:**
   - ? Enable Launching
   - "uncheck for monitor-only mode"

2. **Discord Reporting:**
   - ? Enable Discord Notifications for this server
   - "status changes reported to Discord"

3. **Network Testing:**
   - Public IP: [...] [Auto-Detect]
   - "automatically fetch public IP"

### Discord Command Indicators

```
/servers output:
  **Server Name** ?? ???
  Indicators show per-server settings
```

---

## Configuration File

**servers.json now includes:**

```json
{
  "Id": "guid",
  "Name": "My Server",
  "EnableLaunching": true,           ? New
  "EnableDiscordReporting": false,   ? New
  "UsePortMonitoring": true,
  "ServerPort": 25565,
  "PublicIp": "203.0.113.42",       ? Auto-detected
  "DomainName": "play.example.com"
}
```

---

## FAQ

**Q: Can I use monitor-only mode without port monitoring?**
A: No. Monitor-only requires port monitoring because Buttler needs a way to detect if the server is running.

**Q: What happens if I try to start a monitor-only server?**
A: The Start button is disabled in the UI, and Discord commands return an error message.

**Q: Do Discord notifications work immediately?**
A: The checkbox saves your preference, but automatic notifications are a planned future feature. Commands currently show the notification status.

**Q: Why does auto-detect public IP sometimes fail?**
A: Usually due to internet connectivity issues or firewall blocking. All three services would need to fail simultaneously.

**Q: Can I have some servers with launching enabled and others monitor-only?**
A: Yes! Each server is configured independently.

**Q: Will monitor-only servers appear in Discord commands?**
A: Yes, they appear with a ??? indicator and limited control options.

---

## Troubleshooting

### Monitor-Only Not Working

**Problem:** Server shows as stopped when it's actually running

**Solutions:**
1. Verify port monitoring is enabled
2. Check port number is correct
3. Ensure server is actually listening on that port
4. Try manual port check: `netstat -ano | findstr :25565`

### Start Button Disabled

**Problem:** Can't start the server

**Possible Causes:**
1. ? Enable Launching is unchecked ? Enable it or use external management
2. Server already running ? Check status
3. Monitor-only mode ? Intentional, start server externally

### Discord Commands Not Working for Monitor-Only

**Expected Behavior:**
- `/status` works ?
- `/start` blocked ?
- `/stop` blocked ?

This is intentional - monitor-only servers can't be controlled remotely.

### Public IP Auto-Detect Fails

**Solutions:**
1. Check internet connection
2. Try manual entry
3. Wait a moment and try again
4. Check firewall isn't blocking HTTPS requests

---

## Best Practices

### ? Do:
- Use monitor-only for servers managed by other tools
- Enable Discord notifications for production servers
- Use auto-detect IP when setting up new servers
- Test connection status after configuration
- Document which servers are monitor-only

### ? Don't:
- Enable Discord notifications for all servers (spam)
- Use monitor-only without port monitoring
- Ignore connection status warnings
- Forget to update public IP when it changes

---

**These features give you powerful, flexible control over your server management! ??**

For more information:
- [PORT_MONITORING_GUIDE.md](PORT_MONITORING_GUIDE.md) - Port monitoring details
- [README_WPF.md](../README_WPF.md) - Main application guide
