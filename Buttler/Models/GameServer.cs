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
