using Buttler.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Buttler.Services
{
    /// <summary>
    /// Manages game server processes and configurations
    /// </summary>
    public class GameServerManager
    {
        private readonly List<GameServer> _servers;
        private readonly string _configPath;
        private readonly Dictionary<string, Process> _processes;
        private readonly PortMonitoringService _portMonitor;

        private CancellationTokenSource? _playerPollerCts;
        private Task? _playerPollerTask;

        public event EventHandler<GameServer>? ServerStarted;
        public event EventHandler<GameServer>? ServerStopped;
        public event EventHandler<string>? ErrorOccurred;
        public event EventHandler<string>? LogMessage;

        public IReadOnlyList<GameServer> Servers => _servers.AsReadOnly();

        public GameServerManager()
        {
            _servers = new List<GameServer>();
            _processes = new Dictionary<string, Process>();
            _portMonitor = new PortMonitoringService();

            // Start dormant monitor (periodic player checks + auto-shutdown)
            try
            {
                _portMonitor.StartDormantMonitor(this, TimeSpan.FromSeconds(30));
            }
            catch
            {
                // ignore if monitor fails to start
            }

            // Set config path to %AppData%\Buttler\servers.json
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string buttlerFolder = Path.Combine(appDataPath, "Buttler");
            Directory.CreateDirectory(buttlerFolder);
            _configPath = Path.Combine(buttlerFolder, "servers.json");

            LoadServers();

            // Start player poller for background player tracking
            StartPlayerPoller(TimeSpan.FromSeconds(30));
        }

        public void RegisterServer(GameServer server)
        {
            if (_servers.Any(s => s.Id == server.Id))
            {
                throw new InvalidOperationException($"Server with ID {server.Id} already exists.");
            }

            // Auto-detect port if not set and server type is known
            if (!server.ServerPort.HasValue && server.ServerType != ServerType.Generic)
            {
                server.ServerPort = _portMonitor.DetectPortFromConfig(server);
            }

            // If Seven Days to Die, try to load additional config values
            if (server.ServerType == ServerType.SevenDaysToDie)
            {
                try
                {
                    // Prefer explicit working directory, otherwise fall back to executable folder
                    var cfgDir = server.WorkingDirectory;
                    if (string.IsNullOrWhiteSpace(cfgDir) && !string.IsNullOrWhiteSpace(server.ExecutablePath))
                        cfgDir = Path.GetDirectoryName(server.ExecutablePath);

                    if (!string.IsNullOrWhiteSpace(cfgDir) && Directory.Exists(cfgDir))
                    {
                        var cfg = _portMonitor.ReadSevenDaysToDieConfig(cfgDir);
                        if (cfg != null)
                        {
                            if (string.IsNullOrWhiteSpace(server.ServerName) && !string.IsNullOrWhiteSpace(cfg.ServerName))
                                server.ServerName = cfg.ServerName;
                            if (string.IsNullOrWhiteSpace(server.ServerDescription) && !string.IsNullOrWhiteSpace(cfg.ServerDescription))
                                server.ServerDescription = cfg.ServerDescription;
                            if (string.IsNullOrWhiteSpace(server.ServerWebsiteURL) && !string.IsNullOrWhiteSpace(cfg.ServerWebsiteURL))
                                server.ServerWebsiteURL = cfg.ServerWebsiteURL;
                            if (string.IsNullOrWhiteSpace(server.ServerPassword) && !string.IsNullOrWhiteSpace(cfg.ServerPassword))
                                server.ServerPassword = cfg.ServerPassword;
                            if (string.IsNullOrWhiteSpace(server.Region) && !string.IsNullOrWhiteSpace(cfg.Region))
                                server.Region = cfg.Region;
                            if (string.IsNullOrWhiteSpace(server.GameWorld) && !string.IsNullOrWhiteSpace(cfg.GameWorld))
                                server.GameWorld = cfg.GameWorld;
                            if (string.IsNullOrWhiteSpace(server.GameDifficulty) && !string.IsNullOrWhiteSpace(cfg.GameDifficulty))
                                server.GameDifficulty = cfg.GameDifficulty;

                            // Load telnet/RCON settings into GameServer if not already provided
                            if (cfg.TelnetEnabled)
                                server.RconEnabled = true;
                            if (!server.RconPort.HasValue && cfg.TelnetPort.HasValue)
                                server.RconPort = cfg.TelnetPort;
                            if (string.IsNullOrWhiteSpace(server.RconPassword) && !string.IsNullOrWhiteSpace(cfg.TelnetPassword))
                                server.RconPassword = cfg.TelnetPassword;
                        }
                    }
                }
                catch
                {
                    // Ignore config load errors
                }
            }

            _servers.Add(server);
            SaveServers();
            Log($"Server '{server.Name}' registered.");
        }

        public void UpdateServer(GameServer server)
        {
            var existing = _servers.FirstOrDefault(s => s.Id == server.Id);
            if (existing == null)
            {
                throw new InvalidOperationException($"Server with ID {server.Id} not found.");
            }

            // Update properties
            existing.Name = server.Name;
            existing.ExecutablePath = server.ExecutablePath;
            existing.Arguments = server.Arguments;
            existing.WorkingDirectory = server.WorkingDirectory;
            existing.ServerPort = server.ServerPort;
            existing.PortConfigPath = server.PortConfigPath;
            existing.ServerType = server.ServerType;
            existing.UsePortMonitoring = server.UsePortMonitoring;
            existing.PublicIp = server.PublicIp;
            existing.DomainName = server.DomainName;
            existing.EnableLaunching = server.EnableLaunching;
            existing.EnableDiscordReporting = server.EnableDiscordReporting;
            existing.ServerPassword = server.ServerPassword;

            // If Seven Days to Die, attempt to refresh config values if fields are empty
            if (existing.ServerType == ServerType.SevenDaysToDie)
            {
                try
                {
                    var cfgDir = existing.WorkingDirectory;
                    if (string.IsNullOrWhiteSpace(cfgDir) && !string.IsNullOrWhiteSpace(existing.ExecutablePath))
                        cfgDir = Path.GetDirectoryName(existing.ExecutablePath);

                    if (!string.IsNullOrWhiteSpace(cfgDir) && Directory.Exists(cfgDir))
                    {
                        var cfg = _portMonitor.ReadSevenDaysToDieConfig(cfgDir);
                        if (cfg != null)
                        {
                            if (string.IsNullOrWhiteSpace(existing.ServerName) && !string.IsNullOrWhiteSpace(cfg.ServerName))
                                existing.ServerName = cfg.ServerName;
                            if (string.IsNullOrWhiteSpace(existing.ServerDescription) && !string.IsNullOrWhiteSpace(cfg.ServerDescription))
                                existing.ServerDescription = cfg.ServerDescription;
                            if (string.IsNullOrWhiteSpace(existing.ServerWebsiteURL) && !string.IsNullOrWhiteSpace(cfg.ServerWebsiteURL))
                                existing.ServerWebsiteURL = cfg.ServerWebsiteURL;
                            if (string.IsNullOrWhiteSpace(existing.ServerPassword) && !string.IsNullOrWhiteSpace(cfg.ServerPassword))
                                existing.ServerPassword = cfg.ServerPassword;
                            if (string.IsNullOrWhiteSpace(existing.Region) && !string.IsNullOrWhiteSpace(cfg.Region))
                                existing.Region = cfg.Region;
                            if (string.IsNullOrWhiteSpace(existing.GameWorld) && !string.IsNullOrWhiteSpace(cfg.GameWorld))
                                existing.GameWorld = cfg.GameWorld;
                            if (string.IsNullOrWhiteSpace(existing.GameDifficulty) && !string.IsNullOrWhiteSpace(cfg.GameDifficulty))
                                existing.GameDifficulty = cfg.GameDifficulty;
                        }
                    }
                }
                catch
                {
                    // ignore
                }
            }

            SaveServers();
            Log($"Server '{server.Name}' updated.");
        }

        public void UnregisterServer(string serverId)
        {
            var server = _servers.FirstOrDefault(s => s.Id == serverId);
            if (server == null)
            {
                throw new InvalidOperationException($"Server with ID {serverId} not found.");
            }

            if (server.IsRunning)
            {
                StopServer(serverId);
            }

            _servers.Remove(server);
            SaveServers();
            Log($"Server '{server.Name}' unregistered.");
        }

        public void StartServer(string serverId)
        {
            var server = _servers.FirstOrDefault(s => s.Id == serverId);
            if (server == null)
            {
                throw new InvalidOperationException($"Server with ID {serverId} not found.");
            }

            if (server.IsRunning)
            {
                throw new InvalidOperationException($"Server '{server.Name}' is already running.");
            }

            // Check if launching is disabled (monitor-only mode)
            if (!server.EnableLaunching)
            {
                throw new InvalidOperationException(
                    $"Server '{server.Name}' is in monitor-only mode. Launching is disabled.");
            }

            // Port conflict check - do this BEFORE marking as running
            if (server.UsePortMonitoring && server.ServerPort.HasValue)
            {
                if (_portMonitor.IsPortInUse(server.ServerPort.Value))
                {
                    throw new InvalidOperationException(
                        $"Port {server.ServerPort.Value} is already in use. Cannot start server.");
                }
            }

            if (!File.Exists(server.ExecutablePath))
            {
                throw new FileNotFoundException($"Executable not found: {server.ExecutablePath}");
            }

            try
            {
                // IMMEDIATELY mark as running to prevent duplicate starts
                server.IsRunning = true;
                SaveServers();
                
                var isBatchFile = server.ExecutablePath.EndsWith(".bat", StringComparison.OrdinalIgnoreCase) ||
                                 server.ExecutablePath.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase);

                var processStartInfo = new ProcessStartInfo
                {
                    WorkingDirectory = string.IsNullOrWhiteSpace(server.WorkingDirectory) 
                        ? Path.GetDirectoryName(server.ExecutablePath) 
                        : server.WorkingDirectory,
                    UseShellExecute = false,
                    CreateNoWindow = true,  // Hide console window
                    WindowStyle = ProcessWindowStyle.Hidden  // Additional safeguard
                };

                // Handle batch files differently - they spawn child processes
                if (isBatchFile)
                {
                    processStartInfo.FileName = "cmd.exe";
                    processStartInfo.Arguments = $"/c \"{server.ExecutablePath}\" {server.Arguments}";
                    
                    // Force port monitoring for batch files
                    if (!server.UsePortMonitoring)
                    {
                        Log($"?? Warning: Batch file detected for '{server.Name}'. Port monitoring is recommended for accurate status tracking.");
                    }
                }
                else
                {
                    processStartInfo.FileName = server.ExecutablePath;
                    processStartInfo.Arguments = server.Arguments;
                }

                var process = Process.Start(processStartInfo);
                if (process != null)
                {
                    server.ProcessId = process.Id;
                    server.LastStarted = DateTime.Now;
                    
                    // For batch files, don't track the cmd.exe process
                    if (!isBatchFile)
                    {
                        _processes[serverId] = process;
                    }

                    SaveServers();
                    Log($"Server '{server.Name}' started (PID: {process.Id}){(isBatchFile ? " via batch file" : "")} [Hidden Mode]");
                    
                    // If port monitoring is enabled, verify the port opens
                    if (server.UsePortMonitoring && server.ServerPort.HasValue)
                    {
                        _ = Task.Run(async () =>
                        {
                            // Wait for server to initialize
                            await Task.Delay(5000);
                            
                            // Verify the port is actually open
                            bool portOpen = _portMonitor.IsPortOpenLocalhost(server.ServerPort.Value);
                            if (!portOpen)
                            {
                                // Server may have failed to start
                                Log($"?? Warning: Server '{server.Name}' started but port {server.ServerPort.Value} is not open yet.");
                            }
                            
                            await UpdateConnectionStatusAsync(server);
                        });
                    }

                    ServerStarted?.Invoke(this, server);
                }
                else
                {
                    // Process failed to start, revert IsRunning
                    server.IsRunning = false;
                    SaveServers();
                    throw new InvalidOperationException("Failed to start process.");
                }
            }
            catch (Exception ex)
            {
                // If something went wrong, ensure IsRunning is false
                server.IsRunning = false;
                server.ProcessId = null;
                SaveServers();
                
                OnError($"Failed to start server '{server.Name}': {ex.Message}");
                throw;
            }
        }

        public void StopServer(string serverId)
        {
            var server = _servers.FirstOrDefault(s => s.Id == serverId);
            if (server == null)
            {
                throw new InvalidOperationException($"Server with ID {serverId} not found.");
            }

            if (!server.IsRunning)
            {
                throw new InvalidOperationException($"Server '{server.Name}' is not running.");
            }

            try
            {
                bool serverStopped = false;

                // Try to kill tracked process first
                if (_processes.TryGetValue(serverId, out var process))
                {
                    if (!process.HasExited)
                    {
                        process.Kill();
                        process.WaitForExit(5000);
                        serverStopped = true;
                    }
                    _processes.Remove(serverId);
                }
                else if (server.ProcessId.HasValue)
                {
                    try
                    {
                        var proc = Process.GetProcessById(server.ProcessId.Value);
                        proc.Kill();
                        proc.WaitForExit(5000);
                        serverStopped = true;
                    }
                    catch (ArgumentException)
                    {
                        // Process not found, already stopped
                    }
                }

                // For batch file servers or when process tracking fails, kill by port
                if (!serverStopped && server.UsePortMonitoring && server.ServerPort.HasValue)
                {
                    Log($"Attempting to stop server '{server.Name}' by finding process using port {server.ServerPort.Value}...");
                    
                    // Prefer graceful shutdown via RCON/telnet if enabled
                    if (server.RconEnabled && !string.IsNullOrWhiteSpace(server.RconHost) && server.RconPort.HasValue)
                    {
                        try
                        {
                            // Run async send on threadpool and wait with timeout to avoid deadlock on sync context
                            var sendTask = Task.Run(() => _portMonitor.SendRconCommandAsync(server, "shutdown"));
                            string? resp = null;
                            if (sendTask.Wait(TimeSpan.FromSeconds(5)))
                            {
                                resp = sendTask.Result;
                                Log($"Sent shutdown via RCON for '{server.Name}' (response length: { (resp?.Length ?? 0) })");
                            }
                            else
                            {
                                Log($"RCON shutdown timed out for '{server.Name}'.");
                            }
                            
                            // Verify process by port
                            var processId = _portMonitor.GetProcessIdUsingPort(server.ServerPort.Value);
                            if (processId.HasValue)
                            {
                                try
                                {
                                    var proc = Process.GetProcessById(processId.Value);
                                    Log($"Found process {processId.Value} ({proc.ProcessName}) using port {server.ServerPort.Value}");
                                    proc.Kill();
                                    proc.WaitForExit(5000);
                                    serverStopped = true;
                                    Log($"Successfully stopped process {processId.Value}");
                                }
                                catch (Exception ex)
                                {
                                    Log($"Failed to kill process {processId.Value}: {ex.Message}");
                                }
                            }
                            else
                            {
                                Log($"No process found using port {server.ServerPort.Value} after RCON shutdown. Assuming stopped.");
                                serverStopped = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            Log($"RCON shutdown failed: {ex.Message}. Falling back to port-kill.");
                        }
                    }
                    else
                    {
                        // Find and kill process using the port
                        var processId = _portMonitor.GetProcessIdUsingPort(server.ServerPort.Value);
                        if (processId.HasValue)
                        {
                            try
                            {
                                var proc = Process.GetProcessById(processId.Value);
                                Log($"Found process {processId.Value} ({proc.ProcessName}) using port {server.ServerPort.Value}");
                                proc.Kill();
                                proc.WaitForExit(5000);
                                serverStopped = true;
                                Log($"Successfully stopped process {processId.Value}");
                            }
                            catch (Exception ex)
                            {
                                Log($"Failed to kill process {processId.Value}: {ex.Message}");
                            }
                        }
                        else
                        {
                            Log($"No process found using port {server.ServerPort.Value}");
                        }
                    }
                }

                server.IsRunning = false;
                server.ProcessId = null;
                server.ConnectionStatus = string.Empty;
                SaveServers();
                
                if (serverStopped)
                {
                    Log($"Server '{server.Name}' stopped.");
                }
                else
                {
                    Log($"Server '{server.Name}' marked as stopped (process may have already exited).");
                }
                
                ServerStopped?.Invoke(this, server);
            }
            catch (Exception ex)
            {
                OnError($"Failed to stop server '{server.Name}': {ex.Message}");
                throw;
            }
        }

        public async Task CheckServerStatusAsync()
        {
            foreach (var server in _servers.ToList())
            {
                await CheckSingleServerStatusAsync(server);
            }
        }

        private async Task CheckSingleServerStatusAsync(GameServer server)
        {
            try
            {
                bool wasRunning = server.IsRunning;
                bool isNowRunning = false;

                if (server.UsePortMonitoring && server.ServerPort.HasValue)
                {
                    // Use port-based monitoring (more reliable for batch files)
                    isNowRunning = _portMonitor.IsPortOpenLocalhost(server.ServerPort.Value);
                    
                    if (isNowRunning && wasRunning)
                    {
                        // Update connection status
                        await UpdateConnectionStatusAsync(server);
                    }
                }
                else
                {
                    // Use traditional process-based monitoring
                    if (_processes.TryGetValue(server.Id, out var process))
                    {
                        try
                        {
                            isNowRunning = !process.HasExited;
                        }
                        catch
                        {
                            // Process may have exited or is inaccessible
                            isNowRunning = false;
                        }
                    }
                    else if (server.ProcessId.HasValue)
                    {
                        try
                        {
                            var proc = Process.GetProcessById(server.ProcessId.Value);
                            isNowRunning = !proc.HasExited;
                        }
                        catch (ArgumentException)
                        {
                            isNowRunning = false;
                        }
                    }
                }

                // Update status if changed
                if (wasRunning && !isNowRunning)
                {
                    server.IsRunning = false;
                    server.ProcessId = null;
                    server.ConnectionStatus = string.Empty;
                    if (_processes.ContainsKey(server.Id))
                        _processes.Remove(server.Id);
                    
                    SaveServers();
                    
                    // Better message for all server types
                    Log($"Server '{server.Name}' is no longer running.");
                    
                    ServerStopped?.Invoke(this, server);
                }
                else if (!wasRunning && isNowRunning)
                {
                    // Server started externally
                    server.IsRunning = true;
                    server.LastStarted = DateTime.Now;
                    SaveServers();
                    Log($"Server '{server.Name}' detected as running.");
                    ServerStarted?.Invoke(this, server);
                    
                    // Update connection status for port-monitored servers
                    if (server.UsePortMonitoring && server.ServerPort.HasValue)
                    {
                        await UpdateConnectionStatusAsync(server);
                    }
                }
            }
            catch (Exception ex)
            {
                OnError($"Error checking status for '{server.Name}': {ex.Message}");
            }
        }

        private async Task UpdateConnectionStatusAsync(GameServer server)
        {
            if (!server.ServerPort.HasValue)
                return;

            try
            {
                var result = await _portMonitor.CheckPortStatusAsync(server);
                
                server.LocalhostReachable = result.LocalhostReachable;
                server.PublicIpReachable = result.PublicIpReachable;
                server.DomainReachable = result.DomainReachable;
                server.ConnectionStatus = result.GetStatusString();

                // Auto-update public IP if detected
                if (!string.IsNullOrEmpty(result.DetectedPublicIp) && 
                    string.IsNullOrEmpty(server.PublicIp))
                {
                    server.PublicIp = result.DetectedPublicIp;
                }

                SaveServers();
            }
            catch (Exception ex)
            {
                OnError($"Failed to update connection status for '{server.Name}': {ex.Message}");
            }
        }

        public GameServer? GetServerByName(string name)
        {
            return _servers.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Save server configurations to disk
        /// </summary>
        public void SaveServers()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_servers, Formatting.Indented);
                File.WriteAllText(_configPath, json);
            }
            catch (Exception ex)
            {
                OnError($"Failed to save configuration: {ex.Message}");
            }
        }

        private void LoadServers()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    var json = File.ReadAllText(_configPath);
                    var servers = JsonConvert.DeserializeObject<List<GameServer>>(json);
                    if (servers != null)
                    {
                        _servers.Clear();
                        _servers.AddRange(servers);

                        // Reset running status on load (processes don't persist across app restarts)
                        foreach (var server in _servers)
                        {
                            server.IsRunning = false;
                            server.ProcessId = null;
                        }

                        Log($"Loaded {_servers.Count} server(s) from configuration.");

                        // Attempt to load config values for existing servers
                        TryLoadConfigsForExistingServers();
                    }
                }
            }
            catch (Exception ex)
            {
                OnError($"Failed to load configuration: {ex.Message}");
            }
        }

        private void Log(string message)
        {
            LogMessage?.Invoke(this, $"[{DateTime.Now:HH:mm:ss}] {message}");
        }

        private void OnError(string message)
        {
            Log($"ERROR: {message}");
            ErrorOccurred?.Invoke(this, message);
        }

        private void TryLoadConfigsForExistingServers()
        {
            foreach (var server in _servers)
            {
                if (server.ServerType != ServerType.SevenDaysToDie)
                    continue;

                var cfgDir = server.WorkingDirectory;
                if (string.IsNullOrWhiteSpace(cfgDir) && !string.IsNullOrWhiteSpace(server.ExecutablePath))
                    cfgDir = Path.GetDirectoryName(server.ExecutablePath);

                if (string.IsNullOrWhiteSpace(cfgDir) || !Directory.Exists(cfgDir))
                    continue;

                try
                {
                    var cfg = _portMonitor.ReadSevenDaysToDieConfig(cfgDir);
                    if (cfg != null)
                    {
                        if (string.IsNullOrWhiteSpace(server.ServerName) && !string.IsNullOrWhiteSpace(cfg.ServerName))
                            server.ServerName = cfg.ServerName;
                        if (string.IsNullOrWhiteSpace(server.ServerDescription) && !string.IsNullOrWhiteSpace(cfg.ServerDescription))
                            server.ServerDescription = cfg.ServerDescription;
                        if (string.IsNullOrWhiteSpace(server.ServerWebsiteURL) && !string.IsNullOrWhiteSpace(cfg.ServerWebsiteURL))
                            server.ServerWebsiteURL = cfg.ServerWebsiteURL;
                        if (string.IsNullOrWhiteSpace(server.ServerPassword) && !string.IsNullOrWhiteSpace(cfg.ServerPassword))
                            server.ServerPassword = cfg.ServerPassword;
                        if (string.IsNullOrWhiteSpace(server.Region) && !string.IsNullOrWhiteSpace(cfg.Region))
                            server.Region = cfg.Region;
                        if (string.IsNullOrWhiteSpace(server.GameWorld) && !string.IsNullOrWhiteSpace(cfg.GameWorld))
                            server.GameWorld = cfg.GameWorld;
                        if (string.IsNullOrWhiteSpace(server.GameDifficulty) && !string.IsNullOrWhiteSpace(cfg.GameDifficulty))
                            server.GameDifficulty = cfg.GameDifficulty;

                        // Load telnet/RCON settings if not present
                        if (cfg.TelnetEnabled)
                            server.RconEnabled = true;
                        if (!server.RconPort.HasValue && cfg.TelnetPort.HasValue)
                            server.RconPort = cfg.TelnetPort;
                        if (string.IsNullOrWhiteSpace(server.RconPassword) && !string.IsNullOrWhiteSpace(cfg.TelnetPassword))
                            server.RconPassword = cfg.TelnetPassword;
                    }
                }
                catch
                {
                    // ignore
                }
            }

            // Save after loading values
            SaveServers();
        }

        public void StartPlayerPoller(TimeSpan interval)
        {
            if (_playerPollerTask != null && !_playerPollerTask.IsCompleted)
                return; // already running

            _playerPollerCts = new CancellationTokenSource();
            var ct = _playerPollerCts.Token;
            _playerPollerTask = Task.Run(async () =>
            {
                int loopCounter = 0;
                while (!ct.IsCancellationRequested)
                {
                    try
                    {
                        var serversToPoll = _servers.Where(s => s.ServerType == ServerType.SevenDaysToDie && s.RconEnabled).ToList();
                        using var pm = new PortMonitoringService();

                        foreach (var srv in serversToPoll)
                        {
                            try
                            {
                                var (count, names) = await pm.QueryPlayersWithNamesAsync(srv, 5);

                                bool changed = false;

                                if (count.HasValue)
                                {
                                    if (srv.PlayerCount != count.Value)
                                    {
                                        srv.PlayerCount = count.Value;
                                        changed = true;
                                    }

                                    if (names != null)
                                    {
                                        srv.PlayerList = names;
                                        changed = true;
                                    }

                                    if (count.Value > 0)
                                    {
                                        // update LastPlayerSeen when players present
                                        var prev = srv.LastPlayerSeen;
                                        srv.LastPlayerSeen = DateTime.UtcNow;
                                        if (prev != srv.LastPlayerSeen) changed = true;
                                    }
                                }

                                // Periodic persistence every 10 loops or if changed
                                if (changed || (loopCounter % 10 == 0))
                                {
                                    try { SaveServers(); } catch { }
                                }

                                // Small delay between servers to avoid bursts
                                await Task.Delay(200, ct);
                            }
                            catch
                            {
                                // ignore per-server errors
                            }

                            if (ct.IsCancellationRequested)
                                break;
                        }
                    }
                    catch
                    {
                        // ignore outer errors
                    }

                    loopCounter++;
                    try
                    {
                        await Task.Delay(interval, ct);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                }
            }, ct);
        }

        public void StopPlayerPoller()
        {
            try
            {
                _playerPollerCts?.Cancel();
            }
            catch { }
            _playerPollerTask = null;
            _playerPollerCts = null;
        }
    }
}
