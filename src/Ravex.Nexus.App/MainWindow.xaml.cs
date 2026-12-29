using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CefSharp;
using CefSharp.Wpf;
using Ravex.Nexus.Core;

namespace Ravex.Nexus.App;

public partial class MainWindow : Window
{
    private readonly BrowserDatabase _database;
    private readonly string _profileDirectory;
    private readonly string _newTabUrl;

    public MainWindow()
    {
        InitializeComponent();

        _profileDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RAVEX-NEXUS");
        _newTabUrl = new Uri(Path.Combine(AppContext.BaseDirectory, "BrowserUI", "newtab.html")).AbsoluteUri;
        _database = new BrowserDatabase(Path.Combine(_profileDirectory, "browser.sqlite"));

        Loaded += MainWindow_Loaded;
        KeyDown += MainWindow_KeyDown;
        Closed += async (_, _) => await _database.DisposeAsync();
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await _database.InitializeAsync();
        await _database.SetSettingAsync("hardware_profile", "Intel UHD 630 / 32 GB / i7-9700T");
        AddTab(_newTabUrl);
    }

    private void AddTab(string address, bool privateMode = false)
    {
        var browser = new ChromiumWebBrowser(address);
        browser.DownloadHandler = DownloadManager.Instance;
        browser.LifeSpanHandler = PopupHandler.Instance;
        browser.TitleChanged += Browser_TitleChanged;
        browser.AddressChanged += Browser_AddressChanged;
        browser.LoadingStateChanged += Browser_LoadingStateChanged;
        browser.StatusMessage += (_, args) => StatusText.Dispatcher.Invoke(() => StatusText.Text = args.Value);

        var tab = new TabItem
        {
            Header = privateMode ? "Private Tab" : "New Tab",
            Tag = new BrowserTab(browser, privateMode),
            Content = browser
        };

        Tabs.Items.Add(tab);
        Tabs.SelectedItem = tab;
    }

    private ChromiumWebBrowser? ActiveBrowser =>
        (Tabs.SelectedItem as TabItem)?.Content as ChromiumWebBrowser;

