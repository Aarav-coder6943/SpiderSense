using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using SpiderSense.Core;

namespace SpiderSense
{
    public partial class ConfigWindow : Window
    {
        private ScreensaverSettings _settings;

        public ConfigWindow()
        {
            InitializeComponent();
            _settings = ScreensaverSettings.Load();
            LoadSettings();
        }

        private void LoadSettings()
        {
            // Select timeout
            foreach (ComboBoxItem item in TimeoutComboBox.Items)
            {
                if (item.Tag?.ToString() == _settings.IdleTimeoutMinutes.ToString())
                {
                    item.IsSelected = true;
                    break;
                }
            }

            ThemeComboBox.SelectedIndex = _settings.Theme switch
            {
                Theme.SpiderSense => 0,
                Theme.DarkHud => 1,
                Theme.MinimalWeb => 2,
                _ => 0
            };

            AnimationComboBox.SelectedIndex = _settings.AnimationLevel switch
            {
                AnimationLevel.Low => 0,
                AnimationLevel.Medium => 1,
                AnimationLevel.High => 2,
                _ => 1
            };

            MultiMonitorComboBox.SelectedIndex = _settings.MultiMonitorMode switch
            {
                MultiMonitorMode.SameAnimation => 0,
                MultiMonitorMode.IndependentAnimation => 1,
                _ => 0
            };

            SpiderEventsToggle.IsChecked = _settings.SpiderEventsEnabled;
            WebEffectsToggle.IsChecked = _settings.WebEffectsEnabled;
            HudToggle.IsChecked = _settings.HudEnabled;
            SoundToggle.IsChecked = _settings.SoundEnabled;
        }

        private void SaveSettings()
        {
            // Save timeout
            if (TimeoutComboBox.SelectedItem is ComboBoxItem timeoutItem &&
                int.TryParse(timeoutItem.Tag?.ToString(), out int minutes))
            {
                _settings.IdleTimeoutMinutes = minutes;
            }

            _settings.Theme = ThemeComboBox.SelectedIndex switch
            {
                0 => Theme.SpiderSense,
                1 => Theme.DarkHud,
                2 => Theme.MinimalWeb,
                _ => Theme.SpiderSense
            };

            _settings.AnimationLevel = AnimationComboBox.SelectedIndex switch
            {
                0 => AnimationLevel.Low,
                1 => AnimationLevel.Medium,
                2 => AnimationLevel.High,
                _ => AnimationLevel.Medium
            };

            _settings.MultiMonitorMode = MultiMonitorComboBox.SelectedIndex switch
            {
                0 => MultiMonitorMode.SameAnimation,
                1 => MultiMonitorMode.IndependentAnimation,
                _ => MultiMonitorMode.SameAnimation
            };

            _settings.SpiderEventsEnabled = SpiderEventsToggle.IsChecked ?? true;
            _settings.WebEffectsEnabled = WebEffectsToggle.IsChecked ?? true;
            _settings.HudEnabled = HudToggle.IsChecked ?? true;
            _settings.SoundEnabled = SoundToggle.IsChecked ?? false;

            _settings.Save();

            // Also update the Windows registry timeout
            try
            {
                int timeoutSeconds = _settings.IdleTimeoutMinutes * 60;
                var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", true);
                if (key != null)
                {
                    key.SetValue("ScreenSaveTimeOut", timeoutSeconds.ToString());
                    key.Close();
                }
            }
            catch
            {
                // Registry write may fail without admin - that's okay
            }
        }

        private void OnSaveClick(object sender, RoutedEventArgs e)
        {
            SaveSettings();
            MessageBox.Show("Settings saved! The idle timeout will take effect after the next screen saver activation.",
                "SpiderSense", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void OnTestClick(object sender, RoutedEventArgs e)
        {
            SaveSettings();
            try
            {
                string exePath = AppContext.BaseDirectory;
                string scrFile = System.IO.Path.Combine(exePath, "SpiderSense.scr");
                if (System.IO.File.Exists(scrFile))
                {
                    Process.Start(new ProcessStartInfo { FileName = scrFile, Arguments = "/d", UseShellExecute = true });
                }
                else
                {
                    string sysPath = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                        "System32", "SpiderSense.scr");
                    Process.Start(new ProcessStartInfo { FileName = sysPath, Arguments = "/d", UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not launch preview: {ex.Message}", "SpiderSense",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
