using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using Ravex.Nexus.Core;

namespace Ravex.Nexus.App;

public partial class LibraryWindow : Window
{
    private readonly BrowserDatabase _database;

    public LibraryWindow(BrowserDatabase database, string mode)
    {
        InitializeComponent();
        _database = database;
        Loaded += async (_, _) => await LoadAsync(mode);
    }

    private async System.Threading.Tasks.Task LoadAsync(string mode)
    {
        var rows = new List<LibraryRow>();
        if (mode == "bookmarks")
        {
            TitleText.Text = "Bookmarks";
            foreach (var item in await _database.GetBookmarksAsync())
                rows.Add(new LibraryRow(item.Title, item.Url, item.CreatedUtc.ToLocalTime().ToString("g")));
        }
        else
        {
            TitleText.Text = "History";
            foreach (var item in await _database.GetHistoryAsync())
                rows.Add(new LibraryRow(item.Title, item.Url, item.VisitedUtc.ToLocalTime().ToString("g")));
        }
        ItemsGrid.ItemsSource = rows;
    }

    private void ItemsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ItemsGrid.SelectedItem is LibraryRow row)
            Process.Start(new ProcessStartInfo(row.Url) { UseShellExecute = true });
    }
}

public sealed record LibraryRow(string Title, string Url, string Time);
