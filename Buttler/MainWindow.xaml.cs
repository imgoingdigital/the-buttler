using Buttler.ViewModels;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Buttler
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
            
            // Load application settings
            var appSettingsService = new Services.AppSettingsService();
            var appSettings = appSettingsService.LoadSettings();
            
            // Apply start minimized setting
            if (appSettings.StartMinimized)
            {
                WindowState = WindowState.Minimized;
                Hide(); // Hide from taskbar
                
                // Show tray notification if enabled
                if (appSettings.ShowTrayNotifications)
                {
                    notifyIcon.ShowBalloonTip(
                        "Buttler Started",
                        "Buttler is running in the system tray. Double-click to open.",
                        Hardcodet.Wpf.TaskbarNotification.BalloonIcon.Info);
                }
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            // Load settings to check minimize to tray preference
            var appSettingsService = new Services.AppSettingsService();
            var appSettings = appSettingsService.LoadSettings();
            
            if (appSettings.MinimizeToTray)
            {
                // Minimize to tray instead of closing
                e.Cancel = true;
                Hide();
                
                if (appSettings.ShowTrayNotifications)
                {
                    notifyIcon.ShowBalloonTip(
                        "Buttler Minimized",
                        "Buttler is still running in the tray. Right-click for options.",
                        Hardcodet.Wpf.TaskbarNotification.BalloonIcon.Info);
                }
            }
            else
            {
                // Actually close the application
                base.OnClosing(e);
            }
        }

        private void NotifyIcon_TrayMouseDoubleClick(object sender, RoutedEventArgs e)
        {
            ShowWindow_Click(sender, e);
        }

        private void ShowWindow_Click(object sender, RoutedEventArgs e)
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
        }

        private void AddServer_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel viewModel)
            {
                viewModel.AddServerCommand.Execute(null);
            }
        }

        private void DiscordSettings_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel viewModel)
            {
                viewModel.DiscordSettingsCommand.Execute(null);
            }
        }

        private void AppSettings_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Views.AppSettingsDialog
            {
                Owner = this.IsVisible ? this : null
            };

            if (dialog.ShowDialog() == true)
            {
                // Apply settings
                var settings = dialog.Settings;
                
                // Show notification if enabled
                if (settings.ShowTrayNotifications)
                {
                    notifyIcon.ShowBalloonTip("Settings Saved", "Application settings have been updated.", Hardcodet.Wpf.TaskbarNotification.BalloonIcon.Info);
                }
            }
        }

        private void StartAllServers_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel viewModel)
            {
                foreach (var server in viewModel.Servers)
                {
                    if (!server.IsRunning && server.EnableLaunching)
                    {
                        try
                        {
                            viewModel.StartServerCommand.Execute(null);
                        }
                        catch
                        {
                            // Continue with other servers
                        }
                    }
                }
                
                notifyIcon.ShowBalloonTip("Servers Starting", "All enabled servers are being started.", Hardcodet.Wpf.TaskbarNotification.BalloonIcon.Info);
            }
        }

        private void StopAllServers_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel viewModel)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to stop all running servers?",
                    "Confirm Stop All",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    foreach (var server in viewModel.Servers)
                    {
                        if (server.IsRunning && server.EnableLaunching)
                        {
                            try
                            {
                                viewModel.StopServerCommand.Execute(null);
                            }
                            catch
                            {
                                // Continue with other servers
                            }
                        }
                    }
                    
                    notifyIcon.ShowBalloonTip("Servers Stopping", "All running servers are being stopped.", Hardcodet.Wpf.TaskbarNotification.BalloonIcon.Info);
                }
            }
        }

        private async void Exit_Click(object sender, RoutedEventArgs e)
        {
            // Actually close the application
            try
            {
                await _viewModel.CleanupAsync();
            }
            catch (Exception)
            {
;
            }
            notifyIcon.Dispose();
            Application.Current.Shutdown();
        }

        private void MinimizeToTray_Click(object sender, RoutedEventArgs e)
        {
            Hide();
            
            var appSettingsService = new Services.AppSettingsService();
            var appSettings = appSettingsService.LoadSettings();
            
            if (appSettings.ShowTrayNotifications)
            {
                notifyIcon.ShowBalloonTip(
                    "Buttler Minimized",
                    "Buttler is running in the system tray. Double-click to restore.",
                    Hardcodet.Wpf.TaskbarNotification.BalloonIcon.Info);
            }
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Buttler - Game Server Manager\n\n" +
                "Version: 1.0.0\n" +
                "Platform: .NET 8 / WPF\n\n" +
                "A modern game server management tool with Discord integration.\n\n" +
                "Features:\n" +
                "• Start/Stop game servers\n" +
                "• Discord bot control\n" +
                "• Port monitoring\n" +
                "• System tray integration\n" +
                "• Multi-server support\n\n" +
                "© 2024 - Built with ❤️",
                "About Buttler",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void BotToken_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                _viewModel.DiscordBotToken = passwordBox.Password;
            }
        }
    }
}