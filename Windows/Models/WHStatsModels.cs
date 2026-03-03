using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WHStatsBar.Models;

/// <summary>
/// Root response model for WHStats JSON output
/// </summary>
public class WHStatsResponse
{
    [JsonPropertyName("meta")]
    public Meta Meta { get; set; } = new();

    [JsonPropertyName("days")]
    public List<Day> Days { get; set; } = [];

    [JsonPropertyName("summary")]
    public Summary Summary { get; set; } = new();
}

public class Meta
{
    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;

    [JsonPropertyName("generatedAt")]
    public string GeneratedAt { get; set; } = string.Empty;

    [JsonPropertyName("dateRange")]
    public DateRange DateRange { get; set; } = new();
}

public class DateRange
{
    [JsonPropertyName("from")]
    public string From { get; set; } = string.Empty;

    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;
}

public class Day
{
    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    [JsonPropertyName("dayName")]
    public string DayName { get; set; } = string.Empty;

    [JsonPropertyName("grossBooked")]
    public double GrossBooked { get; set; }

    [JsonPropertyName("netBooked")]
    public double NetBooked { get; set; }

    [JsonPropertyName("clocked")]
    public double Clocked { get; set; }

    [JsonPropertyName("excludedFromNet")]
    public bool ExcludedFromNet { get; set; }

    [JsonPropertyName("entries")]
    public List<Entry> Entries { get; set; } = [];
}

public class Entry
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("project")]
    public Project Project { get; set; } = new();

    [JsonPropertyName("issue")]
    public Issue Issue { get; set; } = new();

    [JsonPropertyName("hours")]
    public double Hours { get; set; }

    [JsonPropertyName("comments")]
    public string Comments { get; set; } = string.Empty;
}

public class Project
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class Issue
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
}

public class Summary
{
    [JsonPropertyName("workdays")]
    public int Workdays { get; set; }

    [JsonPropertyName("targetHoursPerDay")]
    public double TargetHoursPerDay { get; set; }

    [JsonPropertyName("targetTotal")]
    public double TargetTotal { get; set; }

    [JsonPropertyName("hasPartialCurrentDayTarget")]
    public bool HasPartialCurrentDayTarget { get; set; }

    [JsonPropertyName("partialCurrentDayTarget")]
    public double? PartialCurrentDayTarget { get; set; }

    [JsonPropertyName("booked")]
    public Booked Booked { get; set; } = new();

    [JsonPropertyName("clocked")]
    public Clocked Clocked { get; set; } = new();

    [JsonPropertyName("discrepancies")]
    public Discrepancies Discrepancies { get; set; } = new();

    [JsonPropertyName("percentages")]
    public Percentages Percentages { get; set; } = new();

    [JsonPropertyName("currentDate")]
    public string CurrentDate { get; set; } = string.Empty;

    [JsonPropertyName("isClockRunningToday")]
    public bool IsClockRunningToday { get; set; }
}

public class Booked
{
    [JsonPropertyName("total")]
    public double Total { get; set; }

    [JsonPropertyName("past")]
    public double Past { get; set; }

    [JsonPropertyName("today")]
    public double Today { get; set; }
}

public class Clocked
{
    [JsonPropertyName("total")]
    public double Total { get; set; }

    [JsonPropertyName("past")]
    public double Past { get; set; }

    [JsonPropertyName("today")]
    public double Today { get; set; }
}

public class Discrepancies
{
    [JsonPropertyName("booked")]
    public double Booked { get; set; }

    [JsonPropertyName("clocked")]
    public double Clocked { get; set; }
}

public class Percentages
{
    [JsonPropertyName("booked")]
    public int Booked { get; set; }

    [JsonPropertyName("clocked")]
    public int Clocked { get; set; }

    [JsonPropertyName("efficiency")]
    public int Efficiency { get; set; }
}