    private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ActiveBrowser is null)
            return;

        AddressBar.Text = ActiveBrowser.Address;
        BrowserHost.Children.Clear();
    }

    private async void Browser_AddressChanged(object? sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is not ChromiumWebBrowser browser)
            return;

        await Dispatcher.InvokeAsync(() =>
        {
            if (ReferenceEquals(ActiveBrowser, browser))
                AddressBar.Text = browser.Address;
        });

        if (!browser.Address.StartsWith("about:", StringComparison.OrdinalIgnoreCase) &&
            !browser.Address.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
        {
            var tab = FindTab(browser);
            if (tab?.Tag is BrowserTab browserTab && !browserTab.PrivateMode)
                await _database.AddHistoryAsync(browser.Title ?? browser.Address, browser.Address);
        }
    }

    private void Browser_TitleChanged(object? sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is not ChromiumWebBrowser browser)
            return;

        Dispatcher.Invoke(() =>
        {
            var tab = FindTab(browser);
            if (tab is not null)
                tab.Header = Truncate(browser.Title, 28);
        });
    }

    private void Browser_LoadingStateChanged(object? sender, LoadingStateChangedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            if (!ReferenceEquals(ActiveBrowser, sender as ChromiumWebBrowser))
                return;

            AddressBar.Text = (sender as ChromiumWebBrowser)?.Address ?? AddressBar.Text;
        });
    }

    private TabItem? FindTab(ChromiumWebBrowser browser)
    {
        foreach (TabItem item in Tabs.Items)
        {
            if (ReferenceEquals(item.Content, browser))
                return item;
        }
        return null;
    }

    private static string Truncate(string? value, int length)
        => string.IsNullOrWhiteSpace(value)
            ? "RAVEX"
            : value.Length <= length ? value : value[..length] + "...";

    private void AddressBar_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;

        var address = UrlUtilities.Normalize(AddressBar.Text);
        ActiveBrowser?.LoadUrl(address);
        e.Handled = true;
    }

    private void Back_Click(object sender, RoutedEventArgs e) => ActiveBrowser?.Back();
    private void Forward_Click(object sender, RoutedEventArgs e) => ActiveBrowser?.Forward();
    private void Refresh_Click(object sender, RoutedEventArgs e) => ActiveBrowser?.Reload();
    private void Home_Click(object sender, RoutedEventArgs e) => ActiveBrowser?.LoadUrl(_newTabUrl);

    private async void Bookmark_Click(object sender, RoutedEventArgs e)
    {
        if (ActiveBrowser is null)
            return;

        var url = ActiveBrowser.Address;
        if (await _database.IsBookmarkedAsync(url))
            await _database.RemoveBookmarkAsync(url);
        else
            await _database.AddBookmarkAsync(ActiveBrowser.Title ?? url, url);

        StatusText.Text = await _database.IsBookmarkedAsync(url)
            ? "Bookmark added"
            : "Bookmark removed";
    }

    private void Downloads_Click(object sender, RoutedEventArgs e)
    {
        var window = new DownloadsWindow();
        window.Owner = this;
        window.Show();
    }

    private void Menu_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        menu.Items.Add(CreateMenuItem("New tab", (_, _) => AddTab(_newTabUrl)));
        menu.Items.Add(CreateMenuItem("New private tab", (_, _) => AddTab(_newTabUrl, true)));
        menu.Items.Add(CreateMenuItem("Close tab", (_, _) => CloseActiveTab()));
        menu.Items.Add(new Separator());
        menu.Items.Add(CreateMenuItem("History", (_, _) => new LibraryWindow(_database, "history").Show()));
        menu.Items.Add(CreateMenuItem("Bookmarks", (_, _) => new LibraryWindow(_database, "bookmarks").Show()));
        menu.Items.Add(CreateMenuItem("Developer tools", (_, _) => ActiveBrowser?.ShowDevTools()));
        menu.Items.Add(new Separator());
        menu.Items.Add(CreateMenuItem("Settings", (_, _) => new SettingsWindow(_database).Show()));
        menu.Items.Add(CreateMenuItem("About RAVEX NEXUS", (_, _) =>
            MessageBox.Show(this, "RAVEX NEXUS 1.0.0\nChromium-based Windows browser",
                "About", MessageBoxButton.OK, MessageBoxImage.Information)));

        menu.PlacementTarget = MenuButton;
        menu.IsOpen = true;
    }

    private static MenuItem CreateMenuItem(string text, RoutedEventHandler handler)
    {
        var item = new MenuItem { Header = text };
        item.Click += handler;
        return item;
    }

    private void CloseActiveTab()
    {
        if (Tabs.SelectedItem is TabItem tab)
            Tabs.Items.Remove(tab);
        if (Tabs.Items.Count == 0)
            AddTab(_newTabUrl);
    }

    private void MainWindow_KeyDown(object sender, KeyEventArgs e)
    {
        var control = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
        var shift = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);

        if (control && e.Key == Key.T)
        {
            AddTab(_newTabUrl, shift);
            e.Handled = true;
        }
        else if (control && e.Key == Key.W)
        {
            CloseActiveTab();
            e.Handled = true;
        }
        else if (control && e.Key == Key.L)
        {
            AddressBar.Focus();
            AddressBar.SelectAll();
            e.Handled = true;
        }
        else if (control && e.Key == Key.R)
        {
            ActiveBrowser?.Reload();
            e.Handled = true;
        }
        else if (control && e.Key == Key.H)
        {
            new LibraryWindow(_database, "history").Show();
            e.Handled = true;
        }
        else if (control && e.Key == Key.B)
        {
            new LibraryWindow(_database, "bookmarks").Show();
            e.Handled = true;
        }
        else if (e.Key == Key.F12)
        {
            ActiveBrowser?.ShowDevTools();
            e.Handled = true;
        }
    }
}

public sealed record BrowserTab(ChromiumWebBrowser Browser, bool PrivateMode);
