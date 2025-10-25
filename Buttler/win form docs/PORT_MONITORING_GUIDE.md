# Port-Based Server Monitoring Guide

## Overview

Buttler now supports **port-based monitoring** in addition to process-based monitoring. This solves the critical issue of managing multiple game servers with identical process names (e.g., multiple Minecraft servers running java.exe/javaw.exe).

## The Problem: Process Name Collision

### Example Scenario:
```
Server 1: Minecraft SMP Hardmode
- Process: javaw.exe
- Port: 25565
- Status: Running

Server 2: Minecraft Hardcore Mode
- Process: javaw.exe
- Port: 25545
- Status: ???
```

**Traditional process monitoring sees both as "javaw.exe is running"** ?

With port monitoring, Buttler correctly identifies each server by its unique port! ?

## How Port Monitoring Works

### Three-Stage Connection Verification

When port monitoring is enabled, Buttler performs a comprehensive 3-stage check:

#### **Stage 1: Localhost Check** ??
- Checks if port is open on `127.0.0.1`
- **Purpose:** Verify server is actually running locally
- **Result:** Determines `IsRunning` status

#### **Stage 2: Public IP Check** ??
- Checks if port is accessible via your public IP
- **Purpose:** Verify port forwarding is configured correctly
- **Result:** Confirms external players can connect

#### **Stage 3: Domain Check** ??
- Checks if port is accessible via your domain name
- **Purpose:** Verify DNS is resolving correctly
- **Result:** Confirms domain-based connections work

### Status Display Example:
```
Localhost: ? | Public IP: ? | Domain: ?
```
This means:
- ? Server is running locally
- ? Port forwarding works
- ? Domain DNS not configured or not resolving

## Supported Game Servers

### 1. Minecraft (Java Edition)

**Auto-Detection:**
- Reads from: `server.properties`
- Default port: `25565`

**Configuration File:**
```properties
server-port=25565
```

**Setup in Buttler:**
1. Server Type: **Minecraft**
2. Working Directory: Your Minecraft server folder
3. Enable "Use Port-Based Monitoring"
4. Click "Auto-Detect" to read port from `server.properties`

### 2. 7 Days to Die

**Auto-Detection:**
- Reads from: `serverconfig.xml`
- Default port: `26900`

**Configuration File:**
```xml
<ServerSettings>
  <property name="ServerPort" value="26900"/>
</ServerSettings>
```

**Setup in Buttler:**
1. Server Type: **7 Days to Die**
2. Working Directory: Your 7DTD server folder
3. Enable "Use Port-Based Monitoring"
4. Click "Auto-Detect" to read port from `serverconfig.xml`

### 3. Other Games

For games not yet auto-supported:
1. Server Type: **Generic**
2. Manually enter the port number
3. Enable "Use Port-Based Monitoring"

## Step-by-Step Configuration

### Adding a New Server with Port Monitoring

1. **Click "Add" in Buttler**

2. **Basic Info:**
   - Server Name: `Minecraft SMP Hardmode`
   - Executable: Browse to `java.exe` or `start.bat`
   - Working Directory: `C:\Servers\Minecraft\SMP`

3. **Server Type:**
   - Select: `Minecraft` (auto-detected from executable name)

4. **Enable Port Monitoring:**
   - ? Check "Use Port-Based Monitoring"
   - This is automatically checked for Minecraft/Java servers

5. **Port Configuration:**
   - Click "Auto-Detect" button
   - Buttler reads port from `server.properties`
   - Or manually enter: `25565`

6. **Network Testing (Optional):**
   - Public IP: Leave empty for auto-detection, or enter manually
   - Domain: Enter your domain (e.g., `play.example.com`)

7. **Click OK**

### Managing Multiple Minecraft Servers

**Server 1 Configuration:**
```
Name: Minecraft SMP Hardmode
Port: 25565
Working Dir: C:\Servers\Minecraft\SMP
Process: javaw.exe
```

**Server 2 Configuration:**
```
Name: Minecraft Hardcore Mode
Port: 25545
Working Dir: C:\Servers\Minecraft\Hardcore
Process: javaw.exe
```

