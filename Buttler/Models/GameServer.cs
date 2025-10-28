using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Buttler.Models
{
    /// <summary>
    /// Represents a game server configuration
    /// </summary>
    public class GameServer : INotifyPropertyChanged
    {
        private string _id;
        private string _name;
        private string _executablePath;
        private string _arguments;
        private string _workingDirectory;
        private bool _isRunning;
        private int? _processId;
        private DateTime? _lastStarted;
        private int? _serverPort;
        private string _portConfigPath;
        private ServerType _serverType;
        private bool _usePortMonitoring;
        private string _connectionStatus;
        private bool _localhostReachable;
        private bool _publicIpReachable;
        private bool _domainReachable;
        private string _publicIp;
        private string _domainName;
        private bool _enableLaunching;
        private bool _enableDiscordReporting;
        private string _serverPassword;
        private ulong? _statusMessageId;
        private ulong? _statusChannelId;
        private string _serverName;
        private string _serverDescription;
        private string _serverWebsiteUrl;
        private string _region;
        private string _gameWorld;
        private string _gameDifficulty;
        private DateTime? _lastPlayerSeen;
        private bool _rconEnabled;
        private string _rconHost;
        private int? _rconPort;
        private string _rconPassword;
        private string _rconPlayerListCommand;
        private bool _enableDormantShutdown;
        private int _dormantShutdownMinutes;
        private int? _playerCount;
        private System.Collections.Generic.List<string>? _playerList;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string ExecutablePath
        {
            get => _executablePath;
            set { _executablePath = value; OnPropertyChanged(); }
        }

        public string Arguments
        {
            get => _arguments;
            set { _arguments = value; OnPropertyChanged(); }
        }

        public string WorkingDirectory
        {
            get => _workingDirectory;
            set { _workingDirectory = value; OnPropertyChanged(); }
        }

        public bool IsRunning
        {
            get => _isRunning;
            set { _isRunning = value; OnPropertyChanged(); }
        }

        public int? ProcessId
        {
            get => _processId;
            set { _processId = value; OnPropertyChanged(); }
        }

        public DateTime? LastStarted
        {
            get => _lastStarted;
            set { _lastStarted = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Server port for monitoring (e.g., 25565 for Minecraft)
        /// </summary>
        public int? ServerPort
        {
            get => _serverPort;
            set { _serverPort = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Path to config file where port is defined (relative to WorkingDirectory)
        /// </summary>
        public string PortConfigPath
        {
            get => _portConfigPath;
            set { _portConfigPath = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Type of game server (for auto-detecting port config)
        /// </summary>
        public ServerType ServerType
        {
            get => _serverType;
            set { _serverType = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Use port-based monitoring instead of process-based
        /// </summary>
        public bool UsePortMonitoring
        {
            get => _usePortMonitoring;
            set { _usePortMonitoring = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Connection status description (e.g., "Localhost: ? | Public IP: ? | Domain: ?")
        /// </summary>
        public string ConnectionStatus
        {
            get => _connectionStatus;
            set { _connectionStatus = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Localhost port is open and responding
        /// </summary>
        public bool LocalhostReachable
        {
            get => _localhostReachable;
            set { _localhostReachable = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Public IP port is open and responding
        /// </summary>
        public bool PublicIpReachable
        {
            get => _publicIpReachable;
            set { _publicIpReachable = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Domain name is resolving and port is open
        /// </summary>
        public bool DomainReachable
        {
            get => _domainReachable;
            set { _domainReachable = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Public IP address for external checks
        /// </summary>
        public string PublicIp
        {
            get => _publicIp;
            set { _publicIp = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Domain name for DNS checks
        /// </summary>
        public string DomainName
        {
            get => _domainName;
            set { _domainName = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Enable launching the server (true) or monitor-only mode (false)
        /// </summary>
        public bool EnableLaunching
        {
            get => _enableLaunching;
            set { _enableLaunching = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Enable Discord notifications for this specific server
        /// </summary>
        public bool EnableDiscordReporting
        {
            get => _enableDiscordReporting;
            set { _enableDiscordReporting = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Server password (if required for connection)
        /// </summary>
        public string ServerPassword
        {
            get => _serverPassword;
            set { _serverPassword = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Discord message ID for this server's status message
        /// </summary>
        public ulong? StatusMessageId
        {
            get => _statusMessageId;
            set { _statusMessageId = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Discord channel ID where status messages are posted
        /// </summary>
        public ulong? StatusChannelId
        {
            get => _statusChannelId;
            set { _statusChannelId = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Friendly server name used by some games (e.g., Steam server name)
        /// </summary>
        public string ServerName
        {
            get => _serverName;
            set { _serverName = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Optional server description
        /// </summary>
        public string ServerDescription
        {
            get => _serverDescription;
            set { _serverDescription = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Server website URL (optional)
        /// </summary>
        public string ServerWebsiteURL
        {
            get => _serverWebsiteUrl;
            set { _serverWebsiteUrl = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Region or location of the server (e.g., EU/US)
        /// </summary>
        public string Region
        {
            get => _region;
            set { _region = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Name of the game world or map
        /// </summary>
        public string GameWorld
        {
            get => _gameWorld;
            set { _gameWorld = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Game difficulty or custom setting
        /// </summary>
        public string GameDifficulty
        {
            get => _gameDifficulty;
            set { _gameDifficulty = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Last time a player was detected online (UTC)
        /// </summary>
        public DateTime? LastPlayerSeen
        {
            get => _lastPlayerSeen;
            set { _lastPlayerSeen = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Enable use of RCON/telnet to query player list
        /// </summary>
        public bool RconEnabled
        {
            get => _rconEnabled;
            set { _rconEnabled = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Host for RCON/Telnet connection (optional)
        /// </summary>
        public string RconHost
        {
            get => _rconHost;
            set { _rconHost = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Port for RCON/Telnet connection
        /// </summary>
        public int? RconPort
        {
            get => _rconPort;
            set { _rconPort = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Password for RCON/Telnet if required
        /// </summary>
        public string RconPassword
        {
            get => _rconPassword;
            set { _rconPassword = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Command to request player list via RCON (defaults to "lp")
        /// </summary>
        public string RconPlayerListCommand
        {
            get => _rconPlayerListCommand;
            set { _rconPlayerListCommand = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Automatically shutdown the server after configured minutes of dormancy
        /// </summary>
        public bool EnableDormantShutdown
        {
            get => _enableDormantShutdown;
            set { _enableDormantShutdown = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Minutes of inactivity before automatic shutdown (default 30)
        /// </summary>
        public int DormantShutdownMinutes
        {
            get => _dormantShutdownMinutes;
            set { _dormantShutdownMinutes = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Last known player count (cached from periodic telnet queries)
        /// </summary>
        public int? PlayerCount
        {
            get => _playerCount;
            set { _playerCount = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Last known player list (cached)
        /// </summary>
        public System.Collections.Generic.List<string>? PlayerList
        {
            get => _playerList;
            set { _playerList = value; OnPropertyChanged(); }
        }

        public GameServer()
        {
            _id = Guid.NewGuid().ToString();
            _name = string.Empty;
            _executablePath = string.Empty;
            _arguments = string.Empty;
            _workingDirectory = string.Empty;
            _portConfigPath = string.Empty;
            _serverType = ServerType.Generic;
            _usePortMonitoring = false;
            _connectionStatus = string.Empty;
            _publicIp = string.Empty;
            _domainName = string.Empty;
            _serverPassword = string.Empty;
            _statusMessageId = null;
            _statusChannelId = null;
            _enableLaunching = true; // Default to enabled
            _enableDiscordReporting = false; // Default to disabled
            _serverName = string.Empty;
            _serverDescription = string.Empty;
            _serverWebsiteUrl = string.Empty;
            _region = string.Empty;
            _gameWorld = string.Empty;
            _gameDifficulty = string.Empty;
            _lastPlayerSeen = null;

            // RCON defaults
            _rconEnabled = false;
            _rconHost = string.Empty;
            _rconPort = null;
            _rconPassword = string.Empty;
            _rconPlayerListCommand = "lp"; // generic default

            // Dormant shutdown defaults
            _enableDormantShutdown = false;
            _dormantShutdownMinutes = 30; // default 30 minutes
        }

        public GameServer(string name, string executablePath, string arguments, string workingDirectory)
        {
            _id = Guid.NewGuid().ToString();
            _name = name;
            _executablePath = executablePath;
            _arguments = arguments;
            _workingDirectory = workingDirectory;
            _portConfigPath = string.Empty;
            _serverType = ServerType.Generic;
            _usePortMonitoring = false;
            _connectionStatus = string.Empty;
            _publicIp = string.Empty;
            _domainName = string.Empty;
            _serverPassword = string.Empty;
            _statusMessageId = null;
            _statusChannelId = null;
            _enableLaunching = true; // Default to enabled
            _enableDiscordReporting = false; // Default to disabled
            _serverName = string.Empty;
            _serverDescription = string.Empty;
            _serverWebsiteUrl = string.Empty;
            _region = string.Empty;
            _gameWorld = string.Empty;
            _gameDifficulty = string.Empty;
            _lastPlayerSeen = null;

            // RCON defaults
            _rconEnabled = false;
            _rconHost = string.Empty;
            _rconPort = null;
            _rconPassword = string.Empty;
            _rconPlayerListCommand = "lp";

            // Dormant shutdown defaults
            _enableDormantShutdown = false;
            _dormantShutdownMinutes = 30;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Supported game server types for auto-configuration
    /// </summary>
    public enum ServerType
    {
        Generic,
        Minecraft,
        SevenDaysToDie,
        Valheim,
        ArkSurvivalEvolved,
        Terraria
    }
}
