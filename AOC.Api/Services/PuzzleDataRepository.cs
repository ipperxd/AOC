using System.IO;
using AOC.Interface;

namespace AOC.Api.Services;

/// <summary>
/// Option C - Repository Pattern (Implementation)
/// Encapsulates all file-system access for puzzle input data.
/// The controller never calls File.ReadAllLines or Path.Combine directly;
/// it delegates to this repository.
/// </summary>
public class PuzzleDataRepository : IPuzzleDataRepository
{
    private const string DataRootPattern = "AOC_{0}/data";

    /// <summary>
    /// Returns the puzzle input lines for a given year and day.
    /// Looks for AOC_{year}/data/{year}Day{day}.txt relative to the content root.
    /// </summary>
    public string[] GetDayData(int year, int day)
    {
        var path = Path.Combine($"AOC_{year}", "data", $"{year}Day{day}.txt");
        if (File.Exists(path))
        {
            return File.ReadAllLines(path);
        }
        return Array.Empty<string>();
    }

    public bool DayDataExists(int year, int day)
    {
        var path = Path.Combine($"AOC_{year}", "data", $"{year}Day{day}.txt");
        return File.Exists(path);
    }
}
