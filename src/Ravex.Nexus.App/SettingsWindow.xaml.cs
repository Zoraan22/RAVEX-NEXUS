using System.Windows;
using Ravex.Nexus.Core;

namespace Ravex.Nexus.App;

public partial class SettingsWindow : Window
{
    private readonly BrowserDatabase _database;

    public SettingsWindow(BrowserDatabase database)
    {
        InitializeComponent();
        _database = database;
        Loaded += SettingsWindow_Loaded;
    }

    private async void SettingsWindow_Loaded(object sender, RoutedEventArgs e)
    {
        HardwareAcceleration.IsChecked = await _database.GetSettingAsync("hardware_acceleration") != "false";
        BlockThirdPartyCookies.IsChecked = await _database.GetSettingAsync("block_third_party_cookies") == "true";
        DoNotTrack.IsChecked = await _database.GetSettingAsync("do_not_track") == "true";
        HardwareAcceleration.Checked += SettingChanged;
        HardwareAcceleration.Unchecked += SettingChanged;
        BlockThirdPartyCookies.Checked += SettingChanged;
        BlockThirdPartyCookies.Unchecked += SettingChanged;
        DoNotTrack.Checked += SettingChanged;
        DoNotTrack.Unchecked += SettingChanged;
        SearchEngine.SelectionChanged += SearchEngine_SelectionChanged;
    }

    private async void SettingChanged(object sender, RoutedEventArgs e)
    {
        await _database.SetSettingAsync("hardware_acceleration", HardwareAcceleration.IsChecked == true ? "true" : "false");
        await _database.SetSettingAsync("block_third_party_cookies", BlockThirdPartyCookies.IsChecked == true ? "true" : "false");
        await _database.SetSettingAsync("do_not_track", DoNotTrack.IsChecked == true ? "true" : "false");
    }

    private async void SearchEngine_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (SearchEngine.SelectedItem is System.Windows.Controls.ComboBoxItem item)
            await _database.SetSettingAsync("search_engine", item.Content?.ToString() ?? "Google");
    }

    private async void ClearHistory_Click(object sender, RoutedEventArgs e)
    {
        await _database.ClearHistoryAsync();
        MessageBox.Show(this, "Browsing history cleared.", "RAVEX NEXUS");
    }
}
