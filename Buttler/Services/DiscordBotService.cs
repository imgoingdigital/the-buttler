using Discord;
using Discord.Net;
using Discord.WebSocket;
using Buttler.Models;
using System;
using System.Threading.Tasks;

namespace Buttler.Services
{
    /// <summary>
    /// Discord bot service for remote server management
    /// </summary>
    public class DiscordBotService
    {
        private DiscordSocketClient? _client;
        private readonly GameServerManager _serverManager;
        private DiscordStatusUpdateService? _statusUpdateService;
        private string? _botToken;
        private ulong? _guildId;
        private bool _isRunning;
        private ulong? _pendingStatusChannelId; // Store channel ID until service is ready
        private int _pendingUpdateIntervalMinutes = 5; // Store interval until service is ready

        public event EventHandler<string>? LogMessage;

        public bool IsRunning => _isRunning;
        
        public int StatusUpdateIntervalMinutes
        {
            get => _statusUpdateService?.RefreshIntervalMinutes ?? _pendingUpdateIntervalMinutes;
            set
            {
                _pendingUpdateIntervalMinutes = value; // Always store it
                if (_statusUpdateService != null)
                {
                    _statusUpdateService.RefreshIntervalMinutes = value;
                    Log($"Status update interval set to: {value} minutes");
                }
            }
        }

        public ulong? StatusChannelId
        {
            get => _statusUpdateService?.StatusChannelId ?? _pendingStatusChannelId;
            set
            {
                _pendingStatusChannelId = value; // Always store it
                if (_statusUpdateService != null)
                {
                    _statusUpdateService.StatusChannelId = value;
                    if (value.HasValue)
                    {
                        Log($"Status channel ID set to: {value.Value}");
                    }
                }
            }
        }

        public DiscordBotService(GameServerManager serverManager)
        {
            _serverManager = serverManager;
        }

        public async Task StartAsync(string botToken, ulong? guildId = null)
        {
            if (_isRunning)
            {
                throw new InvalidOperationException("Discord bot is already running.");
            }

            _botToken = botToken;
            _guildId = guildId;

            _client = new DiscordSocketClient(new DiscordSocketConfig
            {
                GatewayIntents = GatewayIntents.Guilds
            });

            _client.Log += OnDiscordLog;
            _client.Ready += OnReady;
            _client.SlashCommandExecuted += OnSlashCommandExecuted;

            try
            {
                await _client.LoginAsync(TokenType.Bot, botToken);
                await _client.StartAsync();
                _isRunning = true;
                Log("Discord bot enabled.");
            }
            catch (Exception ex)
            {
                Log($"Failed to start Discord bot: {ex.Message}");
                throw;
            }
        }

        public async Task StopAsync()
        {
            if (!_isRunning || _client == null)
            {
                return;
            }

            _statusUpdateService?.Dispose();
            _statusUpdateService = null;

            await _client.LogoutAsync();
            await _client.StopAsync();
            _client.Dispose();
            _client = null;

            _isRunning = false;
            Log("Discord bot stopped.");
        }

        private async Task OnReady()
        {
            try
            {
                Log("Discord bot is ready!");

                // Initialize status update service
                if (_client != null)
                {
                    _statusUpdateService = new DiscordStatusUpdateService(_client, _serverManager);
                    _statusUpdateService.LogMessage += (s, msg) => Log(msg);
                    
                    // Apply pending update interval
                    if (_pendingUpdateIntervalMinutes != 5) // If it's not the default
                    {
                        _statusUpdateService.RefreshIntervalMinutes = _pendingUpdateIntervalMinutes;
                        Log($"Status update interval loaded: {_pendingUpdateIntervalMinutes} minutes");
                    }
                    
                    // Apply pending status channel ID if it was set before bot was ready
                    if (_pendingStatusChannelId.HasValue)
                    {
                        _statusUpdateService.StatusChannelId = _pendingStatusChannelId.Value;
                        Log($"Status channel ID loaded: {_pendingStatusChannelId.Value}");
                    }
                    else
                    {
                        Log("No status channel ID configured");
                    }
                }

                // Register commands
                if (_guildId.HasValue)
                {
                    // Register guild-specific commands (instant)
                    var guild = _client?.GetGuild(_guildId.Value);
                    if (guild != null)
                    {
                        await RegisterCommandsAsync(guild);
                        Log($"Commands registered for guild: {guild.Name}");
                    }
                }
                else
                {
                    // Register global commands (takes up to 1 hour to propagate)
                    if (_client != null)
                    {
                        await RegisterGlobalCommandsAsync(_client);
                        Log("Global commands registered (may take up to 1 hour to appear).");
                    }
                }

                Log($"Discord bot ready as {_client?.CurrentUser?.Username}");
            }
            catch (HttpException ex)
            {
                Log($"Failed to register slash commands: {ex.Message}");
            }
        }

