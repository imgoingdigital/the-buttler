using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Buttler.Models;
using Discord;
using Discord.WebSocket;
using System.Text.RegularExpressions;

namespace Buttler.Services
{
    /// <summary>
    /// Manages Discord status messages in a dedicated channel with persistent per-server messages
    /// </summary>
    public class DiscordStatusUpdateService
    {
        private readonly DiscordSocketClient _client;
        private readonly GameServerManager _serverManager;
        private readonly Timer _refreshTimer;
        private int _refreshIntervalMinutes;
        private ulong? _statusChannelId;
        private readonly HashSet<string> _pendingMessages = new HashSet<string>(); // Track pending message creation
        private DiscordBotConfig? _config; // Store config for custom indicators

        public event EventHandler<string>? LogMessage;

        public int RefreshIntervalMinutes
        {
            get => _refreshIntervalMinutes;
            set
            {
                _refreshIntervalMinutes = value;
                UpdateTimerInterval();
            }
        }

        public ulong? StatusChannelId
        {
            get => _statusChannelId;
            set { _statusChannelId = value; }
        }

        public DiscordStatusUpdateService(DiscordSocketClient client, GameServerManager serverManager)
        {
            _client = client;
            _serverManager = serverManager;
            _refreshIntervalMinutes = 5; // Default 5 minutes

            // Load config for custom indicators
            try
            {
                var configService = new DiscordConfigService();
                _config = configService.LoadConfig();
            }
            catch
            {
                _config = new DiscordBotConfig(); // Use defaults
            }

            // Subscribe to server events
            _serverManager.ServerStarted += OnServerStarted;
            _serverManager.ServerStopped += OnServerStopped;

            // Initialize timer
            _refreshTimer = new Timer(
                RefreshAllStatusMessages,
                null,
                TimeSpan.FromMinutes(_refreshIntervalMinutes),
                TimeSpan.FromMinutes(_refreshIntervalMinutes)
            );
        }

        /// <summary>
        /// Create or update status message for a server when it starts
        /// </summary>
        private async void OnServerStarted(object? sender, GameServer server)
        {
            // Log every server start for debugging
            Log($"Server started event received for '{server.Name}'");
            
            if (!server.EnableDiscordReporting)
            {
                Log($"Skipping status message for '{server.Name}': Discord reporting is disabled");
                return;
            }
            
            if (_statusChannelId == null)
            {
                Log($"Skipping status message for '{server.Name}': Status channel ID not configured");
                return;
            }

            // Check if Discord client is ready
            if (_client.ConnectionState != Discord.ConnectionState.Connected)
            {
                Log($"Skipping status message for '{server.Name}': Discord client not connected (State: {_client.ConnectionState})");
                return;
            }

            // Check if we're already creating a message for this server
            var pendingKey = $"{server.Id}_start";
            lock (_pendingMessages)
            {
                if (_pendingMessages.Contains(pendingKey))
                {
                    Log($"Skipping duplicate status message creation for '{server.Name}'");
                    return;
                }
                _pendingMessages.Add(pendingKey);
            }

            try
            {
                // Wait for server to fully initialize
                await Task.Delay(3000);
                
                await CreateNewStatusMessageAsync(server);
                
                // Save the server with the new message ID
                _serverManager.SaveServers();
                
                Log($"? Created new status message for '{server.Name}'");
            }
            catch (Exception ex)
            {
                Log($"? Error creating status message for '{server.Name}': {ex.Message}");
            }
            finally
            {
                // Remove from pending after completion or error
                lock (_pendingMessages)
                {
                    _pendingMessages.Remove(pendingKey);
                }
            }
        }

        /// <summary>
        /// Update status message when server stops
        /// </summary>
        private async void OnServerStopped(object? sender, GameServer server)
        {
            if (!server.EnableDiscordReporting || _statusChannelId == null)
                return;

            try
            {
                await UpdateServerStatusAsync(server);
                Log($"Updated status message for '{server.Name}' (stopped)");
            }
            catch (Exception ex)
            {
                Log($"Error updating status message for '{server.Name}': {ex.Message}");
            }
        }

