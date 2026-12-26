using System.IO;
using AOC.Interface;

namespace AOC.Api.Services;

/// <summary>
/// Option C - Repository Pattern (Implementation)
/// Encapsulates all file-system access for puzzle input data.
/// The controller never calls File.ReadAllLines or Path.Combine directly;
/// it delegates to this repository.
///
/// Data files live at the solution root: AOC_{year}/data/{year}Day{day}.txt.
/// Because the API runs from AOC.Api/bin/..., a relative path like
/// "AOC_2025/data/..." would resolve against the wrong working directory.
/// This repository searches upward from the assembly location to find the
/// solution-root data folder, mirroring SharedUtilities.FindDataDirectory
/// in the AOC console project.
/// </summary>
public class PuzzleDataRepository : IPuzzleDataRepository
{
    /// <summary>
    /// Returns the puzzle input lines for a given year and day.
    /// Looks for AOC_{year}/data/{year}Day{day}.txt relative to the solution root.
    /// </summary>
    public string[] GetDayData(int year, int day)
    {
        var dataDir = FindDataDirectory(year);
        if (dataDir == null)
        {
            return Array.Empty<string>();
        }

        var path = Path.Combine(dataDir, $"{year}Day{day}.txt");
        if (File.Exists(path))
        {
            return File.ReadAllLines(path);
        }
        return Array.Empty<string>();
    }

    public bool DayDataExists(int year, int day)
    {
        var dataDir = FindDataDirectory(year);
        if (dataDir == null)
        {
            return false;
        }

        var path = Path.Combine(dataDir, $"{year}Day{day}.txt");
        return File.Exists(path);
    }

    /// <summary>
    /// Searches upward from the assembly's bin directory for a folder named
    /// AOC_{year}/data, returning its full path or null when not found.
    /// </summary>
    private static string? FindDataDirectory(int year)
    {
        var yearDataName = $"AOC_{year}" + Path.DirectorySeparatorChar + "data";
        var assemblyDir = Path.GetDirectoryName(typeof(PuzzleDataRepository).Assembly.Location);
        if (assemblyDir == null)
        {
            return null;
        }

        var searchDir = assemblyDir;
        for (int i = 0; i < 10; i++)
        {
            var candidate = Path.Combine(searchDir, yearDataName);
            if (Directory.Exists(candidate))
            {
                return candidate;
            }

            var parent = Path.GetDirectoryName(searchDir);
            if (parent == null)
            {
                break;
            }
            searchDir = parent;
        }

        // Fallback: current working directory (useful when launched from solution root).
        var fallback = Path.Combine(Directory.GetCurrentDirectory(), yearDataName);
        if (Directory.Exists(fallback))
        {
            return fallback;
        }

        return null;
    }
}
