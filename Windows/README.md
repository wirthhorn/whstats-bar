# WHStats Bar - Windows

Windows 10+ taskbar notification area (system tray) application for WHStats statistics. Shows your booked hours percentage in the taskbar and displays detailed stats in a popup menu on click.

## Features

- **Taskbar Icon**: Displays booked hours percentage (e.g., "87%") in the notification area
- **Popup Stats**: Left-click to open a detailed popup showing:
  - Booked and clocked hours with percentages
  - Day-by-day breakdown with booked/clocked hours
  - Date range of stats
  - Automatic refresh status
- **Context Menu**: Right-click for refresh, auto-refresh toggle, and exit
- **Auto-Refresh**: Automatically updates stats every 60 seconds (configurable)
- **Error Handling**: Displays user-friendly error messages if data fetch fails

## Requirements

- Windows 10 or later (64-bit)
- .NET 8.0 Runtime (included in self-contained executable)
- `bun` command installed globally and accessible in PATH
- [WHStats](https://github.com/emmertarmin/whstats) configured on your system

## Installation

### Option 1: Build and Run from Source

Prerequisites:
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or later

**Build:**
```powershell
cd Windows
./build-app.ps1
```

**Run:**
```powershell
./dist/WHStatsBar.exe
```

### Option 2: Pre-built Executable

Download the latest executable from releases and run it directly.

## Usage

1. **Launch the app:**
   - Run `WHStatsBar.exe` manually, or
   - Add to Windows Startup folder for auto-launch

2. **Check your stats:**
   - The taskbar icon shows your booked percentage (e.g., "87%")
   - **Left-click** the icon to open the detailed popup
   - **Right-click** the icon for the context menu

3. **Context Menu Options:**
   - **Open** - Show the stats popup
   - **Refresh** - Manually refresh data now
   - **Auto Refresh** - Toggle automatic 60-second refresh (default: enabled)
   - **Exit** - Close the application

## Configuration

The app uses sensible defaults:
- Refresh interval: 60 seconds
- Notification area display: Always visible
- Locale: German (de_DE) for date formatting (matches macOS version)

To customize, edit the app's source code:
- `Services/Formatting.cs` - Date/time and number formatting
- `TrayApplication.cs` - Refresh interval and auto-launch behavior

## Troubleshooting

### Icon not visible
The icon may be hidden in the notification area overflow by default on Windows 10/11.
- Right-click the taskbar notification area chevron (▶)
- Select "Show hidden icons"
- Right-click WHStats Bar → "Display icon in notification area"

### "Command failed: bun not found"
Ensure `bun` is installed and accessible in your PATH:
```powershell
bun --version
```

If bun is in PATH but the app can't find it, try running from the user home directory or check your PATH environment variables.

### Can't see detailed stats
The popup form may be opening off-screen or behind other windows. Try:
- Click elsewhere to close the popup
- Move your taskbar to a different edge
- Click the icon again

## Platform Differences

| Feature | macOS | Windows |
|---------|-------|---------|
| **Display** | Menu bar icon | Taskbar notification area |
| **UI Framework** | SwiftUI | WinForms |
| **Data Source** | `bun x whstats --json` | `bun x whstats --json` |
| **Language** | Swift | C# (.NET) |
| **Date Format** | DE locale | DE locale |

## Development

The Windows app mirrors the macOS app's architecture:
- `Models/WHStatsModels.cs` - JSON data models (mirrors `WHStatsModels.swift`)
- `Services/WHStatsService.cs` - Data fetching (mirrors `WHStatsService.swift`)
- `Services/Formatting.cs` - Formatting utilities (mirrors `Formatting.swift`)
- `ViewModels/WHStatsViewModel.cs` - State management (mirrors `WHStatsViewModel.swift`)
- `Views/StatsPopupForm.cs` - UI popup (mirrors `MenuContentView.swift`)

### Building for Distribution

Create a standalone executable:
```powershell
./build-app.ps1 -Configuration Release
```

The executable in `dist/` includes the full .NET runtime and can run on any Windows 10+ machine without additional dependencies (except `bun`).

## License

See the root repository [LICENSE](../LICENSE) file.

## Contributing

This Windows version complements the macOS version in the parent repository. Contributions welcome!
