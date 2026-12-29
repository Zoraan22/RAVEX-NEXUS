using System;
using System.Collections.ObjectModel;
using CefSharp;

namespace Ravex.Nexus.App;

public sealed class DownloadManager : IDownloadHandler
{
    public static DownloadManager Instance { get; } = new();
    public ObservableCollection<DownloadRecord> Downloads { get; } = new();

    public bool OnBeforeDownload(IWebBrowser chromiumWebBrowser, IBrowser browser,
        DownloadItem downloadItem, IBeforeDownloadCallback callback)
    {
        var path = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads",
            downloadItem.SuggestedFileName);
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        callback.Continue(path, showDialog: false);
        Downloads.Add(new DownloadRecord(downloadItem.SuggestedFileName, path, 0, "Starting"));
        return true;
    }

    public bool CanDownload(IWebBrowser chromiumWebBrowser, IBrowser browser,
        string url, string requestMethod)
        => true;

    public void OnDownloadUpdated(IWebBrowser chromiumWebBrowser, IBrowser browser,
        DownloadItem downloadItem, IDownloadItemCallback callback)
    {
        var existing = Downloads.Count == 0 ? null :
            Downloads[^1];
        if (existing is null)
            return;

        System.Windows.Application.Current.Dispatcher.Invoke(() =>
            Downloads[^1] = existing with
            {
                Percent = downloadItem.PercentComplete,
                Status = downloadItem.IsCancelled ? "Cancelled" :
                         downloadItem.IsComplete ? "Complete" :
                         "Downloading"
            });
    }
}

public sealed record DownloadRecord(string Name, string Path, int Percent, string Status);

public sealed class PopupHandler : ILifeSpanHandler
{
    public static PopupHandler Instance { get; } = new();

    public bool OnBeforePopup(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame,
        string targetUrl, string targetFrameName, WindowOpenDisposition targetDisposition,
        bool userGesture, IPopupFeatures popupFeatures, IWindowInfo windowInfo,
        IBrowserSettings browserSettings, ref bool noJavascriptAccess,
        out IWebBrowser popupBrowser)
    {
        popupBrowser = null!;
        if (userGesture && !string.IsNullOrWhiteSpace(targetUrl))
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = targetUrl,
                UseShellExecute = true
            });
        return true;
    }

    public void OnAfterCreated(IWebBrowser chromiumWebBrowser, IBrowser browser) { }
    public bool DoClose(IWebBrowser chromiumWebBrowser, IBrowser browser) => false;
    public void OnBeforeClose(IWebBrowser chromiumWebBrowser, IBrowser browser) { }
}
