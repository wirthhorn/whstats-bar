# whstats-bar

Cross-platform taskbar/menu bar app for **macOS** and **Windows 10+** that displays your [WHStats](https://github.com/emmertarmin/whstats) work statistics. Shows booked hours percentage in the menu bar/taskbar and detailed stats in a popup on click.

Executes:

```bash
bun x whstats --json
```

and renders the returned stats in a menu bar/taskbar popup.

![WHStatsBar screenshot](screenshot.png)

## Platforms

| Platform | Location | Status |
|----------|----------|--------|
| **macOS** | [Sources/](Sources/) | ✅ Available |
| **Windows 10+** | [Windows/](Windows/) | ✅ Available |

## Requirements

### macOS

- macOS 13+
- Xcode 15+ (or Swift 6.2 toolchain)
- Bun installed (`bun --version`)
- [WHStats](https://github.com/emmertarmin/whstats) configured

### Windows

- Windows 10 or later (64-bit)
- .NET 8.0 Runtime (or [.NET SDK](https://dotnet.microsoft.com/download) to build)
- Bun installed (`bun --version`)
- [WHStats](https://github.com/emmertarmin/whstats) configured

## Installation

### macOS

Build and install the `.app` bundle:

```bash
./scripts/build-app.sh
cp -R dist/WHStatsBar.app /Applications/
```

### Windows

```powershell
cd Windows
./build-app.ps1
./dist/WHStatsBar.exe
```

See [Windows/README.md](Windows/README.md) for detailed setup and configuration.

## Features

- **Real-time Stats**: Shows booked hours percentage in menu bar/taskbar
- **Detailed Popup**: Click to view day-by-day breakdown and statistics
- **Auto-Refresh**: Automatic data refresh every 60 seconds
- **System Integration**: Native menu bar (macOS) or taskbar notification area (Windows)
- **Error Handling**: User-friendly error messages and retry options

## Development

The project maintains architectural parity across platforms:

- **macOS** (Swift): SwiftUI interface, native menu bar integration
- **Windows** (.NET/C#): WinForms interface, native taskbar integration
- Both use the same data flow: run `bun x whstats --json` → parse JSON → display stats

See platform-specific READMEs for development details.