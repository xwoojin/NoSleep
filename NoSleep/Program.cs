using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace NoSleep
{
    internal static class Program
    {
        private static Mutex? _mutex;

        [STAThread]
        static void Main()
        {
            // Prevent multiple instances of the application
            const string appName = "NoSleep_UniqueMutexName";
            _mutex = new Mutex(true, appName, out bool createdNew);

            if (!createdNew)
            {
                return;
            }

            ApplicationConfiguration.Initialize();
            // Run with ApplicationContext instead of a Form to stay hidden from the taskbar
            Application.Run(new NoSleepContext());
        }
    }

    public class NoSleepContext : ApplicationContext
    {
        private readonly NotifyIcon _trayIcon;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly ToolStripMenuItem _startupMenuItem;

        private const string AppRegistryName = "NoSleep";
        private const string RunRegistryKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

        // Win32 API for simulating keystrokes
        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        private const byte VK_F15 = 0x7E;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        public NoSleepContext()
        {
            // Set up context menu items
            _startupMenuItem = new ToolStripMenuItem("Start with Windows")
            {
                CheckOnClick = true,
                Checked = IsStartupEnabled()
            };
            _startupMenuItem.Click += OnToggleStartup;

            var exitMenuItem = new ToolStripMenuItem("Exit");
            exitMenuItem.Click += OnExit;

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add(_startupMenuItem);
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add(exitMenuItem);

            // Set up system tray icon
            _trayIcon = new NotifyIcon
            {
                Icon = LoadTrayIcon(),
                Text = "NoSleep (F15)",
                ContextMenuStrip = contextMenu,
                Visible = true
            };

            // Set up a timer that fires every 60 seconds (1 minute)
            _timer = new System.Windows.Forms.Timer
            {
                Interval = 60_000
            };
            _timer.Tick += OnTimerTick;
            _timer.Start();
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            // Simulate F15 key press and release
            keybd_event(VK_F15, 0, 0, UIntPtr.Zero);
            keybd_event(VK_F15, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }

        private static Icon LoadTrayIcon()
        {
            // Load the embedded tray.ico at the small-icon size so the tray picks the crisp 16px image
            using Stream? stream = typeof(NoSleepContext).Assembly.GetManifestResourceStream("NoSleep.tray.ico");
            return stream != null ? new Icon(stream, SystemInformation.SmallIconSize) : SystemIcons.Application;
        }

        private bool IsStartupEnabled()
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, false);
            return key?.GetValue(AppRegistryName) != null;
        }

        private void OnToggleStartup(object? sender, EventArgs e)
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, true);
            if (key == null) return;

            if (_startupMenuItem.Checked)
            {
                // Register the current executable path in the Run key
                string exePath = $"\"{Application.ExecutablePath}\"";
                key.SetValue(AppRegistryName, exePath);
            }
            else
            {
                // Remove the entry from the Run key
                key.DeleteValue(AppRegistryName, false);
            }
        }

        private void OnExit(object? sender, EventArgs e)
        {
            // Clean up resources before exiting
            _timer.Stop();
            _timer.Dispose();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            Application.Exit();
        }
    }
}