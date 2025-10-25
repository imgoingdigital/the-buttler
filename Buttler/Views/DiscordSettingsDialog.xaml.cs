using Buttler.Services;
using System.Windows;

namespace Buttler.Views
{
    public partial class DiscordSettingsDialog : Window
    {
        private readonly DiscordConfigService _configService;
        public DiscordBotConfig Config { get; private set; }

        public DiscordSettingsDialog()
        {
            InitializeComponent();
            _configService = new DiscordConfigService();
            Config = new DiscordBotConfig();
        }

        public DiscordSettingsDialog(DiscordBotConfig existingConfig)
        {
            InitializeComponent();
            _configService = new DiscordConfigService();
            Config = existingConfig; // Use the passed config
            LoadSettings(); // Load after InitializeComponent
        }

        private void LoadSettings()
        {
            txtBotToken.Password = Config.BotToken;
            txtGuildId.Text = Config.GuildId;
            txtStatusChannelId.Text = Config.StatusChannelId;
            sliderInterval.Value = Config.StatusUpdateIntervalMinutes > 0 ? Config.StatusUpdateIntervalMinutes : 5;
            chkAutoStart.IsChecked = Config.AutoStart;
            
            // Load custom indicators
            txtRunningIndicator.Text = string.IsNullOrWhiteSpace(Config.RunningIndicator) ? "??" : Config.RunningIndicator;
            txtStoppedIndicator.Text = string.IsNullOrWhiteSpace(Config.StoppedIndicator) ? "?" : Config.StoppedIndicator;
            txtWarningIndicator.Text = string.IsNullOrWhiteSpace(Config.WarningIndicator) ? "??" : Config.WarningIndicator;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Validate bot token
            if (string.IsNullOrWhiteSpace(txtBotToken.Password))
            {
                MessageBox.Show("Bot Token is required to enable Discord bot.", 
                    "Validation Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Warning);
                txtBotToken.Focus();
                return;
            }

            // Save configuration
            Config.BotToken = txtBotToken.Password;
            Config.GuildId = txtGuildId.Text.Trim();
            Config.StatusChannelId = txtStatusChannelId.Text.Trim();
            Config.StatusUpdateIntervalMinutes = (int)sliderInterval.Value;
            Config.AutoStart = chkAutoStart.IsChecked ?? false;
            
            // Save custom indicators (with defaults if empty)
            Config.RunningIndicator = string.IsNullOrWhiteSpace(txtRunningIndicator.Text) ? "??" : txtRunningIndicator.Text.Trim();
            Config.StoppedIndicator = string.IsNullOrWhiteSpace(txtStoppedIndicator.Text) ? "?" : txtStoppedIndicator.Text.Trim();
            Config.WarningIndicator = string.IsNullOrWhiteSpace(txtWarningIndicator.Text) ? "??" : txtWarningIndicator.Text.Trim();

            try
            {
                _configService.SaveConfig(Config);
                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Failed to save configuration: {ex.Message}", 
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
    }
}
