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

    private void CompactView_Click(object sender, RoutedEventArgs e)
    {
        var compact = new CompactWindow(NotesBox.Text) { Owner = this };
        compact.Show();
        compact.Activate();
    }

    private void Feature_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button button && button.Tag is string feature)
            MessageBox.Show($"{feature} is planned for the next development step.", "Gaming Companion",
                MessageBoxButton.OK, MessageBoxImage.Information);
    }
    private void RunnerLoadout_Click(object sender, RoutedEventArgs e)
    {
        var manager = new RunnerLoadoutWindow { Owner = this };
        manager.ShowDialog();
    }

}
