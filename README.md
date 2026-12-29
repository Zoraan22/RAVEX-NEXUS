# RAVEX NEXUS

RAVEX NEXUS is a Chromium-based Windows desktop browser built with C#/.NET 10, WPF, CefSharp, SQLite, HTML/CSS/JavaScript, and an optional C++20 native helper.

## Technology

- **Runtime:** .NET 10
- **Desktop UI:** WPF
- **Browser engine:** CefSharp WPF (Chromium)
- **Browser data:** Microsoft.Data.Sqlite
- **New-tab UI:** HTML, CSS and JavaScript
- **Native helper:** C++20 with CMake
- **Architecture:** x64 Windows

No Microsoft Edge, WebView2, Qt, or QtWebEngine components are used.

## Features

- Midnight-black interface with `#05070B`, `#00A8FF`, and `#38C6FF`
- Tabbed browsing and private tabs
- Back, forward, refresh, home, address bar and search
- Google, DuckDuckGo and Bing search routing
- SQLite bookmarks and history
- Download manager with destination handling
- Popup handling
- Browser developer tools
- Custom HTML/CSS/JavaScript new-tab page
- Chromium settings for WebGL, WebRTC, media and modern web content
- Hardware acceleration preference with fallback through Chromium
- Browser settings for cookies, DNT, search engine and browsing-data clearing

## Target hardware

The Chromium configuration targets Windows 11 systems and includes a hardware-acceleration command-line configuration suitable for Intel UHD 630. Chromium chooses a supported backend and safely falls back when hardware acceleration is unavailable.

## Requirements

- Windows 11 x64
- .NET 10 SDK
- Visual Studio 2022 or later with **.NET desktop development** and **C++ CMake tools** (optional for the native helper)
- WebView2 is **not** required

## Build on Windows from PowerShell

Run all commands in a PowerShell terminal opened in the repository root.

```powershell
git clone https://github.com/Zoraan22/RAVEX-NEXUS.git
Set-Location RAVEX-NEXUS

dotnet restore .\RavexNexus.sln
dotnet build .\RavexNexus.sln -c Release
dotnet test .\RavexNexus.sln -c Release --no-build
```

Run the browser:

```powershell
dotnet run --project .\src\Ravex.Nexus.App\Ravex.Nexus.App.csproj -c Release
```

Publish the Windows x64 application:

```powershell
dotnet publish .\src\Ravex.Nexus.App\Ravex.Nexus.App.csproj `
  -c Release -r win-x64 --self-contained false `
  -o .\artifacts\RAVEX-NEXUS
```

Create `RAVEX-NEXUS-Final.zip`:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Package-Release.ps1
```

The ZIP is written to `RAVEX-NEXUS-Final.zip` in the repository root.

## Build the optional native helper

```powershell
cmake -S .\native -B .\native\build -A x64
cmake --build .\native\build -c Release
```

## Profiles and storage

Normal profile data is stored under:

```text
%LOCALAPPDATA%\RAVEX-NEXUS
```

This includes Chromium cache data and `browser.sqlite`.

## Keyboard shortcuts

| Action | Shortcut |
|---|---|
| New tab | Ctrl+T |
| New private tab | Ctrl+Shift+T |
| Close tab | Ctrl+W |
| Address bar | Ctrl+L |
| Reload | Ctrl+R |
| History | Ctrl+H |
| Bookmarks | Ctrl+B |
| Developer tools | F12 |

## CI

`.github/workflows/windows.yml` runs on Windows runners and performs restore, Release build, tests, package output, ZIP creation and transitive vulnerability audit.

`.github/workflows/release.yml` builds and publishes a ZIP for `v*` tags.

Create a release:

```powershell
git tag v1.0.0
git push origin v1.0.0
```

## Dependency audit

Run the same audit locally:

```powershell
dotnet list .\RavexNexus.sln package --vulnerable --include-transitive
dotnet list .\RavexNexus.sln package --outdated
```

Audit reports and package advisories are not guaranteed to be empty. Dependency and transitive package changes are resolved by NuGet restore and should be reviewed in CI output.

## Testing and validation status

Automated unit coverage exists for URL normalization and SQLite bookmarks/history. The Linux CI/dev environment in this session did not provide a Windows/.NET 10 targeting pack, WPF runtime, Visual Studio, or a Windows desktop. Therefore this session could not perform:

- a real Windows Release build
- a Windows CefSharp runtime launch
- hardware acceleration testing on Intel UHD 630
- YouTube, Discord, Google, GitHub or WebRTC/WebSocket compatibility testing
- downloadable ZIP verification on Windows
- GitHub Actions execution
- real Chromium DevTools/session testing

Windows CI is configured to build and test the project; the Windows environment must execute the workflow to verify those stages.
