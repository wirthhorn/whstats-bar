using System;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WHStatsBar.Models;

namespace WHStatsBar.Services;

/// <summary>
/// Exception types for WHStats service errors
/// </summary>
public class WHStatsServiceException : Exception
{
    public WHStatsServiceException(string message) : base(message) { }
}

/// <summary>
/// Service for fetching and parsing WHStats data
/// Mirrors WHStatsService.swift functionality
/// </summary>
public class WHStatsService
{
    private readonly string _shellCommand = "bun x whstats --json";

    /// <summary>
    /// Fetch stats from whstats command and parse JSON response
    /// </summary>
    public async Task<WHStatsResponse> FetchStatsAsync()
    {
        try
        {
            var output = await RunWhstatsCommandAsync();
            var response = ParseJsonResponse(output);
            return response;
        }
        catch (WHStatsServiceException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new WHStatsServiceException($"Unexpected error: {ex.Message}");
        }
    }

    /// <summary>
    /// Execute the bun whstats command and return output
    /// </summary>
    private async Task<string> RunWhstatsCommandAsync()
    {
        return await Task.Run(() =>
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c {_shellCommand}",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                        WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
                    }
                };

                process.Start();

                var output = process.StandardOutput.ReadToEnd();
                var error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    var errorMsg = string.IsNullOrWhiteSpace(error) ? output : error;
                    throw new WHStatsServiceException($"Command failed with exit code {process.ExitCode}: {errorMsg.Trim()}");
                }

                if (string.IsNullOrWhiteSpace(output))
                {
                    throw new WHStatsServiceException("Command output is empty");
                }

                return output;
            }
            catch (WHStatsServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WHStatsServiceException($"Failed to run whstats command: {ex.Message}");
            }
        });
    }

    /// <summary>
    /// Parse JSON response from whstats command
    /// </summary>
    private WHStatsResponse ParseJsonResponse(string json)
    {
        try
        {
            // Sanitize JSON: extract content between first { and last }
            var trimmed = json.Trim();
            var startIdx = trimmed.IndexOf('{');
            var endIdx = trimmed.LastIndexOf('}');

            if (startIdx == -1 || endIdx == -1 || startIdx > endIdx)
            {
                throw new WHStatsServiceException("No valid JSON object found in command output");
            }

            var jsonToParse = trimmed.Substring(startIdx, endIdx - startIdx + 1);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = false
            };

            var response = JsonSerializer.Deserialize<WHStatsResponse>(jsonToParse, options);
            if (response == null)
            {
                throw new WHStatsServiceException("Failed to deserialize JSON response");
            }

            return response;
        }
        catch (WHStatsServiceException)
        {
            throw;
        }
        catch (JsonException ex)
        {
            throw new WHStatsServiceException($"Invalid JSON in command output: {ex.Message}");
        }
    }
}
