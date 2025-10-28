using Buttler.Models;
using Buttler.Services;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace Buttler.Views
{
    public partial class AddServerDialog : Window
    {
        public GameServer? Server { get; private set; }
        private readonly bool _isEditMode;
        private readonly PortMonitoringService _portMonitor;

        public AddServerDialog()
        {
            InitializeComponent();
            _isEditMode = false;
            _portMonitor = new PortMonitoringService();
            Title = "Add Server";
            
            InitializeServerTypes();
            UpdatePortFieldsVisibility();
            UpdateLaunchingFieldsVisibility();
            Update7DtdFieldsVisibility();
        }

        public AddServerDialog(GameServer existingServer) : this()
        {
            _isEditMode = true;
            Title = "Edit Server";
            Server = existingServer;

            // Populate fields
            txtName.Text = existingServer.Name;
            txtExecutablePath.Text = existingServer.ExecutablePath;
            txtArguments.Text = existingServer.Arguments;
            txtWorkingDirectory.Text = existingServer.WorkingDirectory;
            cmbServerType.SelectedItem = existingServer.ServerType;
            chkEnableLaunching.IsChecked = existingServer.EnableLaunching;
            chkDiscordReporting.IsChecked = existingServer.EnableDiscordReporting;
            txtServerPassword.Password = existingServer.ServerPassword ?? string.Empty;
            chkUsePortMonitoring.IsChecked = existingServer.UsePortMonitoring;
            txtServerPort.Text = existingServer.ServerPort?.ToString() ?? string.Empty;
            txtPublicIp.Text = existingServer.PublicIp ?? string.Empty;
            txtDomainName.Text = existingServer.DomainName ?? string.Empty;

            // Populate 7DTD-specific fields
            txtServerName.Text = existingServer.ServerName ?? string.Empty;
            txtServerDescription.Text = existingServer.ServerDescription ?? string.Empty;
            txtServerWebsite.Text = existingServer.ServerWebsiteURL ?? string.Empty;
            txtRegion.Text = existingServer.Region ?? string.Empty;
            txtGameWorld.Text = existingServer.GameWorld ?? string.Empty;
            txtGameDifficulty.Text = existingServer.GameDifficulty ?? string.Empty;

            // Populate telnet/RCON fields
            chkTelnetEnabled.IsChecked = existingServer.RconEnabled;
            txtRconHost.Text = existingServer.RconHost ?? string.Empty;
            txtRconPort.Text = existingServer.RconPort?.ToString() ?? string.Empty;
            txtRconPassword.Password = existingServer.RconPassword ?? string.Empty;
 
            Update7DtdFieldsVisibility();
        }

        private void InitializeServerTypes()
        {
            cmbServerType.ItemsSource = Enum.GetValues(typeof(ServerType)).Cast<ServerType>();
            cmbServerType.SelectedItem = ServerType.Generic;
        }

        private void BrowseExecutable_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Executable",
                Filter = "Executable Files (*.exe;*.bat;*.cmd)|*.exe;*.bat;*.cmd|All Files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                txtExecutablePath.Text = dialog.FileName;

                // Auto-fill working directory if empty
                if (string.IsNullOrWhiteSpace(txtWorkingDirectory.Text))
                {
                    var dir = Path.GetDirectoryName(dialog.FileName);
                    if (dir != null)
                    {
                        txtWorkingDirectory.Text = dir;
                        TryLoad7DtdConfigFromDirectory(dir);
                    }
                }

                // Auto-detect server type from executable name
                AutoDetectServerType(dialog.FileName);
            }
        }

        private void BrowseWorkingDirectory_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select any file in the working directory folder",
                Filter = "All Files (*.*)|*.*",
                CheckFileExists = false,
                CheckPathExists = true
            };

            if (!string.IsNullOrWhiteSpace(txtWorkingDirectory.Text) && 
                Directory.Exists(txtWorkingDirectory.Text))
            {
                dialog.InitialDirectory = txtWorkingDirectory.Text;
            }

            if (dialog.ShowDialog() == true)
            {
                var directory = Path.GetDirectoryName(dialog.FileName);
                if (!string.IsNullOrEmpty(directory))
                {
                    txtWorkingDirectory.Text = directory;
 
                    // If server type is 7DTD, try to read serverconfig.xml (use central loader)
                    if ((cmbServerType.SelectedItem is ServerType st) && st == ServerType.SevenDaysToDie)
                    {
                        TryLoad7DtdConfigFromDirectory(directory);
                    }
                }
            }
        }

        private void ServerType_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (chkUsePortMonitoring.IsChecked == true && cmbServerType.SelectedItem != null)
            {
                // Try to auto-detect port when server type changes
                TryAutoDetectPort();
            }

            Update7DtdFieldsVisibility();

            // If switched to 7DTD and working directory set, try to load config
            if ((cmbServerType.SelectedItem is ServerType st) && st == ServerType.SevenDaysToDie)
            {
                TryLoad7DtdConfigFromDirectory(txtWorkingDirectory.Text);
            }
        }

        private void EnableLaunching_Changed(object sender, RoutedEventArgs e)
        {
            UpdateLaunchingFieldsVisibility();
        }

        private void UsePortMonitoring_Changed(object sender, RoutedEventArgs e)
        {
            UpdatePortFieldsVisibility();
            
            if (chkUsePortMonitoring.IsChecked == true)
            {
                TryAutoDetectPort();
            }
        }

        private void UpdatePortFieldsVisibility()
        {
            var isVisible = chkUsePortMonitoring.IsChecked == true;
            pnlPortConfig.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
            pnlNetworkTesting.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
        }

        private void UpdateLaunchingFieldsVisibility()
        {
            // If launching is disabled, hide executable/argument/working directory fields
            var isLaunchingEnabled = chkEnableLaunching.IsChecked == true;
            
            pnlExecutablePath.Visibility = isLaunchingEnabled ? Visibility.Visible : Visibility.Collapsed;
            pnlArguments.Visibility = isLaunchingEnabled ? Visibility.Visible : Visibility.Collapsed;
            pnlWorkingDirectory.Visibility = isLaunchingEnabled ? Visibility.Visible : Visibility.Collapsed;
            
            if (!isLaunchingEnabled)
            {
                // Enable port monitoring by default for monitor-only mode
                chkUsePortMonitoring.IsChecked = true;
            }
        }

        private void Update7DtdFieldsVisibility()
        {
            var is7dtd = (cmbServerType.SelectedItem is ServerType st) && st == ServerType.SevenDaysToDie;
            var vis = is7dtd ? Visibility.Visible : Visibility.Collapsed;

            lbl7dtdHeader.Visibility = vis;
            lblServerName.Visibility = vis;
            txtServerName.Visibility = vis;
            lblServerDescription.Visibility = vis;
            txtServerDescription.Visibility = vis;
            lblServerWebsite.Visibility = vis;
            txtServerWebsite.Visibility = vis;
            lblRegion.Visibility = vis;
            txtRegion.Visibility = vis;
            lblGameWorld.Visibility = vis;
            txtGameWorld.Visibility = vis;
            lblGameDifficulty.Visibility = vis;
            txtGameDifficulty.Visibility = vis;

            // Telnet/RCON options panel visibility
            pnlTelnetOptions.Visibility = vis;
        }

        private void AutoDetectPort_Click(object sender, RoutedEventArgs e)
        {
            TryAutoDetectPort();
        }

        private async void AutoDetectPublicIp_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            if (button != null)
            {
                button.IsEnabled = false;
                button.Content = "Detecting...";
            }

            try
            {
                var publicIp = await _portMonitor.GetPublicIpAsync();
                if (!string.IsNullOrEmpty(publicIp))
                {
                    txtPublicIp.Text = publicIp;
                    MessageBox.Show($"Public IP detected: {publicIp}", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Could not detect public IP. Please enter manually.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error detecting public IP: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (button != null)
                {
                    button.IsEnabled = true;
                    button.Content = "Auto-Detect";
                }
            }
        }

        private void TryAutoDetectPort()
        {
            if (string.IsNullOrWhiteSpace(txtWorkingDirectory.Text))
            {
                MessageBox.Show("Please set the working directory first to use auto-detection.\n\n" +
                               "If you don't have an executable path, you can point the working directory " +
                               "to the folder containing your server config files (e.g., server.properties).", 
                               "Working Directory Required", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!Directory.Exists(txtWorkingDirectory.Text))
            {
                MessageBox.Show("The working directory does not exist. Please enter a valid directory path.", 
                               "Invalid Directory", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var tempServer = new GameServer
            {
                WorkingDirectory = txtWorkingDirectory.Text,
                ServerType = (ServerType)(cmbServerType.SelectedItem ?? ServerType.Generic)
            };

            var port = _portMonitor.DetectPortFromConfig(tempServer);
            if (port.HasValue)
            {
                txtServerPort.Text = port.Value.ToString();
                MessageBox.Show($"Port {port.Value} detected from configuration!", "Success", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Could not auto-detect port from config files.\n\n" +
                               $"Looking for:\n" +
                               $"• Minecraft: server.properties (server-port=)\n" +
                               $"• 7 Days to Die: serverconfig.xml (ServerPort)\n\n" +
                               "Please enter the port manually.", "Port Not Found", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AutoDetectServerType(string executablePath)
        {
            var fileName = Path.GetFileName(executablePath).ToLower();
            
            if (fileName.Contains("java") || fileName.Contains("minecraft"))
            {
                cmbServerType.SelectedItem = ServerType.Minecraft;
                chkUsePortMonitoring.IsChecked = true;
            }
            else if (fileName.Contains("7day") || fileName.Contains("7dtd"))
            {
                cmbServerType.SelectedItem = ServerType.SevenDaysToDie;
                chkUsePortMonitoring.IsChecked = true;
            }
            else if (fileName.Contains("valheim"))
            {
                cmbServerType.SelectedItem = ServerType.Valheim;
            }
            else if (fileName.Contains("ark"))
            {
                cmbServerType.SelectedItem = ServerType.ArkSurvivalEvolved;
            }
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a server name.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }

            // Only validate executable if launching is enabled
            if (chkEnableLaunching.IsChecked == true)
            {
                if (string.IsNullOrWhiteSpace(txtExecutablePath.Text))
                {
                    MessageBox.Show("Please select an executable.\n\nIf you don't want to launch the server, uncheck 'Enable Launching' to use monitor-only mode.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtExecutablePath.Focus();
                    return;
                }

                if (!File.Exists(txtExecutablePath.Text))
                {
                    MessageBox.Show("The specified executable does not exist.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtExecutablePath.Focus();
                    return;
                }
            }
            else
            {
                // Monitor-only mode requires port monitoring
                if (chkUsePortMonitoring.IsChecked != true)
                {
                    MessageBox.Show("Monitor-only mode requires port-based monitoring to be enabled.\n\n" +
                                   "Buttler needs a way to detect if the server is running.", "Port Monitoring Required", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    chkUsePortMonitoring.Focus();
                    return;
                }
            }

            // Validate port if monitoring enabled
            if (chkUsePortMonitoring.IsChecked == true)
            {
                if (string.IsNullOrWhiteSpace(txtServerPort.Text) || 
                    !int.TryParse(txtServerPort.Text, out var port) || 
                    port < 1 || port > 65535)
                {
                    MessageBox.Show("Please enter a valid port number (1-65535).\n\n" +
                                   "You can use the 'Auto-Detect' button to read the port from your server configuration.", "Port Required", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtServerPort.Focus();
                    return;
                }
            }

            // Create or update server
            if (_isEditMode && Server != null)
            {
                Server.Name = txtName.Text.Trim();
                Server.ExecutablePath = txtExecutablePath.Text.Trim();
                Server.Arguments = txtArguments.Text.Trim();
                Server.WorkingDirectory = txtWorkingDirectory.Text.Trim();
                Server.ServerType = (ServerType)(cmbServerType.SelectedItem ?? ServerType.Generic);
                Server.EnableLaunching = chkEnableLaunching.IsChecked == true;
                Server.EnableDiscordReporting = chkDiscordReporting.IsChecked == true;
                Server.ServerPassword = txtServerPassword.Password;
                Server.UsePortMonitoring = chkUsePortMonitoring.IsChecked == true;
                Server.ServerPort = int.TryParse(txtServerPort.Text, out var p) ? p : null;
                Server.PublicIp = txtPublicIp.Text.Trim();
                Server.DomainName = txtDomainName.Text.Trim();
                // Save 7DTD specific fields if applicable
                if (Server.ServerType == ServerType.SevenDaysToDie)
                {
                    Server.ServerName = txtServerName.Text.Trim();
                    Server.ServerDescription = txtServerDescription.Text.Trim();
                    Server.ServerWebsiteURL = txtServerWebsite.Text.Trim();
                    Server.Region = txtRegion.Text.Trim();
                    Server.GameWorld = txtGameWorld.Text.Trim();
                    Server.GameDifficulty = txtGameDifficulty.Text.Trim();
                }

                // Save RCON/telnet fields
                Server.RconEnabled = chkTelnetEnabled.IsChecked == true;
                Server.RconHost = txtRconHost.Text.Trim();
                Server.RconPort = int.TryParse(txtRconPort.Text, out var rconPort) ? rconPort : null;
                Server.RconPassword = txtRconPassword.Password;
            }
            else
            {
                Server = new GameServer(
                    txtName.Text.Trim(),
                    txtExecutablePath.Text.Trim(),
                    txtArguments.Text.Trim(),
                    txtWorkingDirectory.Text.Trim()
                )
                {
                    ServerType = (ServerType)(cmbServerType.SelectedItem ?? ServerType.Generic),
                    EnableLaunching = chkEnableLaunching.IsChecked == true,
                    EnableDiscordReporting = chkDiscordReporting.IsChecked == true,
                    ServerPassword = txtServerPassword.Password,
                    UsePortMonitoring = chkUsePortMonitoring.IsChecked == true,
                    ServerPort = int.TryParse(txtServerPort.Text, out var p) ? p : null,
                    PublicIp = txtPublicIp.Text.Trim(),
                    DomainName = txtDomainName.Text.Trim()
                };

                // If 7DTD, populate extra fields
                if (Server.ServerType == ServerType.SevenDaysToDie)
                {
                    Server.ServerName = txtServerName.Text.Trim();
                    Server.ServerDescription = txtServerDescription.Text.Trim();
                    Server.ServerWebsiteURL = txtServerWebsite.Text.Trim();
                    Server.Region = txtRegion.Text.Trim();
                    Server.GameWorld = txtGameWorld.Text.Trim();
                    Server.GameDifficulty = txtGameDifficulty.Text.Trim();
                }

                // Telnet/RCON fields
                Server.RconEnabled = chkTelnetEnabled.IsChecked == true;
                Server.RconHost = txtRconHost.Text.Trim();
                Server.RconPort = int.TryParse(txtRconPort.Text, out var rconPort) ? rconPort : null;
                Server.RconPassword = txtRconPassword.Password;
             }

             DialogResult = true;
             Close();
         }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void TryLoad7DtdConfigFromDirectory(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
                return;

            if ((cmbServerType.SelectedItem is ServerType st) && st == ServerType.SevenDaysToDie)
            {
                var cfg = new PortMonitoringService().ReadSevenDaysToDieConfig(directory);
                if (cfg != null)
                {
                    txtServerName.Text = cfg.ServerName ?? string.Empty;
                    txtServerDescription.Text = cfg.ServerDescription ?? string.Empty;
                    txtServerWebsite.Text = cfg.ServerWebsiteURL ?? string.Empty;
                    txtRegion.Text = cfg.Region ?? string.Empty;
                    txtGameWorld.Text = cfg.GameWorld ?? string.Empty;
                    txtGameDifficulty.Text = cfg.GameDifficulty ?? string.Empty;

                    // Populate telnet entries if present
                    chkTelnetEnabled.IsChecked = cfg.TelnetEnabled;
                    // leave host editable; do not overwrite if already set
                    if (string.IsNullOrWhiteSpace(txtRconHost.Text))
                        txtRconHost.Text = string.Empty;
                    if (cfg.TelnetPort.HasValue)
                        txtRconPort.Text = cfg.TelnetPort.Value.ToString();
                    txtRconPassword.Password = cfg.TelnetPassword ?? string.Empty;

                    MessageBox.Show("Loaded 7 Days to Die configuration from serverconfig.xml", "Config Loaded", MessageBoxButton.OK, MessageBoxImage.Information);
                 }
             }
         }

        private async void TestTelnetList_Click(object sender, RoutedEventArgs e)
        {
            var host = txtRconHost.Text.Trim();
            if (!int.TryParse(txtRconPort.Text.Trim(), out var port))
            {
                MessageBox.Show("Please enter a valid telnet port.", "Invalid Port", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var server = new GameServer
            {
                RconEnabled = chkTelnetEnabled.IsChecked == true,
                RconHost = host,
                RconPort = port,
                RconPassword = txtRconPassword.Password
            };

            try
            {
                var svc = new PortMonitoringService();
                var resp = await svc.SendRconCommandAsync(server, string.IsNullOrWhiteSpace(server.RconPlayerListCommand) ? "listplayers" : server.RconPlayerListCommand, 5);
                if (string.IsNullOrWhiteSpace(resp))
                {
                    MessageBox.Show("No response received (timeout or connection failed).", "Telnet Test", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show(resp, "Telnet listplayers response", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error testing telnet: {ex.Message}", "Telnet Test", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void TestTelnetShutdown_Click(object sender, RoutedEventArgs e)
        {
            var host = txtRconHost.Text.Trim();
            if (!int.TryParse(txtRconPort.Text.Trim(), out var port))
            {
                MessageBox.Show("Please enter a valid telnet port.", "Invalid Port", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var server = new GameServer
            {
                RconEnabled = chkTelnetEnabled.IsChecked == true,
                RconHost = host,
                RconPort = port,
                RconPassword = txtRconPassword.Password
            };

            try
            {
                var svc = new PortMonitoringService();
                var resp = await svc.SendRconCommandAsync(server, "shutdown", 5);
                if (string.IsNullOrWhiteSpace(resp))
                {
                    MessageBox.Show("No response received (timeout or connection failed). Server may still be running.", "Telnet Shutdown", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show(resp, "Telnet shutdown response", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error testing telnet shutdown: {ex.Message}", "Telnet Shutdown", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