        private async Task OnSlashCommandExecuted(SocketSlashCommand command)
        {
            try
            {
                switch (command.Data.Name)
                {
                    case "servers":
                        await HandleServersCommand(command);
                        break;
                    case "start":
                        await HandleStartCommand(command);
                        break;
                    case "stop":
                        await HandleStopCommand(command);
                        break;
                    case "status":
                        await HandleStatusCommand(command);
                        break;
                }
            }
            catch (Exception ex)
            {
                Log($"Error handling command '{command.Data.Name}': {ex.Message}");
                await command.RespondAsync($"? Error: {ex.Message}", ephemeral: true);
            }
        }

        private async Task HandleServersCommand(SocketSlashCommand command)
        {
            await command.DeferAsync();

            var servers = _serverManager.Servers;
            if (servers.Count == 0)
            {
                await command.FollowupAsync("No servers registered.");
                return;
            }

            var response = "**[SERVERS] Registered Game Servers**\n?????????????????????\n";
            foreach (var server in servers)
            {
                var status = server.IsRunning ? "[+] Running" : "[-] Stopped";
                var lastStarted = server.LastStarted.HasValue 
                    ? $"\nLast started: {server.LastStarted.Value:g}" 
                    : "";
                var discordReporting = server.EnableDiscordReporting ? " [D]" : "";
                var monitorOnly = !server.EnableLaunching ? " [M] (Monitor Only)" : "";
                response += $"\n**{server.Name}**{discordReporting}{monitorOnly}\n{status}{lastStarted}\n";
            }

            response += "\n\n[D] = Discord reporting enabled\n[M] = Monitor-only mode";

            await command.FollowupAsync(response);
            Log($"User {command.User.Username} listed servers");
        }

        private async Task HandleStartCommand(SocketSlashCommand command)
        {
            await command.DeferAsync();

            var serverName = command.Data.Options.FirstOrDefault()?.Value.ToString();
            if (string.IsNullOrWhiteSpace(serverName))
            {
                await command.FollowupAsync("? Server name is required.");
                return;
            }

            var server = _serverManager.GetServerByName(serverName);
            if (server == null)
            {
                await command.FollowupAsync($"? Server '{serverName}' not found.");
                return;
            }

            // Check if launching is disabled
            if (!server.EnableLaunching)
            {
                await command.FollowupAsync($"?? Server '{server.Name}' is in monitor-only mode. Cannot launch from Discord.");
                return;
            }

            try
            {
                _serverManager.StartServer(server.Id);
                
                // Build response message
                var response = $"? Server '{server.Name}' is starting...";
                
                // If Discord reporting enabled and status channel configured, add link
                if (server.EnableDiscordReporting && _statusUpdateService?.StatusChannelId != null)
                {
                    var channelId = _statusUpdateService.StatusChannelId.Value;
                    response += $"\n\n?? Status updates will appear in <#{channelId}>";
                }
                
                await command.FollowupAsync(response);
                
                Log($"User {command.User.Username} started server '{server.Name}'");
            }
            catch (Exception ex)
            {
                await command.FollowupAsync($"? Failed to start server: {ex.Message}");
            }
        }

        private async Task HandleStopCommand(SocketSlashCommand command)
        {
            await command.DeferAsync();

            var serverName = command.Data.Options.FirstOrDefault()?.Value.ToString();
            if (string.IsNullOrWhiteSpace(serverName))
            {
                await command.FollowupAsync("? Server name is required.");
                return;
            }

            var server = _serverManager.GetServerByName(serverName);
            if (server == null)
            {
                await command.FollowupAsync($"? Server '{serverName}' not found.");
                return;
            }

            // Check if launching is disabled (also affects stopping)
            if (!server.EnableLaunching)
            {
                await command.FollowupAsync($"?? Server '{server.Name}' is in monitor-only mode. Cannot stop from Discord.");
                return;
            }

            // Check if server is actually running
            if (!server.IsRunning)
            {
                await command.FollowupAsync($"?? Server '{server.Name}' is not currently running.");
                return;
            }

            try
            {
                _serverManager.StopServer(server.Id);
                
                // Build response message
                var response = $"?? Server '{server.Name}' is stopping...";
                
                // If Discord reporting enabled and status channel configured, add link
                if (server.EnableDiscordReporting && _statusUpdateService?.StatusChannelId != null)
                {
                    var channelId = _statusUpdateService.StatusChannelId.Value;
                    response += $"\n\n?? Status updates will appear in <#{channelId}>";
                }
                
                await command.FollowupAsync(response);
                
                Log($"User {command.User.Username} stopped server '{server.Name}'");
            }
            catch (Exception ex)
            {
                await command.FollowupAsync($"? Failed to stop server: {ex.Message}");
            }
        }

