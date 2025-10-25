using System;
using System.IO;
using Newtonsoft.Json;

namespace Buttler.Services
{
    /// <summary>
    /// Discord bot configuration settings
    /// </summary>
    public class DiscordBotConfig
    {
        public string BotToken { get; set; } = string.Empty;
        public string GuildId { get; set; } = string.Empty;
        public string StatusChannelId { get; set; } = string.Empty;
        public int StatusUpdateIntervalMinutes { get; set; } = 5;
        public bool AutoStart { get; set; } = false;
        public string RunningIndicator { get; set; } = "??";
        public string StoppedIndicator { get; set; } = "?";
        public string WarningIndicator { get; set; } = "??";
    }

    /// <summary>
    /// Manages Discord bot configuration persistence
    /// </summary>
    public class DiscordConfigService
    {
        private readonly string _configPath;

        public DiscordConfigService()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string buttlerFolder = Path.Combine(appDataPath, "Buttler");
            Directory.CreateDirectory(buttlerFolder);
            _configPath = Path.Combine(buttlerFolder, "discord-config.json");
        }

        /// <summary>
        /// Save Discord configuration
        /// </summary>
        public void SaveConfig(DiscordBotConfig config)
        {
            try
            {
                var json = JsonConvert.SerializeObject(config, Formatting.Indented);
                File.WriteAllText(_configPath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save Discord configuration: {ex.Message}");
            }
        }

        /// <summary>
        /// Load Discord configuration
        /// </summary>
        public DiscordBotConfig LoadConfig()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    var json = File.ReadAllText(_configPath);
                    var config = JsonConvert.DeserializeObject<DiscordBotConfig>(json);
                    return config ?? new DiscordBotConfig();
                }
                return new DiscordBotConfig();
            }
            catch (Exception)
            {
                return new DiscordBotConfig();
            }
        }

        /// <summary>
        /// Check if configuration exists
        /// </summary>
        public bool ConfigExists()
        {
            return File.Exists(_configPath);
        }
    }
}
