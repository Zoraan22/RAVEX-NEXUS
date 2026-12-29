using System.Windows;

namespace Ravex.Nexus.App;

public partial class DownloadsWindow : Window
{
    public DownloadsWindow()
    {
        InitializeComponent();
        DownloadList.ItemsSource = DownloadManager.Instance.Downloads;
    }
}
