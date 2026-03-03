using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WHStatsBar.ViewModels;
using WHStatsBar.Views;

namespace WHStatsBar;

/// <summary>
/// Main tray application that manages the notification area icon and popup window
/// </summary>
public class TrayApplication
{
    private readonly NotifyIcon _trayIcon;
    private readonly WHStatsViewModel _viewModel;
    private StatsPopupForm? _popupForm;
    private System.Windows.Forms.Timer? _refreshTimer;
    private ContextMenuStrip? _contextMenu;

    public TrayApplication()
    {
        _viewModel = new WHStatsViewModel();

        // Initialize tray icon
        _trayIcon = new NotifyIcon
        {
            Text = "WH Stats",
            Visible = true,
            Icon = GetAppIcon()
        };

        // Set up event handlers
        _trayIcon.MouseClick += TrayIcon_MouseClick;
        _trayIcon.MouseDoubleClick += TrayIcon_MouseDoubleClick;

        // Set up context menu
        SetupContextMenu();

        // Set up refresh timer (every 60 seconds)
        SetupRefreshTimer();

        // Initial data load
        _ = _viewModel.RefreshAsync();

        // Update tray icon text when view model changes
        _viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(WHStatsViewModel.MenuTitle))
            {
                _trayIcon.Text = _viewModel.MenuTitle;
            }
        };
    }

    private Icon GetAppIcon()
    {
        try
        {
            // Try to load from assets folder in the repo
            var assetPath = Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..", "..",
                "assets", "AppIcon.iconset"
            );

            if (Directory.Exists(assetPath))
            {
                // Look for icon files in the iconset
                var icoFile = Directory.GetFiles(assetPath, "*.ico").FirstOrDefault();
                if (!string.IsNullOrEmpty(icoFile) && File.Exists(icoFile))
                {
                    return new Icon(icoFile);
                }
            }

            // Fallback: create a simple icon programmatically
            return SystemIcons.Information;
        }
        catch
        {
            return SystemIcons.Application;
        }
    }

    private void SetupContextMenu()
    {
        _contextMenu = new ContextMenuStrip();

        var openItem = new ToolStripMenuItem("&Open", null, (s, e) => ShowPopup());
        var separatorItem = new ToolStripSeparator();
        var refreshItem = new ToolStripMenuItem("&Refresh", null, async (s, e) => await _viewModel.RefreshAsync());
        var separator2Item = new ToolStripSeparator();
        var autoRefreshItem = new ToolStripMenuItem("&Auto Refresh", null, (s, e) => ToggleAutoRefresh())
        {
            Checked = _refreshTimer?.Enabled ?? false
        };
        var separator3Item = new ToolStripSeparator();
        var exitItem = new ToolStripMenuItem("E&xit", null, (s, e) => ExitApplication());

        _contextMenu.Items.Add(openItem);
        _contextMenu.Items.Add(separatorItem);
        _contextMenu.Items.Add(refreshItem);
        _contextMenu.Items.Add(separator2Item);
        _contextMenu.Items.Add(autoRefreshItem);
        _contextMenu.Items.Add(separator3Item);
        _contextMenu.Items.Add(exitItem);

        _trayIcon.ContextMenuStrip = _contextMenu;
    }

    private void SetupRefreshTimer()
    {
        _refreshTimer = new System.Windows.Forms.Timer
        {
            Interval = 60000 // 60 seconds
        };

        _refreshTimer.Tick += async (s, e) =>
        {
            await _viewModel.RefreshAsync();
        };

        _refreshTimer.Start();
    }

    private void ToggleAutoRefresh()
    {
        if (_refreshTimer != null)
        {
            _refreshTimer.Enabled = !_refreshTimer.Enabled;
            if (_contextMenu != null)
            {
                var autoRefreshItem = _contextMenu.Items.OfType<ToolStripMenuItem>()
                    .FirstOrDefault(i => i.Text.Contains("Auto Refresh"));
                if (autoRefreshItem != null)
                {
                    autoRefreshItem.Checked = _refreshTimer.Enabled;
                }
            }
        }
    }

    private void TrayIcon_MouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            ShowPopup();
        }
    }

    private void TrayIcon_MouseDoubleClick(object? sender, MouseEventArgs e)
    {
        ShowPopup();
    }

    private void ShowPopup()
    {
        if (_popupForm == null || _popupForm.IsDisposed)
        {
            _popupForm = new StatsPopupForm(_viewModel);
        }

        // Position popup near the tray icon (taskbar right corner)
        var screenBounds = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1024, 768);
        var x = screenBounds.Right - _popupForm.Width - 10;
        var y = screenBounds.Bottom - _popupForm.Height - 10;

        _popupForm.Location = new Point(x, y);
        _popupForm.Show();
        _popupForm.Activate();
    }

    private void ExitApplication()
    {
        _refreshTimer?.Stop();
        _refreshTimer?.Dispose();
        _popupForm?.Dispose();
        _contextMenu?.Dispose();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        Application.Exit();
    }

    public void Run()
    {
        Application.Run();
    }
}
