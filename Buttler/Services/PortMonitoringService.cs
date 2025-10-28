using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using Buttler.Models;

namespace Buttler.Services
{
    /// <summary>
    /// Service for monitoring server ports and connection status
    /// </summary>
    public class PortMonitoringService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private string? _cachedPublicIp;

        public PortMonitoringService()
        {
            _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        }

        /// <summary>
        /// Check if a port is open on localhost
        /// </summary>
        public bool IsPortOpenLocalhost(int port)
        {
            try
            {
                using var client = new TcpClient();
                var result = client.BeginConnect("127.0.0.1", port, null, null);
                var success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(1));
                
                if (success)
                {
                    client.EndConnect(result);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if a port is open on a specific IP address
        /// </summary>
        public async Task<bool> IsPortOpenAsync(string ipAddress, int port)
        {
            try
            {
                using var client = new TcpClient();
                var connectTask = client.ConnectAsync(ipAddress, port);
                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(3));
                
                var completedTask = await Task.WhenAny(connectTask, timeoutTask);
                
                if (completedTask == connectTask && !connectTask.IsFaulted)
                {
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if a port is open via domain name
        /// </summary>
        public async Task<bool> IsPortOpenDomainAsync(string domain, int port)
        {
            try
            {
                // Resolve domain to IP
                var addresses = await Dns.GetHostAddressesAsync(domain);
                if (addresses.Length == 0)
                    return false;

                // Try to connect to the first resolved IP
                return await IsPortOpenAsync(addresses[0].ToString(), port);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get the public IP address of this machine
        /// </summary>
        public async Task<string?> GetPublicIpAsync()
        {
            if (_cachedPublicIp != null)
                return _cachedPublicIp;

            try
            {
                // Try multiple services
                var services = new[]
                {
                    "https://api.ipify.org",
                    "https://icanhazip.com",
                    "https://ifconfig.me/ip"
                };

                foreach (var service in services)
                {
                    try
                    {
                        var response = await _httpClient.GetStringAsync(service);
                        var ip = response.Trim();
                        if (IPAddress.TryParse(ip, out _))
                        {
                            _cachedPublicIp = ip;
                            return ip;
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Perform comprehensive port check (localhost, public IP, domain)
        /// </summary>
        public async Task<PortCheckResult> CheckPortStatusAsync(GameServer server)
        {
            var result = new PortCheckResult();

            if (!server.ServerPort.HasValue)
            {
                result.Error = "No port configured";
                return result;
            }

            var port = server.ServerPort.Value;

            // Stage 1: Localhost check
            result.LocalhostReachable = IsPortOpenLocalhost(port);

            // Stage 2: Public IP check
            if (!string.IsNullOrWhiteSpace(server.PublicIp))
            {
                result.PublicIpReachable = await IsPortOpenAsync(server.PublicIp, port);
            }
            else
            {
                // Try to get public IP automatically
                var publicIp = await GetPublicIpAsync();
                if (publicIp != null)
                {
                    result.PublicIpReachable = await IsPortOpenAsync(publicIp, port);
                    result.DetectedPublicIp = publicIp;
                }
            }

            // Stage 3: Domain check
            if (!string.IsNullOrWhiteSpace(server.DomainName))
            {
                result.DomainReachable = await IsPortOpenDomainAsync(server.DomainName, port);
            }

            return result;
        }

        /// <summary>
        /// Auto-detect server port from configuration file
        /// </summary>
        public int? DetectPortFromConfig(GameServer server)
        {
            if (string.IsNullOrWhiteSpace(server.WorkingDirectory))
                return null;

            try
            {
                switch (server.ServerType)
                {
                    case ServerType.Minecraft:
                        return ReadMinecraftPort(server.WorkingDirectory);
                    
                    case ServerType.SevenDaysToDie:
                        return ReadSevenDaysToDiePort(server.WorkingDirectory);
                    
                    default:
                        // Try custom path if specified
                        if (!string.IsNullOrWhiteSpace(server.PortConfigPath))
                        {
                            var fullPath = Path.Combine(server.WorkingDirectory, server.PortConfigPath);
                            return ReadPortFromCustomFile(fullPath, server.ServerType);
                        }
                        return null;
                }
            }
            catch
            {
                return null;
            }
        }

        private int? ReadMinecraftPort(string serverDirectory)
        {
            var propsPath = Path.Combine(serverDirectory, "server.properties");
            if (!File.Exists(propsPath))
                return null;

            var lines = File.ReadAllLines(propsPath);
            var portLine = lines.FirstOrDefault(l => l.StartsWith("server-port="));
            
            if (portLine != null)
            {
                var portStr = portLine.Split('=')[1].Trim();
                if (int.TryParse(portStr, out var port))
                    return port;
            }

            return 25565; // Default Minecraft port
        }

        private int? ReadSevenDaysToDiePort(string serverDirectory)
        {
            var configPath = Path.Combine(serverDirectory, "serverconfig.xml");
            if (!File.Exists(configPath))
                return null;

            try
            {
                var doc = XDocument.Load(configPath);
                var portProperty = doc.Descendants("property")
                    .FirstOrDefault(e => e.Attribute("name")?.Value == "ServerPort");

                if (portProperty != null)
                {
                    var portStr = portProperty.Attribute("value")?.Value;
                    if (int.TryParse(portStr, out var port))
                        return port;
                }

                return 26900; // Default 7DTD port
            }
            catch
            {
                return 26900;
            }
        }

        private int? ReadPortFromCustomFile(string filePath, ServerType serverType)
        {
            if (!File.Exists(filePath))
                return null;

            var content = File.ReadAllText(filePath);
            
            // Try to find port using regex
            var match = Regex.Match(content, @"port[""'\s:=]+(\d+)", RegexOptions.IgnoreCase);
            if (match.Success && int.TryParse(match.Groups[1].Value, out var port))
            {
                return port;
            }

            return null;
        }

        /// <summary>
        /// Get list of ports currently in use on the system
        /// </summary>
        public int[] GetActivePorts()
        {
            var properties = IPGlobalProperties.GetIPGlobalProperties();
            var listeners = properties.GetActiveTcpListeners();
            return listeners.Select(l => l.Port).ToArray();
        }

        /// <summary>
        /// Check if a specific port is in use by any process
        /// </summary>
        public bool IsPortInUse(int port)
        {
            var activePorts = GetActivePorts();
            return activePorts.Contains(port);
        }

        /// <summary>
        /// Get the process ID using a specific port
        /// </summary>
        public int? GetProcessIdUsingPort(int port)
        {
            try
            {
                // Use netstat to find process using the port
                var startInfo = new ProcessStartInfo
                {
                    FileName = "netstat",
                    Arguments = "-ano",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process == null)
                    return null;

                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                // Parse netstat output to find the process
                var lines = output.Split('\n');
                foreach (var line in lines)
                {
                    if (line.Contains($":{port}") && line.Contains("LISTENING"))
                    {
                        // Extract PID from the end of the line
                        var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length > 0 && int.TryParse(parts[^1], out var pid))
                        {
                            return pid;
                        }
                    }
                }

                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Dispose of resources
        /// </summary>
        public void Dispose()
        {
            _httpClient?.Dispose();
        }

        /// <summary>
        /// Reads 7 Days to Die serverconfig.xml and extracts common settings
        /// </summary>
        public SevenDaysToDieConfig? ReadSevenDaysToDieConfig(string serverDirectory)
        {
            var configPath = Path.Combine(serverDirectory, "serverconfig.xml");
            if (!File.Exists(configPath))
                return null;

            try
            {
                var doc = XDocument.Load(configPath);
                var properties = doc.Descendants().Where(e => string.Equals(e.Name.LocalName, "property", StringComparison.OrdinalIgnoreCase));
                var result = new SevenDaysToDieConfig();

                foreach (var prop in properties)
                {
                    var nameAttr = prop.Attribute("name")?.Value?.Trim();
                    if (string.IsNullOrEmpty(nameAttr))
                        continue;

                    // Value can be in an attribute 'value', a child element <value>, or inner text
                    string? valueAttr = prop.Attribute("value")?.Value;
                    if (string.IsNullOrEmpty(valueAttr))
                    {
                        var valueElem = prop.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, "value", StringComparison.OrdinalIgnoreCase));
                        if (valueElem != null)
                            valueAttr = valueElem.Value;
                    }

                    if (string.IsNullOrEmpty(valueAttr))
                    {
                        // Fall back to inner text of the property element
                        var inner = prop.Value;
                        if (!string.IsNullOrWhiteSpace(inner))
                            valueAttr = inner.Trim();
                    }

                    if (string.IsNullOrEmpty(valueAttr))
                        continue;

                    var key = nameAttr.Trim().ToLowerInvariant();

                    switch (key)
                    {
                        case var k when k == "servername":
                            result.ServerName = valueAttr;
                            break;
                        case var k when k == "serverdescription" || k == "description":
                            result.ServerDescription = valueAttr;
                            break;
                        case var k when k == "serverwebsiteurl" || k == "websiteurl" || k == "website":
                            result.ServerWebsiteURL = valueAttr;
                            break;
                        case var k when k == "serverpassword" || k == "password":
                            result.ServerPassword = valueAttr;
                            break;
                        case var k when k == "terminalwindowenabled":
                            // parse boolean
                            if (bool.TryParse(valueAttr, out var tw))
                                result.TerminalWindowEnabled = tw;
                            break;
                        case var k when k == "telnetenabled":
                            if (bool.TryParse(valueAttr, out var ten))
                                result.TelnetEnabled = ten;
                            break;
                        case var k when k == "telnetport":
                            if (int.TryParse(valueAttr, out var tport))
                                result.TelnetPort = tport;
                            break;
                        case var k when k == "telnetpassword":
                            result.TelnetPassword = valueAttr;
                            break;
                        case var k when k == "region":
                            result.Region = valueAttr;
                            break;
                        case var k when k == "gameworld" || k == "gameworldname" || k == "worldname":
                            result.GameWorld = valueAttr;
                            break;
                        case var k when k == "gamedifficulty" || k == "difficulty":
                            result.GameDifficulty = valueAttr;
                            break;
                        default:
                            // ignore other properties
                            break;
                    }
                }

                return result;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Attempts to get current player count for a 7 Days to Die server by reading 'players.xml' in the server folder.
        /// Returns null if unable to determine.
        /// </summary>
        public int? GetSevenDaysToDiePlayerCount(string serverDirectory)
        {
            try
            {
                // Common location of player data: "players.xml" or "Players.xml" in the root or /Saves/ folder
                var possiblePaths = new[]
                {
                    Path.Combine(serverDirectory, "players.xml"),
                    Path.Combine(serverDirectory, "Players.xml"),
                    Path.Combine(serverDirectory, "Saves", "players.xml"),
                    Path.Combine(serverDirectory, "Saves", "Players.xml")
                };

                foreach (var p in possiblePaths)
                {
                    if (!File.Exists(p))
                        continue;

                    var doc = XDocument.Load(p);
                    // 7dtd's players.xml usually contains <players><player ... /></players>
                    var players = doc.Descendants().Where(e => string.Equals(e.Name.LocalName, "player", StringComparison.OrdinalIgnoreCase));
                    return players.Count();
                }

                // As fallback, try to read serverconsole log for join/leave entries (server.log, output_log.txt)
                var logCandidates = new[] { "server.log", "consoleoutput.log", "output_log.txt", "logs\\server.log" };
                foreach (var file in logCandidates)
                {
                    var full = Path.Combine(serverDirectory, file);
                    if (!File.Exists(full))
                        continue;

                    var lines = File.ReadAllLines(full);
                    // Simple heuristic: look for lines containing "player connected" or "Player connected"
                    var connected = lines.Count(l => l.IndexOf("connected", StringComparison.OrdinalIgnoreCase) >= 0 && l.IndexOf("player", StringComparison.OrdinalIgnoreCase) >= 0);
                    var disconnected = lines.Count(l => l.IndexOf("disconnected", StringComparison.OrdinalIgnoreCase) >= 0 && l.IndexOf("player", StringComparison.OrdinalIgnoreCase) >= 0);
                    var approx = Math.Max(0, connected - disconnected);
                    return approx;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Returns how long the server has been dormant (no players online) in TimeSpan.
        /// Returns null if unknown.
        /// </summary>
        public TimeSpan? GetSevenDaysToDieDormantDuration(GameServer server)
        {
            // Try to get player count via files
            var dir = !string.IsNullOrWhiteSpace(server.WorkingDirectory) ? server.WorkingDirectory : Path.GetDirectoryName(server.ExecutablePath);
            if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
                return null;

            var count = GetSevenDaysToDiePlayerCount(dir);
            if (count == null)
                return null; // can't determine

            if (count > 0)
            {
                server.LastPlayerSeen = DateTime.UtcNow;
                return TimeSpan.Zero;
            }
            else
            {
                // If we have a stored LastPlayerSeen, calculate duration
                if (server.LastPlayerSeen.HasValue)
                {
                    return DateTime.UtcNow - server.LastPlayerSeen.Value;
                }

                // No record; treat as unknown
                return null;
            }
        }

        /// <summary>
        /// Query player list via a simple RCON/Telnet-like TCP connection.
        /// Note: 7 Days to Die has a telnet-like remote console. This method attempts a basic connection and sends a command to retrieve players.
        /// Returns number of players or null if not available.
        /// </summary>
        public async Task<int?> QueryPlayersViaRconAsync(GameServer server)
        {
            if (server == null || string.IsNullOrWhiteSpace(server.RconHost) || !server.RconPort.HasValue)
                return null;

            try
            {
                using var client = new TcpClient();
                var connectTask = client.ConnectAsync(server.RconHost, server.RconPort.Value);
                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(5));
                var completed = await Task.WhenAny(connectTask, timeoutTask);
                if (completed != connectTask || client == null || !client.Connected)
                    return null;

                using var stream = client.GetStream();
                using var writer = new StreamWriter(stream) { NewLine = "\r\n", AutoFlush = true };
                using var reader = new StreamReader(stream);

                // Helper to read available data until short inactivity or overall timeout
                async Task<string> ReadAvailableAsync(TimeSpan maxWait)
                {
                    var sb = new System.Text.StringBuilder();
                    var sw = Stopwatch.StartNew();
                    // Wait for data to arrive; when data stops for 300ms consider it complete
                    var lastData = Stopwatch.StartNew();

                    while (sw.Elapsed < maxWait)
                    {
                        while (stream.DataAvailable)
                        {
                            var buffer = new char[1024];
                            var read = await reader.ReadAsync(buffer, 0, buffer.Length);
                            if (read > 0)
                            {
                                sb.Append(buffer, 0, read);
                                lastData.Restart();
                            }
                        }

                        if (lastData.ElapsedMilliseconds > 300 && sb.Length > 0)
                            break;

                        await Task.Delay(50);
                    }

                    return sb.ToString();
                }

                // Read initial banner/prompt
                var initial = await ReadAvailableAsync(TimeSpan.FromSeconds(2));

                // If a password is required, send it and wait for prompt
                if (!string.IsNullOrWhiteSpace(server.RconPassword))
                {
                    await writer.WriteLineAsync(server.RconPassword);
                    await Task.Delay(200);
                    var afterPw = await ReadAvailableAsync(TimeSpan.FromSeconds(1));
                    initial += afterPw;
                }

                // Prepare command
                var cmd = string.IsNullOrWhiteSpace(server.RconPlayerListCommand) ? "lp" : server.RconPlayerListCommand;

                // Send command (some servers echo the command; we'll strip echoes later)
                await writer.WriteLineAsync(cmd);

                // Retry/read loop: attempt several short reads to gather response
                string response = string.Empty;
                for (int attempt = 0; attempt < 4; attempt++)
                {
                    var part = await ReadAvailableAsync(TimeSpan.FromSeconds(1));
                    response += part;

                    // Use combined parser to get count (and optionally names)
                    var parsedPair = ParsePlayerCountAndNamesFromResponse(response, cmd);
                    if (parsedPair.Count.HasValue)
                        return parsedPair.Count.Value;

                    // brief pause then retry
                    await Task.Delay(150);
                }

                // Final parse attempt
                var finalPair = ParsePlayerCountAndNamesFromResponse(response, cmd);
                if (finalPair.Count.HasValue)
                    return finalPair.Count.Value;

                // Fallback: extract any integers and return max as guess
                var nums = System.Text.RegularExpressions.Regex.Matches(response, "\\d+")
                    .Cast<System.Text.RegularExpressions.Match>()
                    .Select(m => int.TryParse(m.Value, out var v) ? v : 0)
                    .Where(v => v >= 0)
                    .ToList();

                if (nums.Count > 0)
                    return nums.Max();

                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<(int? Count, System.Collections.Generic.List<string>? Names)> QueryPlayersWithNamesAsync(GameServer server, int timeoutSeconds = 5)
        {
            if (server == null || string.IsNullOrWhiteSpace(server.RconHost) || !server.RconPort.HasValue)
                return (null, null);

            try
            {
                using var client = new TcpClient();
                var connectTask = client.ConnectAsync(server.RconHost, server.RconPort.Value);
                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(5));
                var completed = await Task.WhenAny(connectTask, timeoutTask);
                if (completed != connectTask || client == null || !client.Connected)
                    return (null, null);

                using var stream = client.GetStream();
                using var writer = new StreamWriter(stream) { NewLine = "\r\n", AutoFlush = true };
                using var reader = new StreamReader(stream);

                async Task<string> ReadAvailableAsync(TimeSpan maxWait)
                {
                    var sb = new System.Text.StringBuilder();
                    var sw = Stopwatch.StartNew();
                    var lastData = Stopwatch.StartNew();

                    while (sw.Elapsed < maxWait)
                    {
                        while (stream.DataAvailable)
                        {
                            var buffer = new char[1024];
                            var read = await reader.ReadAsync(buffer, 0, buffer.Length);
                            if (read > 0)
                            {
                                sb.Append(buffer, 0, read);
                                lastData.Restart();
                            }
                        }

                        if (lastData.ElapsedMilliseconds > 300 && sb.Length > 0)
                            break;

                        await Task.Delay(50);
                    }

                    return sb.ToString();
                }

                // Read initial banner/prompt
                var initial = await ReadAvailableAsync(TimeSpan.FromSeconds(2));

                if (!string.IsNullOrWhiteSpace(server.RconPassword))
                {
                    await writer.WriteLineAsync(server.RconPassword);
                    await Task.Delay(200);
                    initial += await ReadAvailableAsync(TimeSpan.FromSeconds(1));
                }

                var cmd = string.IsNullOrWhiteSpace(server.RconPlayerListCommand) ? "listplayers" : server.RconPlayerListCommand;
                await writer.WriteLineAsync(cmd);

                string response = string.Empty;
                for (int attempt = 0; attempt < 6; attempt++)
                {
                    var part = await ReadAvailableAsync(TimeSpan.FromSeconds(1));
                    response += part;

                    var (c, names) = ParsePlayerCountAndNamesFromResponse(response, cmd);
                    if (c.HasValue)
                        return (c, names);

                    await Task.Delay(150);
                }

                var final = ParsePlayerCountAndNamesFromResponse(response, cmd);
                return final;
            }
            catch
            {
                return (null, null);
            }
        }

        /// <summary>
        /// Send a command via the telnet/RCON interface and return the raw response (or null on failure).
        /// </summary>
        public async Task<string?> SendRconCommandAsync(GameServer server, string command, int timeoutSeconds = 5)
        {
            if (server == null || string.IsNullOrWhiteSpace(server.RconHost) || !server.RconPort.HasValue)
                return null;

            try
            {
                using var client = new TcpClient();
                var connectTask = client.ConnectAsync(server.RconHost, server.RconPort.Value);
                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(5));
                var completed = await Task.WhenAny(connectTask, timeoutTask);
                if (completed != connectTask || client == null || !client.Connected)
                    return null;

                using var stream = client.GetStream();
                using var writer = new StreamWriter(stream) { NewLine = "\r\n", AutoFlush = true };
                using var reader = new StreamReader(stream);

                async Task<string> ReadAllAsync(TimeSpan maxWait)
                {
                    var sb = new System.Text.StringBuilder();
                    var sw = Stopwatch.StartNew();
                    var lastData = Stopwatch.StartNew();

                    while (sw.Elapsed < maxWait)
                    {
                        while (stream.DataAvailable)
                        {
                            var buffer = new char[1024];
                            var read = await reader.ReadAsync(buffer, 0, buffer.Length);
                            if (read > 0)
                            {
                                sb.Append(buffer, 0, read);
                                lastData.Restart();
                            }
                        }

                        if (lastData.ElapsedMilliseconds > 300 && sb.Length > 0)
                            break;

                        await Task.Delay(50);
                    }

                    return sb.ToString();
                }

                // Read initial banner
                var initial = await ReadAllAsync(TimeSpan.FromSeconds(1));

                if (!string.IsNullOrWhiteSpace(server.RconPassword))
                {
                    await writer.WriteLineAsync(server.RconPassword);
                    await Task.Delay(200);
                    initial += await ReadAllAsync(TimeSpan.FromSeconds(1));
                }

                await writer.WriteLineAsync(command);

                var response = await ReadAllAsync(TimeSpan.FromSeconds(timeoutSeconds));
                return response;
            }
            catch
            {
                return null;
            }
        }

        private (int? Count, System.Collections.Generic.List<string>? Names) ParsePlayerCountAndNamesFromResponse(string response, string commandSent)
        {
            if (string.IsNullOrWhiteSpace(response))
                return (null, null);

            // Normalize and split lines
            var lines = response.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrEmpty(l))
                .ToList();

            // Remove echoed command lines
            lines = lines.Where(l => !string.Equals(l, commandSent, StringComparison.OrdinalIgnoreCase)).ToList();

            // 1) Look for 'Total of N in the game' (7DTD)
            for (int idx = 0; idx < lines.Count; idx++)
            {
                var line = lines[idx];
                var m = System.Text.RegularExpressions.Regex.Match(line, @"Total of\s*(\d+)\s*in the game", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (m.Success && int.TryParse(m.Groups[1].Value, out var total))
                {
                    var names = new System.Collections.Generic.List<string>();
                    // Collect subsequent non-log lines as potential names
                    for (int i = idx + 1; i < lines.Count; i++)
                    {
                        var l = lines[i];
                        // Skip timestamp/log lines
                        if (System.Text.RegularExpressions.Regex.IsMatch(l, "^\\d{4}-\\d{2}-\\d{2}T"))
                            continue;
                        if (l.Contains("INF") || l.Contains("WRN") || l.Contains("ERR"))
                            continue;

                        if (l.Contains(","))
                        {
                            var parts = l.Split(',').Select(p => p.Trim()).Where(p => !string.IsNullOrWhiteSpace(p));
                            names.AddRange(parts);
                        }
                        else
                        {
                            if (l.Length > 0 && l.Length < 60)
                                names.Add(l);
                        }
                    }

                    if (names.Count == 0)
                        return (total, null);

                    return (total, names.Distinct().ToList());
                }
            }

            // 2) Look for explicit players count patterns
            var match = System.Text.RegularExpressions.Regex.Match(response, @"players\s*[:=]\s*(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (match.Success && int.TryParse(match.Groups[1].Value, out var v2))
                return (v2, null);

            // 3) Look for comma-separated list of names without digits
            foreach (var line in lines)
            {
                if (line.Contains(",") && !line.Any(c => char.IsDigit(c)))
                {
                    var parts = line.Split(',').Select(p => p.Trim()).Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
                    if (parts.Count > 0)
                        return (parts.Count, parts.Distinct().ToList());
                }
            }

            // 4) Fallback heuristics similar to previous parser
            var playerLines = lines.Where(l => l.IndexOf("player", StringComparison.OrdinalIgnoreCase) >= 0
                                              || l.IndexOf("players", StringComparison.OrdinalIgnoreCase) >= 0
                                              || l.IndexOf("steam", StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            if (playerLines.Count > 0)
            {
                foreach (var pl in playerLines)
                {
                    var mm = System.Text.RegularExpressions.Regex.Match(pl, "(\\d+)\\s*(players?)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    if (mm.Success && int.TryParse(mm.Groups[1].Value, out var n))
                        return (n, null);
                }

                var probablePlayers = playerLines.Where(l => l.Contains("\t") || l.Contains(":") || l.Split(' ').Length <= 4).ToList();
                if (probablePlayers.Count > 0)
                    return (probablePlayers.Count, probablePlayers.Distinct().ToList());
            }

            return (null, null);
        }

        private CancellationTokenSource? _dormantMonitorCts;
        private Task? _dormantMonitorTask;

        public void StartDormantMonitor(GameServerManager manager, TimeSpan interval)
        {
            if (_dormantMonitorTask != null && !_dormantMonitorTask.IsCompleted)
                return; // already running

            _dormantMonitorCts = new CancellationTokenSource();
            var ct = _dormantMonitorCts.Token;

            _dormantMonitorTask = Task.Run(async () =>
            {
                while (!ct.IsCancellationRequested)
                {
                    try
                    {
                        var servers = manager.Servers.Where(s => s.ServerType == ServerType.SevenDaysToDie).ToList();
                        foreach (var srv in servers)
                        {
                            if (ct.IsCancellationRequested)
                                break;

                            int? count = null;

                            // Prefer RCON if enabled
                            if (srv.RconEnabled)
                            {
                                try
                                {
                                    var pair = await QueryPlayersWithNamesAsync(srv, 5);
                                    count = pair.Count;
                                }
                                catch
                                {
                                    count = null;
                                }
                            }

                            // Fallback to file/log parsing
                            if (count == null)
                            {
                                var dir = !string.IsNullOrWhiteSpace(srv.WorkingDirectory) ? srv.WorkingDirectory : Path.GetDirectoryName(srv.ExecutablePath);
                                if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir))
                                {
                                    count = GetSevenDaysToDiePlayerCount(dir);
                                }
                            }

                            if (count.HasValue)
                            {
                                if (count.Value > 0)
                                {
                                    srv.LastPlayerSeen = DateTime.UtcNow;
                                }
                                else
                                {
                                    // leave LastPlayerSeen unchanged on zero
                                }

                                // If configured, check for dormant shutdown
                                if (srv.EnableDormantShutdown && srv.IsRunning)
                                {
                                    TimeSpan? dormant = null;
                                    if (srv.LastPlayerSeen.HasValue)
                                        dormant = DateTime.UtcNow - srv.LastPlayerSeen.Value;
                                    else if (srv.LastStarted.HasValue)
                                        dormant = DateTime.UtcNow - srv.LastStarted.Value;

                                    if (dormant.HasValue && dormant.Value.TotalMinutes >= srv.DormantShutdownMinutes)
                                    {
                                        try
                                        {
                                            if (srv.RconEnabled && !string.IsNullOrWhiteSpace(srv.RconHost) && srv.RconPort.HasValue)
                                            {
                                                // attempt RCON shutdown
                                                await SendRconCommandAsync(srv, "shutdown", 5);
                                                srv.IsRunning = false;
                                                try { manager.SaveServers(); } catch { }
                                            }
                                            else
                                            {
                                                try { manager.StopServer(srv.Id); } catch { }
                                            }
                                        }
                                        catch
                                        {
                                            // ignore
                                        }
                                    }
                                }
                            }

                            // small delay between servers
                            await Task.Delay(200, ct);
                        }
                    }
                    catch
                    {
                        // ignore
                    }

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

        public void StopDormantMonitor()
        {
            try
            {
                _dormantMonitorCts?.Cancel();
            }
            catch { }
            _dormantMonitorTask = null;
            _dormantMonitorCts = null;
        }
    }

    /// <summary>
    /// Result object for Seven Days to Die config values
    /// </summary>
    public class SevenDaysToDieConfig
    {
        public string? ServerName { get; set; }
        public string? ServerDescription { get; set; }
        public string? ServerWebsiteURL { get; set; }
        public string? ServerPassword { get; set; }
        public string? Region { get; set; }
        public string? GameWorld { get; set; }
        public string? GameDifficulty { get; set; }
        public bool TerminalWindowEnabled { get; set; }
        public bool TelnetEnabled { get; set; }
        public int? TelnetPort { get; set; }
        public string? TelnetPassword { get; set; }
    }

    /// <summary>
    /// Result of port connectivity check
    /// </summary>
    public class PortCheckResult
    {
        public bool LocalhostReachable { get; set; }
        public bool PublicIpReachable { get; set; }
        public bool DomainReachable { get; set; }
        public string? DetectedPublicIp { get; set; }
        public string? Error { get; set; }

        public bool IsRunning => LocalhostReachable;

        public string GetStatusString()
        {
            if (!string.IsNullOrEmpty(Error))
                return $"Error: {Error}";

            var parts = new[]
            {
                $"Localhost: {(LocalhostReachable ? "Online" : "Offline")}",
                $"Public IP: {(PublicIpReachable ? "Accessible" : "Not Accessible")}",
                $"Domain: {(DomainReachable ? "Accessible" : "Not Accessible")}" 
            };

            return string.Join(" | ", parts);
        }
    }
}
