using System.IO;
using System.Windows;

namespace GamingCompanion.App;

public partial class MainWindow : Window
{
    private readonly string _notesPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GamingCompanion", "Marathon", "session-notes.txt");

    public MainWindow()
    {
        InitializeComponent();
        WindowPlacement.Track(this, "main");
        if (File.Exists(_notesPath))
        {
            NotesBox.Text = File.ReadAllText(_notesPath);
            SaveStatus.Text = "Loaded your saved local notes.";
        }
    }

    private void SaveNotes_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_notesPath)!);
        File.WriteAllText(_notesPath, NotesBox.Text);
        SaveStatus.Text = $"Saved locally · {DateTime.Now:t}";
    }

    private void Companions_Click(object sender, RoutedEventArgs e)
    {
        var directory = new CompanionDirectoryWindow { Owner = this };
        directory.ShowDialog();
    }

    private void CompactView_Click(object sender, RoutedEventArgs e)
    {
        var compact = new CompactWindow(NotesBox.Text) { Owner = this };
        compact.Show();
        compact.Activate();
    }

    private void Feature_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button button && button.Tag is string feature)
            System.Windows.MessageBox.Show($"{feature} is planned for the next development step.", "Gaming Companion",
                MessageBoxButton.OK, MessageBoxImage.Information);
    }
    private void RunnerLoadout_Click(object sender, RoutedEventArgs e)
    {
        var manager = new RunnerLoadoutWindow { Owner = this };
        manager.ShowDialog();
    }
}


internal static class WindowPlacement
{
    private sealed class SavedPlacement
    {
        public string MonitorDeviceName { get; set; } = "";
        public double Left { get; set; }
        public double Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public bool IsMaximized { get; set; }
    }

    private static readonly string SettingsPath = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GamingCompanion", "window-placements.json");

    public static void Track(Window window, string key)
    {
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Loaded += (_, _) => Restore(window, key);
        window.Closing += (_, _) => Save(window, key);
    }

    private static System.Collections.Generic.Dictionary<string, SavedPlacement> ReadAll()
    {
        try
        {
            if (!System.IO.File.Exists(SettingsPath)) return new();
            return System.Text.Json.JsonSerializer.Deserialize<System.Collections.Generic.Dictionary<string, SavedPlacement>>(
                System.IO.File.ReadAllText(SettingsPath)) ?? new();
        }
        catch { return new(); }
    }

    private static void Restore(Window window, string key)
    {
        var all = ReadAll();
        if (!all.TryGetValue(key, out var saved)) return;
        var screens = System.Windows.Forms.Screen.AllScreens;
        if (screens.Length == 0) return;

        var screen = screens.FirstOrDefault(s => string.Equals(
            s.DeviceName, saved.MonitorDeviceName, StringComparison.OrdinalIgnoreCase))
            ?? screens.FirstOrDefault(s => s.Primary) ?? screens[0];
        var area = screen.WorkingArea;

        // Screen coordinates are physical pixels; convert to WPF device-independent units.
        var dpi = System.Windows.Media.VisualTreeHelper.GetDpi(window);
        var scaleX = dpi.DpiScaleX;
        var scaleY = dpi.DpiScaleY;
        var left = area.Left / scaleX;
        var top = area.Top / scaleY;
        var right = area.Right / scaleX;
        var bottom = area.Bottom / scaleY;

        var width = Math.Clamp(saved.Width, window.MinWidth, Math.Max(window.MinWidth, right - left));
        var height = Math.Clamp(saved.Height, window.MinHeight, Math.Max(window.MinHeight, bottom - top));
        window.WindowState = WindowState.Normal;
        window.Width = width;
        window.Height = height;
        window.Left = Math.Clamp(saved.Left, left, Math.Max(left, right - width));
        window.Top = Math.Clamp(saved.Top, top, Math.Max(top, bottom - height));
        if (saved.IsMaximized) window.WindowState = WindowState.Maximized;
    }

    private static void Save(Window window, string key)
    {
        try
        {
            var bounds = window.WindowState == WindowState.Normal
                ? new Rect(window.Left, window.Top, window.ActualWidth, window.ActualHeight)
                : window.RestoreBounds;
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            var dpi = System.Windows.Media.VisualTreeHelper.GetDpi(window);
            var pixelRect = new System.Drawing.Rectangle(
                (int)Math.Round(bounds.Left * dpi.DpiScaleX),
                (int)Math.Round(bounds.Top * dpi.DpiScaleY),
                (int)Math.Round(bounds.Width * dpi.DpiScaleX),
                (int)Math.Round(bounds.Height * dpi.DpiScaleY));
            var screen = System.Windows.Forms.Screen.FromRectangle(pixelRect);

            var all = ReadAll();
            all[key] = new SavedPlacement
            {
                MonitorDeviceName = screen.DeviceName,
                Left = bounds.Left, Top = bounds.Top,
                Width = bounds.Width, Height = bounds.Height,
                IsMaximized = window.WindowState == WindowState.Maximized
            };
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(SettingsPath)!);
            System.IO.File.WriteAllText(SettingsPath,
                System.Text.Json.JsonSerializer.Serialize(all,
                    new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        }
        catch { /* Window closing must not be blocked by a settings write failure. */ }
    }
}