        private async Task HandleStatusCommand(SocketSlashCommand command)
        {
            await command.DeferAsync();

            var serverName = command.Data.Options.FirstOrDefault()?.Value.ToString();
            
            if (string.IsNullOrWhiteSpace(serverName))
            {
                // No server name provided - show all configured servers
                if (_statusUpdateService != null)
                {
                    // Send status for ALL servers to the command channel
                    await _statusUpdateService.SendAllServerStatusAsync(command.Channel);
                    await command.DeleteOriginalResponseAsync(); // Remove the "thinking" message
                }
                else
                {
                    await command.FollowupAsync("Status update service not available.");
                }
                return;
            }

            // Specific server requested
            var server = _serverManager.GetServerByName(serverName);
            if (server == null)
            {
                await command.FollowupAsync($"? Server '{serverName}' not found.");
                return;
            }

            // Check if Discord reporting is enabled for this server
            if (!server.EnableDiscordReporting)
            {
                // Just send simple status to command channel
                var status = server.IsRunning ? "?? Running" : "? Stopped";
                var response = $"?? **{server.Name}**\nStatus: {status}\n\n?? Discord monitoring is not enabled for this server.";
                await command.FollowupAsync(response);
                return;
            }

            if (_statusUpdateService != null && _statusUpdateService.StatusChannelId != null)
            {
                try
                {
                    var statusChannel = _client?.GetChannel(_statusUpdateService.StatusChannelId.Value) as IMessageChannel;
                    if (statusChannel != null)
                    {
                        // Send status to status channel and create/update persistent message
                        await _statusUpdateService.CreateNewStatusMessageAsync(server);
                        _serverManager.SaveServers();
                        
                        // Build jump link to the message
                        var jumpUrl = $"https://discord.com/channels/{_guildId}/{_statusUpdateService.StatusChannelId}/{server.StatusMessageId}";
                        
                        await command.FollowupAsync($"?? Status for **{server.Name}** updated in <#{_statusUpdateService.StatusChannelId}>!\n\n?? [Jump to status message]({jumpUrl})");
                        
                        Log($"User {command.User.Username} checked status of '{server.Name}'");
                    }
                    else
                    {
                        await command.FollowupAsync("? Status channel not found or not accessible.");
                    }
                }
                catch (Exception ex)
                {
                    await command.FollowupAsync($"? Error posting status: {ex.Message}");
                }
            }
            else
            {
                // Fallback to simple status in command channel
                var status = server.IsRunning ? "?? Running" : "? Stopped";
                var response = $"?? **{server.Name}**\nStatus: {status}";
                await command.FollowupAsync(response);
            }
        }

        private async Task RegisterCommandsAsync(SocketGuild guild)
        {
            // Create command builders
            var serversCommand = new SlashCommandBuilder()
                .WithName("servers")
                .WithDescription("List all registered game servers");

            var startCommand = new SlashCommandBuilder()
                .WithName("start")
                .WithDescription("Start a game server")
                .AddOption("server", ApplicationCommandOptionType.String, "Server name", isRequired: true);

            var stopCommand = new SlashCommandBuilder()
                .WithName("stop")
                .WithDescription("Stop a game server")
                .AddOption("server", ApplicationCommandOptionType.String, "Server name", isRequired: true);

            var statusCommand = new SlashCommandBuilder()
                .WithName("status")
                .WithDescription("Get server status")
                .AddOption("server", ApplicationCommandOptionType.String, "Server name (optional)", isRequired: false);

            // Register commands
            await guild.CreateApplicationCommandAsync(serversCommand.Build());
            await guild.CreateApplicationCommandAsync(startCommand.Build());
            await guild.CreateApplicationCommandAsync(stopCommand.Build());
            await guild.CreateApplicationCommandAsync(statusCommand.Build());
        }

        private async Task RegisterGlobalCommandsAsync(DiscordSocketClient client)
        {
            // Create command builders
            var serversCommand = new SlashCommandBuilder()
                .WithName("servers")
                .WithDescription("List all registered game servers");

            var startCommand = new SlashCommandBuilder()
                .WithName("start")
                .WithDescription("Start a game server")
                .AddOption("server", ApplicationCommandOptionType.String, "Server name", isRequired: true);

            var stopCommand = new SlashCommandBuilder()
                .WithName("stop")
                .WithDescription("Stop a game server")
                .AddOption("server", ApplicationCommandOptionType.String, "Server name", isRequired: true);

            var statusCommand = new SlashCommandBuilder()
                .WithName("status")
                .WithDescription("Get server status")
                .AddOption("server", ApplicationCommandOptionType.String, "Server name (optional)", isRequired: false);

            // Register commands globally
            await client.CreateGlobalApplicationCommandAsync(serversCommand.Build());
            await client.CreateGlobalApplicationCommandAsync(startCommand.Build());
            await client.CreateGlobalApplicationCommandAsync(stopCommand.Build());
            await client.CreateGlobalApplicationCommandAsync(statusCommand.Build());
        }

        private Task OnDiscordLog(LogMessage log)
        {
            Log($"Discord: {log.Message}");
            return Task.CompletedTask;
        }

        private void Log(string message)
        {
            LogMessage?.Invoke(this, $"[{DateTime.Now:HH:mm:ss}] {message}");
        }
    }
}
