# Discord Dedicated Status Channel - Implementation Guide

## ?? New Feature: Dedicated Status Channel

### What Was Implemented

A **persistent, auto-updating status system** where each game server has its own message in a dedicated Discord channel. Status messages update automatically at configured intervals and respond to server events.

---

## ?? Key Features

### 1. **Persistent Per-Server Messages**
- Each server gets ONE persistent message in the status channel
- Message updates in-place when status changes
- No message spam - same message is edited repeatedly

### 2. **Automatic Updates on Server Events**
- ? **Server starts** ? Create new status message
- ? **Server stops** ? Update message to show stopped
- ? **Auto-refresh every N minutes** (default: 5)
- ? **Only updates if server is running OR was previously running**

### 3. **Smart Message Management**
- Old messages are **discarded** when server restarts
- New message created each time server launches
- Keeps latest status at bottom of channel (most recent)

### 4. **Discord Command Integration**
- `/status` (no args) ? Shows all servers with Discord reporting
- `/status <servername>` ? Shows specific server in command channel
  - If used in **status channel** ? Creates NEW message and discards old one
  - If used in **other channels** ? Just sends status there

---

## ?? How It Works

### Message Lifecycle

```
Server Starts (via UI or Discord)
    ?
OnServerStarted event fires
    ?
CreateNewStatusMessageAsync()
    ?
New message posted in status channel
    ?
StatusMessageId stored in GameServer
    ?
Timer runs every 5 minutes
    ?
UpdateServerStatusAsync()
    ?
Message edited with latest info
    ?
Server Stops
    ?
OnServerStopped event fires
    ?
Message updated to show "Stopped"
    ?
Timer continues but doesn't update stopped servers
(unless they were previously running)
```

### Command Flow: `/status`

**Without server name:**
```
User: /status
    ?
Bot sends status for ALL servers with Discord reporting
    ?
Creates temporary messages in command channel
    ?
No effect on main status channel
```

**With server name (in status channel):**
```
User: /status Minecraft SMP
    ?
Bot creates NEW message in status channel
    ?
Server.StatusMessageId updated to new message
    ?
Old message is now orphaned (ignored)
    ?
Keeps latest status at bottom
```

**With server name (in other channel):**
```
User: /status Minecraft SMP
    ?
Bot sends status to that channel
    ?
No effect on main status channel message
```

---

## ?? Configuration

### Setup Status Channel

1. **Create a dedicated Discord channel** (e.g., `#server-status`)
2. **Get the channel ID:**
   - Enable Developer Mode (User Settings ? Advanced ? Developer Mode)
   - Right-click the channel ? Copy ID
3. **In Buttler:**
   - Enter Bot Token
   - Enter Guild ID (optional)
   - **Enter Status Channel ID** (required for status messages)
   - Check "Enable Discord Bot"

### Visual Reference

```
???????????????????????????????????????
? Discord Bot                         ?
? ? Enable Discord Bot                ?
?                                     ?
? Bot Token:                          ?
? [YOUR_BOT_TOKEN_HERE________]       ?
?                                     ?
? Guild ID (Optional):                ?
? [123456789012345678_________]       ?
?                                     ?
? Status Channel ID:                  ?
? [987654321098765432_________] ? NEW!?
? ?? Server status messages will be   ?
?    posted and updated in this       ?
?    channel                          ?
???????????????????????????????????????
```

### Per-Server Discord Reporting

**Enable for each server:**
```
Add/Edit Server Dialog:
  ? Enable Discord Notifications for this server
```

Only servers with this enabled will post to the status channel.

---

## ?? Status Message Format

### Running Server Example

```markdown
?? Minecraft SMP Server

Status: ?? Running
Password: `MyPass123`
Port: 25565

Connectivity:
?? Localhost: ? Online
?? Public IP (203.0.113.42): ? Accessible
?? Domain (play.myserver.com): ? Accessible

How to Connect:
?? `play.myserver.com:25565`

Last Started: 1/15/2024 3:30 PM

Last Updated: 3:35:42 PM
Refreshes every 5 minute(s)
```

### Stopped Server Example

```markdown
?? Minecraft SMP Server

Status: ? Stopped

Last Started: 1/15/2024 3:30 PM

Last Updated: 3:40:00 PM
Refreshes every 5 minute(s)
```

### Server with Port Issues

```markdown
?? Production Server
?? Orange Color (Warning)

Status: ?? Running
Port: 25565

Connectivity:
?? Localhost: ? Online
?? Public IP (203.0.113.42): ?? Not Accessible
?  ?? Port forwarding may not be configured
?? Domain: ? Not Accessible

Last Updated: 3:35:00 PM
```

---

## ?? Usage Examples

### Example 1: Server Starts

**Action:** Click "Start Server" in Buttler UI

