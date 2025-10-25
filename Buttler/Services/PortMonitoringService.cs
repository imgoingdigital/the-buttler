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
                $"Localhost: {(LocalhostReachable ? "?" : "?")}",
                $"Public IP: {(PublicIpReachable ? "?" : "?")}",
                $"Domain: {(DomainReachable ? "?" : "?")}"
            };

            return string.Join(" | ", parts);
        }
    }
}
