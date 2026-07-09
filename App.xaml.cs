using System;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using Microsoft.Win32;
using Application = System.Windows.Application;

namespace Papery
{
    public partial class App : Application
    {
        private NotifyIcon _notifyIcon;
        private MainWindow _overlayWindow;
        private SettingsWindow _settingsWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            // Register global exception handlers
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                base.OnStartup(e);

                _overlayWindow = new MainWindow();
                _overlayWindow.Show();
                
                OpenSettings();

                Icon? appIcon = null;
                try
                {
                    appIcon = Icon.ExtractAssociatedIcon(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
                }
                catch
                {
                    appIcon = SystemIcons.Application;
                }

                // Initialize NotifyIcon
                _notifyIcon = new NotifyIcon
                {
                    Icon = appIcon,
                    Visible = true,
                    Text = "Kagoj"
                };

                // Set up context menu
                var contextMenu = new ContextMenuStrip();
                var settingsItem = new ToolStripMenuItem("Settings...");
                settingsItem.Click += (s, args) => OpenSettings();
                
                var exitItem = new ToolStripMenuItem("Exit");
                exitItem.Click += (s, args) => 
                {
                    if (_notifyIcon != null)
                    {
                        _notifyIcon.Visible = false;
                        _notifyIcon.Dispose();
                    }
                    Environment.Exit(0);
                };

                contextMenu.Items.Add(settingsItem);
                contextMenu.Items.Add(new ToolStripSeparator());
                contextMenu.Items.Add(exitItem);

                _notifyIcon.ContextMenuStrip = contextMenu;
                _notifyIcon.DoubleClick += (s, args) => OpenSettings();
            }
            catch (Exception ex)
            {
                System.IO.File.WriteAllText(@"d:\Papery\crash.txt", ex.ToString());
                Environment.Exit(1);
            }
        }

        private void OpenSettings()
        {
            if (_settingsWindow == null || !_settingsWindow.IsLoaded)
            {
                _settingsWindow = new SettingsWindow(_overlayWindow);
                _settingsWindow.Show();
            }
            else
            {
                if (_settingsWindow.WindowState == WindowState.Minimized)
                    _settingsWindow.WindowState = WindowState.Normal;
                _settingsWindow.Activate();
            }
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogGlobalCrash(e.Exception);
            e.Handled = true; // prevent immediate crash
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogGlobalCrash(ex);
            }
        }

        private void LogGlobalCrash(Exception ex)
        {
            try
            {
                string crashPath = @"d:\Papery\global_crash.txt";
                string content = $"[{DateTime.Now}] Global Crash Log:\n{ex.ToString()}\n\n";
                System.IO.File.AppendAllText(crashPath, content);
            }
            catch { }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
            }
            base.OnExit(e);
        }
    }
}
