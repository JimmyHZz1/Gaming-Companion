using System.Windows;

namespace GamingCompanion.App;

public partial class CompactWindow : Window
{
    public CompactWindow(string notes)
    {
        InitializeComponent();
        WindowPlacement.Track(this, "compact");
        NotesPreview.Text = string.IsNullOrWhiteSpace(notes) ? "No session notes yet." : notes;
    }

    private void Planned_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.MessageBox.Show("This tool is part of the upcoming Marathon module.", "Gaming Companion",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
