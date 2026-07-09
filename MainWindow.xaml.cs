using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Papery
{
    public class SettingsData
    {
        public double Opacity { get; set; } = 0.15;
        public double GrainIntensity { get; set; } = 0.5;
        public double ContrastCompensation { get; set; } = 1.0;
        public double NightSight { get; set; } = 0.0;
        public bool NightSightEnabled { get; set; } = false;
    }

    public partial class MainWindow : Window
    {
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int GWL_EXSTYLE = (-20);
        
        private static readonly string SettingsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Kagoj");
        private static readonly string SettingsFile = Path.Combine(SettingsFolder, "settings.json");

        [DllImport("user32.dll")]
        public static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        public static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;

        private System.Windows.Threading.DispatcherTimer _zOrderTimer;

        public TextureConfig CurrentConfig { get; private set; } = new TextureConfig();

        public MainWindow()
        {
            InitializeComponent();
            
            this.Left = SystemParameters.VirtualScreenLeft;
            this.Top = SystemParameters.VirtualScreenTop;
            this.Width = SystemParameters.VirtualScreenWidth;
            this.Height = SystemParameters.VirtualScreenHeight;

            LoadSettings();
            RegenerateTexture();
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json = File.ReadAllText(SettingsFile);
                    var settings = System.Text.Json.JsonSerializer.Deserialize<SettingsData>(json);
                    if (settings != null)
                    {
                        OverlayRect.Opacity = settings.Opacity;
                        CurrentConfig.GrainIntensity = settings.GrainIntensity;
                        CurrentConfig.ContrastCompensation = settings.ContrastCompensation;
                        CurrentConfig.NightSight = settings.NightSightEnabled ? settings.NightSight : 0.0;
                    }
                }
                else
                {
                    OverlayRect.Opacity = 0.15;
                }
            }
            catch
            {
                OverlayRect.Opacity = 0.15;
            }
        }

        public void RegenerateTexture()
        {
            var texture = TextureGenerator.GeneratePaperTexture(CurrentConfig);
            var brush = new ImageBrush(texture)
            {
                TileMode = TileMode.Tile,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewport = new Rect(0, 0, texture.Width, texture.Height)
            };

            OverlayRect.Fill = brush;
        }

        public void SetOverlayOpacity(double opacity)
        {
            OverlayRect.Opacity = opacity;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            int extendedStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle | WS_EX_TRANSPARENT);

            // Periodically enforce topmost Z-order to recover from fullscreen focus losses
            _zOrderTimer = new System.Windows.Threading.DispatcherTimer();
            _zOrderTimer.Interval = TimeSpan.FromSeconds(2);
            _zOrderTimer.Tick += (s, args) =>
            {
                try
                {
                    SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
                }
                catch { }
            };
            _zOrderTimer.Start();
        }
    }
}