Both servers use `javaw.exe`, but Buttler monitors them independently by port! ?

## When to Use Port Monitoring vs Process Monitoring

### ? Use Port Monitoring When:
- Running multiple instances of the same game (e.g., multiple Minecraft servers)
- Server uses common process names (java.exe, node.exe, python.exe)
- You need to verify network connectivity
- You want to diagnose port forwarding issues

### ? Use Process Monitoring When:
- Running only one instance of the game
- Game server has a unique executable name
- Port is not accessible or configurable
- Simpler setup is preferred

## Auto-Detection Features

### Automatic Server Type Detection

When you browse for an executable, Buttler automatically detects:

| Executable Name | Detected Type | Auto Port Monitoring |
|----------------|---------------|---------------------|
| `java.exe`, `javaw.exe`, `minecraft` | Minecraft | ? Enabled |
| `7DaysToDie.exe`, `7dtd` | 7 Days to Die | ? Enabled |
| `valheim_server.exe` | Valheim | ? Disabled (unique process) |
| Other | Generic | ? Disabled |

### Automatic Port Detection

For supported server types, click **"Auto-Detect"** to read port from:

| Server Type | Config File | Format |
|------------|-------------|--------|
| Minecraft | `server.properties` | `server-port=25565` |
| 7 Days to Die | `serverconfig.xml` | `<property name="ServerPort" value="26900"/>` |

## Connection Status Monitoring

### Real-Time Status Updates

Every 5 seconds, Buttler checks:
1. **If port monitoring disabled:**
   - Process still running?

2. **If port monitoring enabled:**
   - Is port open on localhost?
   - (If configured) Is port accessible via public IP?
   - (If configured) Is port accessible via domain?

### Status Display

In the server list, you'll see:
```
Minecraft SMP Hardmode
C:\Servers\Minecraft\SMP\start.bat
Localhost: ? | Public IP: ? | Domain: ?
[Running] (green badge)
```

### Interpreting Connection Status

| Status | Meaning | Action |
|--------|---------|--------|
| `Localhost: ?` | Server is running | ? Good |
| `Public IP: ?` | Port forwarding works | ? Good |
| `Public IP: ?` | Port not forwarded | Configure router port forwarding |
| `Domain: ?` | DNS resolving correctly | ? Good |
| `Domain: ?` | DNS not configured | Check domain DNS settings |

## Troubleshooting

### Port Already in Use

**Error:** "Port 25565 is already in use. Cannot start server."

**Solution:**
1. Check if another server is using that port
2. Stop the conflicting server
3. Or change the port in the server's config file
4. Update the port in Buttler

### Port Not Detected

**Problem:** Auto-Detect doesn't find the port

**Solutions:**
1. Verify working directory is correct
2. Ensure config file exists (`server.properties` or `serverconfig.xml`)
3. Manually enter the port number

### Public IP Check Always Fails

**Problem:** `Public IP: ?` even though server is running

**Possible Causes:**
1. **Port forwarding not configured** ? Configure router
2. **Firewall blocking** ? Allow port in Windows Firewall
3. **ISP blocking** ? Some ISPs block common game ports
4. **Dynamic IP changed** ? Leave Public IP field empty for auto-detection

### Domain Check Always Fails

**Problem:** `Domain: ?` but server is accessible

**Possible Causes:**
1. **DNS not propagated yet** ? Wait up to 48 hours
2. **Wrong domain entered** ? Verify domain spelling
3. **DNS not pointing to your IP** ? Check DNS A record

## Advanced Configuration

### Custom Port Config Path

For games with non-standard config locations:

1. Server Type: **Generic**
2. Port Config Path: `config/server.cfg` (relative to working directory)
3. Buttler will attempt to find port using regex pattern

### Multiple Servers - Port Planning

Recommended port assignments:

| Server | Game | Port | Notes |
|--------|------|------|-------|
| SMP Survival | Minecraft | 25565 | Default |
| Creative | Minecraft | 25566 | +1 |
| Hardcore | Minecraft | 25567 | +2 |
| Modded | Minecraft | 25568 | +3 |