**Result in Status Channel:**
```
[NEW MESSAGE appears at bottom]

?? Minecraft SMP Server

Status: ?? Running
Port: 25565
Connectivity: ? All systems operational

Last Updated: 3:30:00 PM
Refreshes every 5 minute(s)
```

**5 minutes later:** Message edits in-place with new timestamp

```
Last Updated: 3:35:00 PM  ? Updated!
```

---

### Example 2: Server Stops

**Action:** Click "Stop Server"

**Result:** Same message updates

```
?? Minecraft SMP Server

Status: ? Stopped  ? Changed!

Last Started: 1/15/2024 3:30 PM

Last Updated: 3:40:00 PM  ? Updated!
```

**Timer behavior:** Message no longer updates (server is stopped and was already shown as stopped)

---

### Example 3: Server Restarts

**Action:** Stop server, then start again

**Result:**
```
[OLD MESSAGE remains showing "Stopped"]

[NEW MESSAGE appears at bottom]

?? Minecraft SMP Server

Status: ?? Running
Port: 25565

Last Started: 1/15/2024 4:00 PM  ? New start time!
Last Updated: 4:00:00 PM
```

Old message is **orphaned** (no longer tracked), new message takes over.

---

### Example 4: Using `/status` in Status Channel

**User types:**
```
/status Minecraft SMP
```

**Result:**
```
[OLD MESSAGE remains but is now orphaned]

[NEW MESSAGE appears at bottom]

?? Minecraft SMP Server
[...full status...]
```

This brings the server status to the front!

---

### Example 5: Using `/status` Without Server Name

**User types:**
```
/status
```

**Result:** Bot sends status for ALL servers with Discord reporting enabled

```
[Message 1]
?? Minecraft SMP Server
Status: ?? Running
[...]

[Message 2]
?? Creative Server
Status: ? Stopped
[...]

[Message 3]
?? Hardcore Server
Status: ?? Running
[...]
```

These are temporary messages and don't affect main status messages.

---

## ?? Technical Details

### New Properties in GameServer

```csharp
public ulong? StatusMessageId { get; set; }     // Discord message ID
public ulong? StatusChannelId { get; set; }     // Discord channel ID
```

These are saved to `servers.json` and persist across restarts.

### Timer Logic

```csharp
// Runs every N minutes
foreach (var server in servers with Discord reporting)
{
    // Only update if:
    bool shouldUpdate = server.IsRunning;
    
    // OR if server is stopped but we have a message (to show it stopped)
    if (!server.IsRunning && server.StatusMessageId != null)
    {
        shouldUpdate = true;
    }
    
    if (shouldUpdate)
    {
        await UpdateServerStatusAsync(server);
    }
}
```

**Key insight:** Stopped servers only update **once** to show they stopped, then stop updating.

### Event Subscription

```csharp
_serverManager.ServerStarted += OnServerStarted;
_serverManager.ServerStopped += OnServerStopped;
```

Status messages are **automatically** created/updated when these events fire.

---

## ??? Error Handling

### Message Not Found
```csharp
if (message == null)
{
    // Message was deleted, create new one
    await CreateNewStatusMessageAsync(server);
}
```

### Channel Not Found
```csharp
if (channel == null)
{
    // Channel deleted/inaccessible, create new message
    await CreateNewStatusMessageAsync(server);
}
```

### Update Fails
```csharp
catch
{
    // Any error: create fresh message
    await CreateNewStatusMessageAsync(server);
}
```

**Resilient design:** If anything goes wrong, just create a new message.

---

## ?? Optimization

### Rate Limit Protection

```csharp
await Task.Delay(500); // 500ms delay between updates
```

Prevents hitting Discord's rate limits when updating multiple servers.

### Conditional Updates

```csharp
// Don't update stopped servers every interval
if (!server.IsRunning && !wasRunning)
{
    return; // Skip update
}
```

Saves API calls for servers that remain stopped.

### Message Reuse

```csharp
// Edit existing message instead of creating new
await message.ModifyAsync(msg => msg.Embed = embed);
```

More efficient than deleting and recreating.

---

## ?? Troubleshooting

### Status Messages Not Appearing

**Problem:** Server starts but no message in status channel

**Checklist:**
1. ? Discord bot is enabled
2. ? Status Channel ID is configured
3. ? Server has "Enable Discord Notifications" checked
4. ? Bot has permissions in that channel (`Send Messages`, `Embed Links`)
5. ? Channel ID is correct (copy from Discord with Developer Mode)

**Solution:** Check logs for error messages

---

### "Server Stopped Unexpectedly" Still Appearing

**Problem:** Using batch files with process monitoring

**Solution:**
1. Enable **Port-Based Monitoring** for the server
2. Set correct port number
3. Use Auto-Detect for Minecraft/7DTD
4. Status will be based on port, not process

**Why:** Batch files launch the server then exit, but port stays open.