        /// <summary>
        /// Create a new status message for a server
        /// </summary>
        public async Task CreateNewStatusMessageAsync(GameServer server)
        {
            if (_statusChannelId == null)
            {
                throw new InvalidOperationException("Status channel not configured");
            }

            var channel = _client.GetChannel(_statusChannelId.Value) as IMessageChannel;
            if (channel == null)
            {
                throw new InvalidOperationException($"Status channel {_statusChannelId.Value} not found or not accessible");
            }

            // Track pending message creation
            var pendingKey = $"{server.Id}-{_statusChannelId.Value}";
            if (_pendingMessages.Contains(pendingKey))
            {
                Log($"Skipping duplicate message creation for '{server.Name}'");
                return;
            }
            _pendingMessages.Add(pendingKey);

            try
            {
                var embed = await BuildStatusEmbedAsync(server);
                var message = await channel.SendMessageAsync(embed: embed);

                // Store message ID and channel ID
                server.StatusMessageId = message.Id;
                server.StatusChannelId = _statusChannelId.Value;
                
                Log($"Status message created: ID={message.Id}, Channel={_statusChannelId.Value}");
            }
            finally
            {
                _pendingMessages.Remove(pendingKey);
            }
        }

        /// <summary>
        /// Update existing status message or create new one
        /// </summary>
        public async Task UpdateServerStatusAsync(GameServer server)
        {
            if (!server.EnableDiscordReporting)
                return;

            // If no message exists or different channel, create new
            if (server.StatusMessageId == null || 
                server.StatusChannelId != _statusChannelId || 
                _statusChannelId == null)
            {
                if (_statusChannelId != null)
                {
                    await CreateNewStatusMessageAsync(server);
                }
                return;
            }

            try
            {
                var channel = _client.GetChannel(server.StatusChannelId.Value) as IMessageChannel;
                if (channel == null)
                {
                    // Channel no longer exists, create new message
                    await CreateNewStatusMessageAsync(server);
                    return;
                }

                var message = await channel.GetMessageAsync(server.StatusMessageId.Value) as IUserMessage;
                if (message == null)
                {
                    // Message deleted, create new
                    await CreateNewStatusMessageAsync(server);
                    return;
                }

                var embed = await BuildStatusEmbedAsync(server);
                await message.ModifyAsync(msg => msg.Embed = embed);
            }
            catch
            {
                // If update fails, create new message
                await CreateNewStatusMessageAsync(server);
            }
        }

        /// <summary>
        /// Force refresh of a specific server's status message (for /status command)
        /// </summary>
        public async Task RefreshServerStatusAsync(GameServer server, bool createNew = false)
        {
            if (!server.EnableDiscordReporting || _statusChannelId == null)
                return;

            if (createNew)
            {
                await CreateNewStatusMessageAsync(server);
            }
            else
            {
                await UpdateServerStatusAsync(server);
            }
        }

        /// <summary>
        /// Refresh all server status messages
        /// </summary>
        private async void RefreshAllStatusMessages(object? state)
        {
            if (_statusChannelId == null)
                return;

            foreach (var server in _serverManager.Servers.Where(s => s.EnableDiscordReporting))
            {
                try
                {
                    // Only update if server is running OR if last status was running
                    bool shouldUpdate = server.IsRunning;
                    
                    // If server is stopped, only update if we have a message (to show it stopped)
                    if (!server.IsRunning && server.StatusMessageId != null)
                    {
                        shouldUpdate = true;
                    }

                    if (shouldUpdate)
                    {
                        await UpdateServerStatusAsync(server);
                    }
                }
                catch (Exception ex)
                {
                    Log($"Error refreshing status for '{server.Name}': {ex.Message}");
                }

                // Small delay to avoid rate limits
                await Task.Delay(500);
            }
        }

