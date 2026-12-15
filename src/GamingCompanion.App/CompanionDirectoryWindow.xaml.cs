using System.Windows;

namespace GamingCompanion.App;

public partial class CompanionDirectoryWindow : Window
{
    public CompanionDirectoryWindow()
    {
        InitializeComponent();
        WindowPlacement.Track(this, "companion-directory");
    }

    private void OpenMarathon_Click(object sender, RoutedEventArgs e)
    {
        Close();
        Owner?.Activate();
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