---

### Old Messages Keep Accumulating

**Expected Behavior:** This is by design!

**Explanation:**
- Each server **restart** creates a NEW message
- Old messages are **not deleted** (for history)
- Only the LATEST message per server is tracked and updated

**Manual Cleanup:** You can delete old messages manually in Discord

**Future Enhancement:** Option to auto-delete old messages when creating new ones

---

### Messages Update Too Frequently/Slowly

**Problem:** Want different update interval

**Solution:** Change refresh interval

```csharp
_discordBot.StatusUpdateIntervalMinutes = 10; // 10 minutes
```

**Default:** 5 minutes

---

### Status Shows Wrong Information

**Problem:** Port shows accessible but can't connect

**Possible Causes:**
1. **Firewall:** Windows Firewall blocking despite port being open
2. **ISP Filtering:** Some ISPs filter game ports
3. **Router Config:** Port forwarding partially working
4. **Cache:** Old status cached, wait for next update

**Solution:**
- Manually check port with online port checker
- Verify firewall rules
- Check router port forwarding
- Wait for next auto-update (5 minutes)

---

## ?? Best Practices

### ? Do:
- Use a dedicated `#server-status` channel
- Enable Discord reporting only for servers you want public
- Set appropriate refresh interval (5-10 minutes)
- Use port monitoring for accurate status
- Configure public IP and domain for full diagnostics

### ? Don't:
- Use high-traffic channels as status channel (spam)
- Enable Discord reporting for test servers
- Set refresh interval too low (< 2 minutes, rate limits)
- Share passwords in public Discord servers
- Forget to configure status channel ID

---

## ?? Advanced Usage

### Multiple Status Channels

**Current:** One status channel for all servers

**Future Enhancement:** Per-server status channels

**Workaround:** Use Discord categories and permissions to organize

---

### Status Notifications

**Current:** Passive status updates

**Planned:** Active notifications for events:
- [ ] Server starts ? @mention notification
- [ ] Server stops ? @mention notification
- [ ] Server crashes ? Alert with @everyone
- [ ] Port forwarding fails ? Warning notification

---

### Custom Refresh Intervals Per Server

**Current:** Global refresh interval

**Planned:** Per-server intervals:
```csharp
server.RefreshIntervalMinutes = 10; // Override global
```

---

## ?? Comparison: Old vs New System

### Old System (Command-Based)
```
User: /start Minecraft SMP
Bot: ? Server started!

[5 minutes later...]
User: /status Minecraft SMP
Bot: Server is running

[No automatic updates]
```

### New System (Channel-Based)
```
User: /start Minecraft SMP
Bot: ? Server starting...

[Status Channel]
?? Minecraft SMP Server
Status: ?? Running
Last Updated: 3:30 PM

[5 minutes later - automatic update]
Last Updated: 3:35 PM

[10 minutes later - automatic update]
Last Updated: 3:40 PM

[User can see status anytime by checking channel]
```

---

## ? Testing Checklist

### Basic Functionality:
- [ ] Configure status channel ID
- [ ] Enable Discord bot
- [ ] Enable Discord reporting for a server
- [ ] Start server via UI
- [ ] Verify message appears in status channel
- [ ] Wait 5 minutes, verify message updates
- [ ] Stop server
- [ ] Verify message shows "Stopped"
- [ ] Restart server
- [ ] Verify NEW message appears

### Command Testing:
- [ ] `/status` with no args shows all servers
- [ ] `/status <name>` in status channel creates new message
- [ ] `/status <name>` in other channel doesn't affect main status
- [ ] Start server via `/start` command
- [ ] Verify status message auto-creates

### Error Handling:
- [ ] Delete status message manually
- [ ] Verify new message created on next update
- [ ] Remove bot from channel
- [ ] Add back and reconfigure
- [ ] Change channel ID mid-operation

---

## ?? Summary

**Dedicated status channel system is fully implemented!**

### Key Benefits:
1. ? **No spam** - One message per server, edited in-place
2. ? **Always current** - Auto-updates every 5 minutes
3. ? **Event-driven** - Instant updates on start/stop
4. ? **Smart management** - New message on restart keeps latest at bottom
5. ? **Full diagnostics** - Shows localhost, public IP, domain status
6. ? **Resilient** - Auto-recovers from errors

### Configuration:
```
1. Set Status Channel ID in Buttler
2. Enable Discord reporting per server
3. Start servers and watch status appear!
```

**Enjoy your professional Discord status channel!** ???

---

## ?? Related Documentation
- `DISCORD_AUTO_UPDATE_IMPLEMENTATION.md` - Original auto-update implementation
- `MONITOR_ONLY_AND_DISCORD_GUIDE.md` - Monitor-only mode and per-server reporting
- `PORT_MONITORING_GUIDE.md` - Port monitoring setup
