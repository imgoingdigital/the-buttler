using Buttler.Models;
using Buttler.Services;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Buttler.ViewModels
{
    /// <summary>
    /// Main ViewModel for the application
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly GameServerManager _serverManager;
        private readonly DiscordBotService _discordBot;
        private readonly DiscordConfigService _discordConfigService;
        private readonly DispatcherTimer _statusTimer;

        private ObservableCollection<GameServer> _servers;
        private GameServer? _selectedServer;
        private string _logText;
        private bool _discordBotEnabled;
        private string _discordBotToken;
        private string _discordGuildId;
        private string _discordStatusChannelId;
        private bool _isStartEnabled;
        private bool _isStopEnabled;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<GameServer> Servers
        {
            get => _servers;
            set { _servers = value; OnPropertyChanged(); }
        }

        public GameServer? SelectedServer
        {
            get => _selectedServer;
            set 
            { 
                _selectedServer = value; 
                OnPropertyChanged();
                UpdateButtonStates();
            }
        }

        public string LogText
        {
            get => _logText;
            set { _logText = value; OnPropertyChanged(); }
        }

        public bool DiscordBotEnabled
        {
            get => _discordBotEnabled;
            set 
            { 
                _discordBotEnabled = value; 
                OnPropertyChanged();
                _ = ToggleDiscordBotAsync();
            }
        }

        public string DiscordBotToken
        {
            get => _discordBotToken;
            set { _discordBotToken = value; OnPropertyChanged(); }
        }

        public string DiscordGuildId
        {
            get => _discordGuildId;
            set { _discordGuildId = value; OnPropertyChanged(); }
        }

        public string DiscordStatusChannelId
        {
            get => _discordStatusChannelId;
            set 
            { 
                _discordStatusChannelId = value; 
                OnPropertyChanged();
                UpdateDiscordStatusChannel();
            }
        }

        public bool IsStartEnabled
        {
            get => _isStartEnabled;
            set { _isStartEnabled = value; OnPropertyChanged(); }
        }

        public bool IsStopEnabled
        {
            get => _isStopEnabled;
            set { _isStopEnabled = value; OnPropertyChanged(); }
        }

        public IRelayCommand AddServerCommand { get; }
        public IRelayCommand EditServerCommand { get; }
        public IRelayCommand RemoveServerCommand { get; }
        public IRelayCommand StartServerCommand { get; }
        public IRelayCommand StopServerCommand { get; }
        public IRelayCommand DiscordSettingsCommand { get; }

        public MainViewModel()
        {
            _servers = new ObservableCollection<GameServer>();
            _logText = string.Empty;
            _discordBotToken = string.Empty;
            _discordGuildId = string.Empty;
            _discordStatusChannelId = string.Empty;

            _serverManager = new GameServerManager();
            _discordBot = new DiscordBotService(_serverManager);
            _discordConfigService = new DiscordConfigService();

            // Subscribe to events
            _serverManager.ServerStarted += OnServerStarted;
            _serverManager.ServerStopped += OnServerStopped;
            _serverManager.LogMessage += OnLogMessage;
            _serverManager.ErrorOccurred += OnErrorOccurred;
            _discordBot.LogMessage += OnLogMessage;

            // Setup commands
            AddServerCommand = new RelayCommand(AddServer);
            EditServerCommand = new RelayCommand(EditServer);
            RemoveServerCommand = new RelayCommand(RemoveServer);
            StartServerCommand = new RelayCommand(StartServer);
            StopServerCommand = new RelayCommand(StopServer);
            DiscordSettingsCommand = new RelayCommand(OpenDiscordSettings);

            // Setup status timer
            _statusTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            _statusTimer.Tick += OnStatusTimerTick;
            _statusTimer.Start();

            // Load servers
            RefreshServers();
            
            // Load Discord config
            LoadDiscordConfig();
            
            AddLog("Application started.");
        }

        private void AddServer()
        {
            var dialog = new Views.AddServerDialog
            {
                Owner = Application.Current.MainWindow?.IsVisible == true ? Application.Current.MainWindow : null
            };

            if (dialog.ShowDialog() == true && dialog.Server != null)
            {
                try
                {
                    _serverManager.RegisterServer(dialog.Server);
                    RefreshServers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add server: {ex.Message}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditServer()
        {
            if (SelectedServer == null)
                return;

            var dialog = new Views.AddServerDialog(SelectedServer)
            {
                Owner = Application.Current.MainWindow?.IsVisible == true ? Application.Current.MainWindow : null
            };

            if (dialog.ShowDialog() == true && dialog.Server != null)
            {
                try
                {
                    _serverManager.UpdateServer(dialog.Server);
                    RefreshServers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update server: {ex.Message}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RemoveServer()
        {
            if (SelectedServer == null)
                return;

            var result = MessageBox.Show(
                $"Are you sure you want to remove '{SelectedServer.Name}'?",
                "Confirm Remove",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _serverManager.UnregisterServer(SelectedServer.Id);
                    RefreshServers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to remove server: {ex.Message}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void StartServer()
        {
            if (SelectedServer == null)
                return;

            try
            {
                _serverManager.StartServer(SelectedServer.Id);
                RefreshServers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start server: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StopServer()
        {
            if (SelectedServer == null)
                return;

            try
            {
                _serverManager.StopServer(SelectedServer.Id);
                RefreshServers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to stop server: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ToggleDiscordBotAsync()
        {
            try
            {
                if (DiscordBotEnabled)
                {
                    if (string.IsNullOrWhiteSpace(DiscordBotToken))
                    {
                        MessageBox.Show("Please enter a Discord bot token.", "Error", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        DiscordBotEnabled = false;
                        return;
                    }

                    ulong? guildId = null;
                    if (!string.IsNullOrWhiteSpace(DiscordGuildId) && 
                        ulong.TryParse(DiscordGuildId, out var parsedGuildId))
                    {
                    guildId = parsedGuildId;
                    }

                    await _discordBot.StartAsync(DiscordBotToken, guildId);
                    
                    // Set status channel if provided
                    UpdateDiscordStatusChannel();
                    
                    // Save enabled state
                    SaveDiscordEnabledState(true);
                }
                else
                {
                    await _discordBot.StopAsync();
                    
                    // Save disabled state
                    SaveDiscordEnabledState(false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Discord bot error: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                DiscordBotEnabled = false;
            }
        }

        private void SaveDiscordEnabledState(bool enabled)
        {
            try
            {
                var config = _discordConfigService.LoadConfig();
                config.AutoStart = enabled;
                _discordConfigService.SaveConfig(config);
            }
            catch (Exception ex)
            {
                AddLog($"Failed to save Discord enabled state: {ex.Message}");
            }
        }

        private void UpdateDiscordStatusChannel()
        {
            if (_discordBot.IsRunning && 
                !string.IsNullOrWhiteSpace(DiscordStatusChannelId) && 
                ulong.TryParse(DiscordStatusChannelId, out var channelId))
            {
                _discordBot.StatusChannelId = channelId;
                AddLog($"Discord status channel set to: {channelId}");
            }
        }

        private void LoadDiscordConfig()
        {
            try
            {
                var config = _discordConfigService.LoadConfig();
                DiscordBotToken = config.BotToken;
                DiscordGuildId = config.GuildId;
                DiscordStatusChannelId = config.StatusChannelId;
                
                if (config.StatusUpdateIntervalMinutes > 0)
                {
                    _discordBot.StatusUpdateIntervalMinutes = config.StatusUpdateIntervalMinutes;
                }

                if (!string.IsNullOrWhiteSpace(config.BotToken))
                {
                    AddLog("Discord configuration loaded from saved settings.");
                    
                    // Auto-start Discord bot if enabled
                    if (config.AutoStart)
                    {
                        AddLog("Auto-starting Discord bot...");
                        DiscordBotEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                AddLog($"Failed to load Discord configuration: {ex.Message}");
            }
        }

        private void OpenDiscordSettings()
        {
            // Load the full config including auto-start and indicators
            var config = _discordConfigService.LoadConfig();
            
            // Update with current runtime values
            config.BotToken = DiscordBotToken;
            config.GuildId = DiscordGuildId;
            config.StatusChannelId = DiscordStatusChannelId;
            config.StatusUpdateIntervalMinutes = _discordBot.StatusUpdateIntervalMinutes;

            var dialog = new Views.DiscordSettingsDialog(config)
            {
                Owner = Application.Current.MainWindow?.IsVisible == true ? Application.Current.MainWindow : null
            };

            if (dialog.ShowDialog() == true)
            {
                // Apply new settings
                DiscordBotToken = dialog.Config.BotToken;
                DiscordGuildId = dialog.Config.GuildId;
                DiscordStatusChannelId = dialog.Config.StatusChannelId;
                _discordBot.StatusUpdateIntervalMinutes = dialog.Config.StatusUpdateIntervalMinutes;

                AddLog("Discord settings saved successfully.");

                // Prompt to enable/restart bot if not already enabled
                if (!DiscordBotEnabled && !string.IsNullOrWhiteSpace(DiscordBotToken))
                {
                    var result = MessageBox.Show(
                        "Discord settings saved. Would you like to enable the Discord bot now?",
                        "Enable Discord Bot",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        DiscordBotEnabled = true;
                    }
                }
                else if (DiscordBotEnabled)
                {
                    // If bot is already running, prompt to restart
                    var result = MessageBox.Show(
                        "Discord bot is currently running. Restart bot to apply new settings?",
                        "Restart Discord Bot",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        DiscordBotEnabled = false;
                        Application.Current.Dispatcher.InvokeAsync(async () =>
                        {
                            await Task.Delay(1000);
                            DiscordBotEnabled = true;
                        });
                    }
                }
            }
        }

        private void RefreshServers()
        {
            var selectedId = SelectedServer?.Id;
            Servers.Clear();
            foreach (var server in _serverManager.Servers)
            {
                Servers.Add(server);
            }

            if (selectedId != null)
            {
                SelectedServer = Servers.FirstOrDefault(s => s.Id == selectedId);
            }

            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            // Start button: enabled if server is not running AND launching is enabled
            IsStartEnabled = SelectedServer != null && 
                           !SelectedServer.IsRunning && 
                           SelectedServer.EnableLaunching;
            
            // Stop button: enabled if server is running AND launching is enabled
            IsStopEnabled = SelectedServer != null && 
                          SelectedServer.IsRunning && 
                          SelectedServer.EnableLaunching;
        }

        private void OnStatusTimerTick(object? sender, EventArgs e)
        {
            _ = CheckServerStatusAsync();
        }

        private async Task CheckServerStatusAsync()
        {
            await _serverManager.CheckServerStatusAsync();
            RefreshServers();
        }

        private void OnServerStarted(object? sender, GameServer server)
        {
            Application.Current.Dispatcher.Invoke(() => RefreshServers());
        }

        private void OnServerStopped(object? sender, GameServer server)
        {
            Application.Current.Dispatcher.Invoke(() => RefreshServers());
        }

        private void OnLogMessage(object? sender, string message)
        {
            Application.Current.Dispatcher.Invoke(() => AddLog(message));
        }

        private void OnErrorOccurred(object? sender, string message)
        {
            Application.Current.Dispatcher.Invoke(() => 
                MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error));
        }

        private void AddLog(string message)
        {
            LogText += message + Environment.NewLine;
        }

        public async Task CleanupAsync()
        {
            _statusTimer.Stop();
            if (_discordBot.IsRunning)
            {
                await _discordBot.StopAsync();
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
