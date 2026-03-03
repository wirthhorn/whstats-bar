using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WHStatsBar.Services;
using WHStatsBar.ViewModels;
using WHStatsBar.Models;

namespace WHStatsBar.Views;

/// <summary>
/// Popup form displaying WHStats data
/// Mirrors MenuContentView.swift
/// </summary>
public partial class StatsPopupForm : Form
{
    private readonly WHStatsViewModel _viewModel;
    private readonly Label _titleLabel;
    private readonly Label _dateRangeLabel;
    private readonly PictureBox _loadingSpinner;
    private readonly Panel _contentPanel;
    private readonly Label _errorLabel;
    private readonly TableLayoutPanel _summaryLayout;
    private readonly Label _bookedLabel;
    private readonly Label _clockedLabel;
    private readonly Panel _daysPanel;

    public StatsPopupForm(WHStatsViewModel viewModel)
    {
        _viewModel = viewModel;
        _viewModel.PropertyChanged += ViewModel_PropertyChanged;

        // Suppress flicker
        DoubleBuffered = true;

        // Form properties
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        StartPosition = FormStartPosition.Manual;
        Size = new Size(420, 520);
        Padding = new Padding(12);
        BackColor = SystemColors.Control;
        Text = "WHStats";
        ShowInTaskbar = false;
        TopMost = true;

        // Header section
        var headerPanel = new Panel
        {
            Height = 40,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 12)
        };

        _titleLabel = new Label
        {
            Text = "WH Stats",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Dock = DockStyle.Left,
            AutoSize = true
        };

        _dateRangeLabel = new Label
        {
            Font = new Font("Segoe UI", 10),
            ForeColor = SystemColors.GrayText,
            Dock = DockStyle.Right,
            AutoSize = true,
            TextAlign = ContentAlignment.TopRight
        };

        _loadingSpinner = new PictureBox
        {
            Width = 16,
            Height = 16,
            Dock = DockStyle.Right,
            Margin = new Padding(0, 0, 8, 0),
            Visible = false
        };

        headerPanel.Controls.Add(_dateRangeLabel);
        headerPanel.Controls.Add(_loadingSpinner);
        headerPanel.Controls.Add(_titleLabel);

        // Summary section
        var summaryLabel = new Label
        {
            Text = "Summary",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Height = 20,
            Dock = DockStyle.Top
        };

        _summaryLayout = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Dock = DockStyle.Top,
            Height = 80,
            Margin = new Padding(0, 8, 0, 8)
        };
        _summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        // Stat chips
        _bookedLabel = CreateStatChip("Booked", "0%", "0h");
        _clockedLabel = CreateStatChip("Clocked", "0%", "0h");

        _summaryLayout.Controls.Add(_bookedLabel, 0, 0);
        _summaryLayout.Controls.Add(_clockedLabel, 1, 0);

        // Days section
        var daysLabel = new Label
        {
            Text = "Days",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Height = 20,
            Dock = DockStyle.Top
        };

        _daysPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Margin = new Padding(0, 12, 0, 0)
        };

        // Error display
        _errorLabel = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.Red,
            Dock = DockStyle.Top,
            Height = 60,
            AutoSize = false,
            Visible = false,
            Margin = new Padding(0, 0, 0, 12)
        };

        // Content panel (scrollable)
        _contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true
        };

        _contentPanel.Controls.Add(_daysPanel);
        _contentPanel.Controls.Add(daysLabel);
        _contentPanel.Controls.Add(_summaryLayout);
        _contentPanel.Controls.Add(summaryLabel);
        _contentPanel.Controls.Add(_errorLabel);

        // Assemble form
        Controls.Add(_contentPanel);
        Controls.Add(headerPanel);

        // Load initial data
        RefreshDisplay();
    }

    private Label CreateStatChip(string title, string percentage, string absolute)
    {
        var chip = new Label
        {
            Text = $"{title}\n{percentage}\n{absolute}",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 9),
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(4)
        };
        return chip;
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (InvokeRequired)
        {
            Invoke(() => RefreshDisplay());
        }
        else
        {
            RefreshDisplay();
        }
    }

    private void RefreshDisplay()
    {
        _loadingSpinner.Visible = _viewModel.IsLoading;

        if (!string.IsNullOrEmpty(_viewModel.ErrorMessage))
        {
            _errorLabel.Visible = true;
            _errorLabel.Text = $"Error: {_viewModel.ErrorMessage}";
            _summaryLayout.Visible = false;
            _daysPanel.Visible = false;
            return;
        }

        _errorLabel.Visible = false;

        if (_viewModel.Stats != null)
        {
            var stats = _viewModel.Stats;
            _summaryLayout.Visible = true;
            _daysPanel.Visible = true;

            // Update date range
            if (stats.Meta.DateRange != null)
            {
                var fromFormatted = Formatting.Date(stats.Meta.DateRange.From);
                var toFormatted = Formatting.Date(stats.Meta.DateRange.To);
                _dateRangeLabel.Text = $"{fromFormatted} - {toFormatted}";
            }

            // Update summary
            UpdateSummaryChips(stats.Summary);

            // Update days
            UpdateDaysList(stats.Days, stats.Summary.TargetHoursPerDay);
        }
    }

    private void UpdateSummaryChips(Summary summary)
    {
        _bookedLabel.Text = $"Booked\n{summary.Percentages.Booked}%\n{Formatting.Hours(summary.Booked.Total)}h";
        _clockedLabel.Text = $"Clocked\n{summary.Percentages.Clocked}%\n{Formatting.Hours(summary.Clocked.Total)}h";
    }

    private void UpdateDaysList(List<Models.Day> days, double targetHours)
    {
        _daysPanel.Controls.Clear();

        var orderedDays = days.OrderByDescending(d => d.Date).ToList();
        var effectiveTarget = targetHours > 0 ? targetHours : 8.0;

        var y = 0;
        foreach (var day in orderedDays)
        {
            var dayCard = CreateDayCard(day, effectiveTarget);
            dayCard.Location = new Point(0, y);
            _daysPanel.Controls.Add(dayCard);
            y += dayCard.Height + 8;
        }
    }

    private Panel CreateDayCard(Models.Day day, double targetHours)
    {
        var card = new Panel
        {
            Height = 60,
            Width = _daysPanel.Width - 20,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = SystemColors.Window
        };

        var dayLabel = new Label
        {
            Text = $"{day.DayName} {Formatting.Date(day.Date)}",
            TextAlign = ContentAlignment.TopLeft,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Location = new Point(4, 4),
            AutoSize = true
        };

        var bookedLabel = new Label
        {
            Text = $"Booked: {Formatting.Hours(day.NetBooked)}h",
            TextAlign = ContentAlignment.BottomLeft,
            Font = new Font("Segoe UI", 9),
            Location = new Point(4, 22),
            AutoSize = true
        };

        var clockedLabel = new Label
        {
            Text = $"Clocked: {Formatting.Hours(day.Clocked)}h",
            TextAlign = ContentAlignment.BottomLeft,
            Font = new Font("Segoe UI", 9),
            Location = new Point(200, 22),
            AutoSize = true,
            ForeColor = SystemColors.GrayText
        };

        card.Controls.Add(dayLabel);
        card.Controls.Add(bookedLabel);
        card.Controls.Add(clockedLabel);

        return card;
    }

    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        Hide();
    }
}
