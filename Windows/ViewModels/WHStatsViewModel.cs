using System;
using System.ComponentModel;
using System.Threading.Tasks;
using WHStatsBar.Models;
using WHStatsBar.Services;

namespace WHStatsBar.ViewModels;

/// <summary>
/// ViewModel for WHStats data and state management
/// Mirrors WHStatsViewModel.swift
/// </summary>
public class WHStatsViewModel : INotifyPropertyChanged
{
    private readonly WHStatsService _service = new();

    private WHStatsResponse? _stats;
    private bool _isLoading;
    private string? _errorMessage;
    private DateTime? _lastUpdated;

    public WHStatsResponse? Stats
    {
        get => _stats;
        private set
        {
            if (_stats != value)
            {
                _stats = value;
                OnPropertyChanged(nameof(Stats));
                OnPropertyChanged(nameof(MenuTitle));
            }
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (_isLoading != value)
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (_errorMessage != value)
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }
    }

    public DateTime? LastUpdated
    {
        get => _lastUpdated;
        private set
        {
            if (_lastUpdated != value)
            {
                _lastUpdated = value;
                OnPropertyChanged(nameof(LastUpdated));
            }
        }
    }

    /// <summary>
    /// Menu title showing booked percentage (e.g., "87%")
    /// </summary>
    public string MenuTitle
    {
        get
        {
            if (Stats?.Summary.Percentages.Booked is > 0)
            {
                return $"{Stats.Summary.Percentages.Booked}%";
            }

            return "WH";
        }
    }

    /// <summary>
    /// Refresh stats from service
    /// </summary>
    public async Task RefreshAsync()
    {
        IsLoading = true;
        try
        {
            Stats = await _service.FetchStatsAsync();
            LastUpdated = DateTime.Now;
            ErrorMessage = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Stats = null;
        }
        finally
        {
            IsLoading = false;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