### Public IP Auto-Detection

If you leave the "Public IP" field empty, Buttler will:
1. Contact `api.ipify.org` to get your public IP
2. Cache the result for the session
3. Use it for public IP connectivity checks
4. Auto-fill the field when first detected

## Discord Integration with Port Monitoring

Discord commands now show connection status:

### `/status` Command Output:
```
?? Server Status: Minecraft SMP Hardmode
????????????????????
Status: ?? Running
Executable: C:\Servers\Minecraft\start.bat
Last Started: 1/15/2024 3:30 PM
Process ID: 12345
Connection: Localhost: ? | Public IP: ? | Domain: ?
```

## Benefits of Port Monitoring

### ? Advantages

1. **Unique Identification:** Each server monitored by its unique port
2. **Network Diagnosis:** 3-stage check identifies connectivity issues
3. **Multiple Instances:** Run multiple servers with same executable
4. **Auto-Configuration:** Reads ports from server config files
5. **Port Conflict Detection:** Prevents starting servers on busy ports

### ?? Limitations

1. **Requires Port:** Server must use a TCP port
2. **Config File Access:** Auto-detect needs readable config file
3. **Slightly Slower:** Port checks take ~1-2 seconds
4. **Network Dependent:** Public IP/Domain checks need internet

## Migration Guide

### Upgrading Existing Servers

If you have existing servers without port monitoring:

1. **Edit the server** (click ?? Edit)
2. **Enable port monitoring** checkbox
3. **Click "Auto-Detect"** or manually enter port
4. **Optionally** add Public IP and Domain
5. **Click OK**

Your server will now use port-based monitoring! ?

## Example Configurations

### Example 1: Single Minecraft Server
```
Name: My Minecraft Server
Executable: C:\Servers\Minecraft\start.bat
Working Directory: C:\Servers\Minecraft
Server Type: Minecraft
? Use Port-Based Monitoring
Port: 25565 (auto-detected)
Public IP: (auto-detected)
Domain: play.myserver.com
```

### Example 2: Multiple Minecraft Servers
```
Server 1:
  Name: Survival SMP
  Port: 25565
  Working Dir: C:\Servers\MC-Survival
  
Server 2:
  Name: Creative Build
  Port: 25566
  Working Dir: C:\Servers\MC-Creative
  
Server 3:
  Name: Hardcore Challenge
  Port: 25567
  Working Dir: C:\Servers\MC-Hardcore
```

### Example 3: 7 Days to Die
```
Name: 7DTD PvE Server
Executable: C:\Servers\7DTD\7DaysToDieServer.exe
Working Directory: C:\Servers\7DTD
Server Type: 7 Days to Die
? Use Port-Based Monitoring
Port: 26900 (auto-detected from serverconfig.xml)
Public IP: 203.0.113.42
Domain: 7dtd.myserver.com
```

## FAQ

**Q: Can I use both port and process monitoring?**
A: No, choose one. Port monitoring is recommended for servers with duplicate process names.

**Q: Does port monitoring work for all games?**
A: It works for any game server that uses a TCP port. Auto-detection currently supports Minecraft and 7 Days to Die.

**Q: Will my old servers still work?**
A: Yes! Process-based monitoring is still the default. Port monitoring is optional.

**Q: How often are ports checked?**
A: Localhost checks happen every 5 seconds. Public IP and Domain checks happen when the server starts and every status update.

**Q: What if my public IP changes?**
A: Leave the field empty. Buttler will auto-detect your current public IP each time.

**Q: Can I add custom game server types?**
A: Not yet, but you can use "Generic" type and manually configure everything.

---

**Port monitoring makes managing multiple game servers simple and reliable!** ???

For more help, see:
- [README_WPF.md](../README_WPF.md) - Main documentation
- [WPF_MIGRATION_COMPLETE.md](../win%20form%20docs/WPF_MIGRATION_COMPLETE.md) - Migration guide
