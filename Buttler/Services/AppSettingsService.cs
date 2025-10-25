using System;
using System.IO;
using Newtonsoft.Json;
using Microsoft.Win32;

namespace Buttler.Services
{
    /// <summary>
    /// Application settings configuration
    /// </summary>
    public class AppSettings
    {
        public bool StartMinimized { get; set; } = false;
        public bool MinimizeToTray { get; set; } = true;
        public bool ShowTrayNotifications { get; set; } = true;
        public bool StartWithWindows { get; set; } = false;
    }

    /// <summary>
    /// Manages application settings persistence
    /// </summary>
    public class AppSettingsService
    {
        private readonly string _configPath;
        private const string AppName = "Buttler";

        public AppSettingsService()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string buttlerFolder = Path.Combine(appDataPath, "Buttler");
            Directory.CreateDirectory(buttlerFolder);
            _configPath = Path.Combine(buttlerFolder, "app-settings.json");
        }

        /// <summary>
        /// Save application settings
        /// </summary>
        public void SaveSettings(AppSettings settings)
        {
            try
            {
                var json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(_configPath, json);
                
                // Apply Windows startup setting
                SetWindowsStartup(settings.StartWithWindows);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save application settings: {ex.Message}");
            }
        }

        /// <summary>
        /// Load application settings
        /// </summary>
        public AppSettings LoadSettings()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    var json = File.ReadAllText(_configPath);
                    var settings = JsonConvert.DeserializeObject<AppSettings>(json);
                    return settings ?? new AppSettings();
                }
                return new AppSettings();
            }
            catch (Exception)
            {
                return new AppSettings();
            }
        }

        /// <summary>
        /// Check if settings file exists
        /// </summary>
        public bool SettingsExist()
        {
            return File.Exists(_configPath);
        }

        /// <summary>
        /// Set or remove Windows startup registry entry
        /// </summary>
        private void SetWindowsStartup(bool enable)
        {
            try
            {
                using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key == null)
                        return;

                    if (enable)
                    {
                        // Get the path to the executable
                        string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                        
                        // For .NET Core/5+, we need to use the .exe file, not the .dll
                        if (exePath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                        {
                            exePath = exePath.Replace(".dll", ".exe");
                        }
                        
                        key.SetValue(AppName, $"\"{exePath}\"");
                    }
                    else
                    {
                        key.DeleteValue(AppName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update Windows startup: {ex.Message}");
            }
        }

        /// <summary>
        /// Check if Windows startup is enabled
        /// </summary>
        public bool IsWindowsStartupEnabled()
        {
            try
            {
                using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (key == null)
                        return false;

                    return key.GetValue(AppName) != null;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
