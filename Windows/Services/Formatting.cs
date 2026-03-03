using System;
using System.Globalization;

namespace WHStatsBar.Services;

/// <summary>
/// Formatting utilities mirroring Formatting.swift
/// </summary>
public static class Formatting
{
    private static readonly NumberFormatInfo HoursFormatter = new()
    {
        NumberDecimalDigits = 2,
        NumberDecimalSeparator = ".",
        NumberGroupSeparator = "",
        PercentDecimalDigits = 2
    };

    /// <summary>
    /// Format hours as decimal with 0-2 fractional digits
    /// </summary>
    public static string Hours(double value)
    {
        // Remove trailing zeros and unnecessary decimal point
        return value.ToString("F2", HoursFormatter).TrimEnd('0').TrimEnd('.');
    }

    /// <summary>
    /// Parse ISO 8601 date (yyyy-MM-dd) and format as locale-specific (dd.MM.yyyy for German locale)
    /// </summary>
    public static string Date(string rawValue)
    {
        try
        {
            var date = DateTime.ParseExact(rawValue, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            // Use German locale to match Swift version (de_DE)
            return date.ToString("dd.MM.yyyy", new CultureInfo("de-DE"));
        }
        catch
        {
            // Return raw value if parsing fails
        }

        return rawValue;
    }

    /// <summary>
    /// Get day name from ISO date
    /// </summary>
    public static string DayName(string isoDate)
    {
        try
        {
            var date = DateTime.ParseExact(isoDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            return date.ToString("ddd", new CultureInfo("de-DE"));
        }
        catch
        {
            // Return empty if parsing fails
        }

        return string.Empty;
    }
}
