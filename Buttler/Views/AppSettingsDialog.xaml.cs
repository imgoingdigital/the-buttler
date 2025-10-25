using Buttler.Services;
using System.Diagnostics;
using System.IO;
using System;
using System.Windows;
using System.Windows.Documents;

namespace Buttler.Views
{
    public partial class AppSettingsDialog : Window
    {
        private readonly AppSettingsService _settingsService;
        public AppSettings Settings { get; private set; }

        public AppSettingsDialog()
        {
            InitializeComponent();
            _settingsService = new AppSettingsService();
            Settings = _settingsService.LoadSettings();
            LoadSettings();
        }

        private void LoadSettings()
        {
            chkStartWithWindows.IsChecked = Settings.StartWithWindows;
            chkStartMinimized.IsChecked = Settings.StartMinimized;
            chkMinimizeToTray.IsChecked = Settings.MinimizeToTray;
            chkShowTrayNotifications.IsChecked = Settings.ShowTrayNotifications;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Save settings
            Settings.StartWithWindows = chkStartWithWindows.IsChecked ?? false;
            Settings.StartMinimized = chkStartMinimized.IsChecked ?? false;
            Settings.MinimizeToTray = chkMinimizeToTray.IsChecked ?? true;
            Settings.ShowTrayNotifications = chkShowTrayNotifications.IsChecked ?? true;

            try
            {
                _settingsService.SaveSettings(Settings);
                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Failed to save settings: {ex.Message}", 
                    "Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void OpenConfigFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string buttlerFolder = Path.Combine(appDataPath, "Buttler");
                
                if (Directory.Exists(buttlerFolder))
                {
                    Process.Start("explorer.exe", buttlerFolder);
                }
                else
                {
                    MessageBox.Show("Configuration folder does not exist yet.", 
                        "Information", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open configuration folder: {ex.Message}", 
                    "Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error);
            }
        }
    }
}
