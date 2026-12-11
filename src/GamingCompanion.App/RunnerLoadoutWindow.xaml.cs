using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace GamingCompanion.App;

public sealed class RunnerLoadout
{
    public string Name { get; set; } = "New loadout";
    public string Shell { get; set; } = "";
    public string Role { get; set; } = "";
    public string PrimaryWeapon { get; set; } = "";
    public string SecondaryWeapon { get; set; } = "";
    public string Implants { get; set; } = "";
    public string Equipment { get; set; } = "";
    public string Notes { get; set; } = "";
}

public partial class RunnerLoadoutWindow : Window
{
    private readonly ObservableCollection<RunnerLoadout> _loadouts = new();
    private readonly string _filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GamingCompanion", "Marathon", "runner-loadouts.json");
    private bool _loadingSelection;

    public RunnerLoadoutWindow()
    {
        InitializeComponent();
        WindowPlacement.Track(this, "loadouts");
        LoadoutList.ItemsSource = _loadouts;
        LoadFromDisk();
        if (_loadouts.Count > 0)
            LoadoutList.SelectedIndex = 0;
        else
            CreateBlank(select: true);
    }

    private void LoadFromDisk()
    {
        try
        {
            if (!File.Exists(_filePath)) return;
            var saved = JsonSerializer.Deserialize<List<RunnerLoadout>>(File.ReadAllText(_filePath));
            if (saved is null) return;
            foreach (var item in saved)
                _loadouts.Add(item);
            StatusText.Text = $"Loaded {_loadouts.Count} saved loadout(s) from this PC.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Could not read saved loadouts: {ex.Message}";
        }
    }

    private void Persist()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var json = JsonSerializer.Serialize(_loadouts, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    private void CreateBlank(bool select)
    {
        var item = new RunnerLoadout { Name = $"New loadout {_loadouts.Count + 1}" };
        _loadouts.Add(item);
        if (select) LoadoutList.SelectedItem = item;
    }

    private RunnerLoadout ReadEditor() => new()
    {
        Name = NameBox.Text.Trim(),
        Shell = ShellBox.Text.Trim(),
        Role = RoleBox.Text.Trim(),
        PrimaryWeapon = PrimaryBox.Text.Trim(),
        SecondaryWeapon = SecondaryBox.Text.Trim(),
        Implants = ImplantsBox.Text.Trim(),
        Equipment = EquipmentBox.Text.Trim(),
        Notes = NotesBox.Text.Trim()
    };

    private void WriteEditor(RunnerLoadout item)
    {
        _loadingSelection = true;
        NameBox.Text = item.Name;
        ShellBox.Text = item.Shell;
        RoleBox.Text = item.Role;
        PrimaryBox.Text = item.PrimaryWeapon;
        SecondaryBox.Text = item.SecondaryWeapon;
        ImplantsBox.Text = item.Implants;
        EquipmentBox.Text = item.Equipment;
        NotesBox.Text = item.Notes;
        _loadingSelection = false;
    }

    private void LoadoutList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_loadingSelection && LoadoutList.SelectedItem is RunnerLoadout item)
            WriteEditor(item);
    }

    private void New_Click(object sender, RoutedEventArgs e) => CreateBlank(select: true);

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (LoadoutList.SelectedItem is not RunnerLoadout selected)
        {
            StatusText.Text = "Create or select a loadout first.";
            return;
        }

        var edited = ReadEditor();
        if (string.IsNullOrWhiteSpace(edited.Name))
        {
            StatusText.Text = "Give this loadout a name before saving.";
            NameBox.Focus();
            return;
        }

        selected.Name = edited.Name;
        selected.Shell = edited.Shell;
        selected.Role = edited.Role;
        selected.PrimaryWeapon = edited.PrimaryWeapon;
        selected.SecondaryWeapon = edited.SecondaryWeapon;
        selected.Implants = edited.Implants;
        selected.Equipment = edited.Equipment;
        selected.Notes = edited.Notes;

        var index = LoadoutList.SelectedIndex;
        LoadoutList.Items.Refresh();
        LoadoutList.SelectedIndex = index;
        try
        {
            Persist();
            StatusText.Text = $"Saved “{selected.Name}” locally · {DateTime.Now:t}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Save failed: {ex.Message}";
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (LoadoutList.SelectedItem is not RunnerLoadout selected) return;
        var answer = System.Windows.MessageBox.Show($"Delete “{selected.Name}”?", "Delete loadout",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;

        var index = LoadoutList.SelectedIndex;
        _loadouts.Remove(selected);
        try
        {
            Persist();
            if (_loadouts.Count > 0)
                LoadoutList.SelectedIndex = Math.Min(index, _loadouts.Count - 1);
            else
                CreateBlank(select: true);
            StatusText.Text = "Loadout deleted.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Delete/save failed: {ex.Message}";
        }
    }
}