        private async Task<(int? Count, List<string>? Names)> GetPlayerInfoAsync(GameServer server)
        {
            try
            {
                using var pm = new PortMonitoringService();

                var (count, names) = await pm.QueryPlayersWithNamesAsync(server, 3);

                if (count.HasValue)
                {
                    return (count, names);
                }

                // Fallback to older helper which returns just count
                var cnt = await pm.QueryPlayersViaRconAsync(server);
                return (cnt, null);
            }
            catch
            {
                return (null, null);
            }
        }

        /// <summary>
        /// Build Discord embed for server status asynchronously (includes player info via telnet)
        /// </summary>
        private async Task<Embed> BuildStatusEmbedAsync(GameServer server)
        {
            // Reuse existing synchronous logic but insert player info via async call
            // Get custom indicators from config or use defaults
            var runningIndicator = !string.IsNullOrWhiteSpace(_config?.RunningIndicator) ? _config.RunningIndicator : "??";
            var stoppedIndicator = !string.IsNullOrWhiteSpace(_config?.StoppedIndicator) ? _config.StoppedIndicator : "?";
            var warningIndicator = !string.IsNullOrWhiteSpace(_config?.WarningIndicator) ? _config.WarningIndicator : "??";
            
            var status = server.IsRunning ? $"{runningIndicator} Running" : $"{stoppedIndicator} Stopped";
            var color = server.IsRunning ? Color.Green : Color.Red;
            
            // Add warning color if running but not publicly accessible
            if (server.IsRunning && server.UsePortMonitoring && 
                !string.IsNullOrWhiteSpace(server.PublicIp) && !server.PublicIpReachable)
            {
                color = Color.Orange;
                status = $"{warningIndicator} Running (Port Issues)";
            }

            var description = $"**Status:** {status}\n";

            // Add password if set
            if (!string.IsNullOrWhiteSpace(server.ServerPassword))
            {
                description += $"**Password:** `{server.ServerPassword}`\n";
            }

            // Add connection details if port monitoring is enabled
            if (server.UsePortMonitoring && server.ServerPort.HasValue)
            {
                description += $"**Port:** {server.ServerPort}\n";

                if (server.IsRunning)
                {
                    description += "\n**Connectivity:**\n";
                    description += $"{runningIndicator} Localhost: {(server.LocalhostReachable ? "Online" : "Offline")}\n";

                    if (!string.IsNullOrWhiteSpace(server.PublicIp))
                    {
                        var publicStatus = server.PublicIpReachable ? "Accessible" : "Not Accessible";
                        description += $"{warningIndicator} Public IP ({server.PublicIp}): {publicStatus}\n";

                        if (!server.PublicIpReachable)
                        {
                            description += $"*Port forwarding may not be configured*\n";
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(server.DomainName))
                    {
                        var domainStatus = server.DomainReachable ? "Accessible" : "Not Accessible";
                        description += $"Domain ({server.DomainName}): {domainStatus}\n";
                    }

                    // Add connection instructions
                    description += "\n**How to Connect:**\n";
                    if (server.DomainReachable && !string.IsNullOrWhiteSpace(server.DomainName))
                    {
                        description += $"`{server.DomainName}:{server.ServerPort}`\n";
                    }
                    else if (server.PublicIpReachable && !string.IsNullOrWhiteSpace(server.PublicIp))
                    {
                        description += $"`{server.PublicIp}:{server.ServerPort}`\n";
                    }
                    else
                    {
                        description += $"`localhost:{server.ServerPort}` (Local only)\n";
                    }
                }
            }

            // Insert player count/list for 7DTD when running or when available
            if (server.ServerType == ServerType.SevenDaysToDie)
            {
                var displayName = !string.IsNullOrWhiteSpace(server.ServerName) ? server.ServerName : server.Name;
                description += "\n**Server Info (7 Days to Die):**\n";
                description += $"? Name: `{displayName}`\n";

                if (!string.IsNullOrWhiteSpace(server.ServerDescription))
                    description += $"? Description: {server.ServerDescription}\n";

                if (!string.IsNullOrWhiteSpace(server.ServerWebsiteURL))
                    description += $"? Website: {server.ServerWebsiteURL}\n";

                if (!string.IsNullOrWhiteSpace(server.Region))
                    description += $"? Region: {server.Region}\n";

                if (!string.IsNullOrWhiteSpace(server.GameWorld))
                    description += $"? World: {server.GameWorld}\n";

                if (!string.IsNullOrWhiteSpace(server.GameDifficulty))
                    description += $"? Difficulty: {server.GameDifficulty}\n";

                description += "\n**Connectivity (via Steam):**\n";
                description += $"? Server Name: `{displayName}`\n";
                description += !string.IsNullOrWhiteSpace(server.ServerPassword)
                    ? $"? Password: `{server.ServerPassword}`\n"
                    : "? Password: `None`\n";

                // Player info via telnet/listplayers
                try
                {
                    var (count, names) = await GetPlayerInfoAsync(server);
                    if (count.HasValue)
                    {
                        description += $"\n**Players Online:** {count.Value}\n";
                        if (names != null && names.Count > 0)
                        {
                            description += "**Player List:**\n";
                            foreach (var n in names.Take(25))
                            {
                                description += $"- `{n}`\n";
                            }
                            if (names.Count > 25)
                                description += $"...and {names.Count - 25} more\n";
                        }
                    }
                    else
                    {
                        description += "\n**Players Online:** Unknown (could not query telnet)\n";
                    }
                }
                catch
                {
                    description += "\n**Players Online:** Unknown (error querying telnet)\n";
                }
            }
            else
            {
                // For non-7dtd servers, nothing extra
            }

            // Add last started time
            if (server.LastStarted.HasValue)
            {
                description += $"\n**Last Started:** {server.LastStarted.Value:g}\n";
            }

            // For embed title, use the command-responsive name (server.Name)
            var titleName = server.Name;

            description += $"\n**Last Updated:** <t:{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}:T>\n";
            description += $"*Refreshes every {_refreshIntervalMinutes} minute(s)*";

            var embed = new EmbedBuilder()
                .WithTitle($"?? {titleName}")
                .WithDescription(description)
                .WithColor(color)
                .WithCurrentTimestamp()
                .WithFooter($"Buttler Server Manager")
                .Build();

            return embed;
        }

        /// <summary>
        /// Send status for all servers (used by /status command without server name)
        /// </summary>
        public async Task SendAllServerStatusAsync(IMessageChannel channel)
        {
            // Show ALL servers, not just those with Discord reporting enabled
            var servers = _serverManager.Servers.ToList();

            if (servers.Count == 0)
            {
                await channel.SendMessageAsync("No servers configured.");
                return;
            }

            foreach (var server in servers)
            {
                try
                {
                    // Create status message for each server
                    var embed = await BuildStatusEmbedAsync(server);
                    await channel.SendMessageAsync(embed: embed);
                    await Task.Delay(500); // Avoid rate limits
                }
                catch (Exception ex)
                {
                    Log($"Error sending status for '{server.Name}': {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Send status for specific server to a channel (for /status command)
        /// </summary>
        public async Task SendServerStatusAsync(IMessageChannel channel, GameServer server, bool updateMainStatus = true)
        {
            var embed = await BuildStatusEmbedAsync(server);
            await channel.SendMessageAsync(embed: embed);

            // If this is in the status channel and server has reporting enabled, create new main status
            if (updateMainStatus && channel.Id == _statusChannelId && server.EnableDiscordReporting)
            {
                await CreateNewStatusMessageAsync(server);
            }
        }

        /// <summary>
        /// Update timer interval when refresh rate changes
        /// </summary>
        private void UpdateTimerInterval()
        {
            _refreshTimer.Change(
                TimeSpan.FromMinutes(_refreshIntervalMinutes),
                TimeSpan.FromMinutes(_refreshIntervalMinutes)
            );
        }

        /// <summary>
        /// Dispose of resources
        /// </summary>
        public void Dispose()
        {
            _serverManager.ServerStarted -= OnServerStarted;
            _serverManager.ServerStopped -= OnServerStopped;
            _refreshTimer?.Dispose();
        }

        private void Log(string message)
        {
            LogMessage?.Invoke(this, $"[StatusUpdate] {message}");
        }
    }
}
