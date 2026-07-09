using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.IO;
using Microsoft.Win32;

namespace Papery
{
    public partial class SettingsWindow : Window
    {
        private MainWindow _overlay;
        private const string RegistryKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        private static readonly string SettingsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Kagoj");
        private static readonly string SettingsFile = Path.Combine(SettingsFolder, "settings.json");
        private const string AppName = "Kagoj";
        private bool _isInitializing = true;

        public SettingsWindow(MainWindow overlay)
        {
            InitializeComponent();
            _overlay = overlay;
            
            var config = _overlay.CurrentConfig;
            OpacitySlider.Value = _overlay.OverlayRect.Opacity;
            GrainSlider.Value = _overlay.CurrentConfig.GrainIntensity;
            ContrastSlider.Value = _overlay.CurrentConfig.ContrastCompensation;
            NightSightSlider.Value = _overlay.CurrentConfig.NightSight;
            
            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json = File.ReadAllText(SettingsFile);
                    var settings = System.Text.Json.JsonSerializer.Deserialize<SettingsData>(json);
                    if (settings != null)
                    {
                        NightSightCheckBox.IsChecked = settings.NightSightEnabled;
                    }
                    else
                    {
                        NightSightCheckBox.IsChecked = NightSightSlider.Value > 0;
                    }
                }
                else
                {
                    NightSightCheckBox.IsChecked = NightSightSlider.Value > 0;
                }
            }
            catch
            {
                NightSightCheckBox.IsChecked = NightSightSlider.Value > 0;
            }
            NightSightSlider.IsEnabled = NightSightCheckBox.IsChecked == true;
            
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, false))
            {
                if (key != null)
                {
                    var val = key.GetValue(AppName);
                    StartupCheckBox.IsChecked = val != null;
                }
            }

            _isInitializing = false;
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isInitializing || _overlay == null) return;

            if (sender == OpacitySlider)
            {
                _overlay.SetOverlayOpacity(OpacitySlider.Value);
            }
            else
            {
                var config = _overlay.CurrentConfig;
                config.GrainIntensity = GrainSlider.Value;
                config.ContrastCompensation = ContrastSlider.Value;
                config.NightSight = NightSightCheckBox.IsChecked == true ? NightSightSlider.Value : 0f;
                _overlay.RegenerateTexture();
            }

            SaveSettings();
        }

        private void NightSightCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (_isInitializing || _overlay == null) return;
            if (NightSightSlider != null) NightSightSlider.IsEnabled = true;
            _overlay.CurrentConfig.NightSight = NightSightSlider.Value;
            _overlay.RegenerateTexture();
            SaveSettings();
        }

        private void NightSightCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (_isInitializing || _overlay == null) return;
            if (NightSightSlider != null) NightSightSlider.IsEnabled = false;
            _overlay.CurrentConfig.NightSight = 0f;
            _overlay.RegenerateTexture();
            SaveSettings();
        }

        private void StartupCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            SetStartup(true);
        }

        private void StartupCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            SetStartup(false);
        }
        private void SaveSettings()
        {
            if (_isInitializing || _overlay == null) return;
            try
            {
                if (!Directory.Exists(SettingsFolder))
                {
                    Directory.CreateDirectory(SettingsFolder);
                }

                var settings = new SettingsData
                {
                    Opacity = OpacitySlider.Value,
                    GrainIntensity = GrainSlider.Value,
                    ContrastCompensation = ContrastSlider.Value,
                    NightSight = NightSightSlider.Value,
                    NightSightEnabled = NightSightCheckBox.IsChecked == true
                };

                string json = System.Text.Json.JsonSerializer.Serialize(settings, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsFile, json);
            }
            catch { }
        }
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void SetStartup(bool runOnStartup)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, true))
                {
                    if (runOnStartup)
                    {
                        string exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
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
                System.Windows.MessageBox.Show("Could not update startup registry key: " + ex.Message);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
