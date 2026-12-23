using System.Windows;
using ConvertyAll.Models;
using ConvertyAll.Services;

namespace ConvertyAll;

public partial class SettingsWindow : Window
{
    readonly AppSettings settings;
    readonly SettingsService service;

    public SettingsWindow(AppSettings s, SettingsService svc)
    {
        InitializeComponent();
        settings = s;
        service = svc;
        StartupCheck.IsChecked = s.StartWithWindows;
        TrayStartupCheck.IsChecked = s.StartInTray;
        CloseToTrayCheck.IsChecked = s.MinimizeToTrayOnClose;
        BesideCheck.IsChecked = s.OutputBesideSource;
        OutputBox.Text = s.OutputDirectory;
        QualitySlider.Value = s.ImageQuality;
        MetadataCheck.IsChecked = s.PreserveMetadata;
        ConflictBox.SelectedIndex = s.ConflictPolicy == "Overwrite" ? 0 : 1;
    }

    void Save_Click(object sender, RoutedEventArgs e)
    {
        settings.StartWithWindows = StartupCheck.IsChecked == true;
        settings.StartInTray = TrayStartupCheck.IsChecked == true;
        settings.MinimizeToTrayOnClose = CloseToTrayCheck.IsChecked == true;
        settings.OutputBesideSource = BesideCheck.IsChecked == true;
        settings.OutputDirectory = OutputBox.Text;
        settings.ImageQuality = (int)QualitySlider.Value;
        settings.PreserveMetadata = MetadataCheck.IsChecked == true;
        settings.ConflictPolicy = ConflictBox.SelectedIndex == 0 ? "Overwrite" : "Suffix";

        try
        {
            service.Save(settings);
            service.ApplyWindowsStartup(settings.StartWithWindows, settings.StartInTray);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось применить автозапуск Windows: {ex.Message}",
                "ConvertyAll", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
