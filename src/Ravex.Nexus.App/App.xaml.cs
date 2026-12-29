using System;
using System.IO;
using System.Windows;
using CefSharp;
using CefSharp.Wpf;

namespace Ravex.Nexus.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        var root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var userData = Path.Combine(root, "RAVEX-NEXUS");
        var cache = Path.Combine(userData, "Cache");
        Directory.CreateDirectory(cache);

        var settings = new CefSettings
        {
            CachePath = cache,
            RootCachePath = userData,
            LogSeverity = LogSeverity.Warning,
            PersistSessionCookies = true,
            AcceptLanguageList = "en-US,en"
        };
        settings.CefCommandLineArgs.Add("enable-features", "Vulkan");
        settings.CefCommandLineArgs.Add("use-angle", "d3d11");
        settings.CefCommandLineArgs.Add("enable-webgl", "1");
        settings.CefCommandLineArgs.Add("enable-webrtc", "1");
        settings.CefCommandLineArgs.Add("disable-features", "CalculateNativeWinOcclusion");

        if (!Cef.Initialize(settings, performDependencyCheck: true, browserProcessHandler: null))
            throw new InvalidOperationException("Chromium initialization failed.");

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Cef.Shutdown();
        base.OnExit(e);
    }
}
