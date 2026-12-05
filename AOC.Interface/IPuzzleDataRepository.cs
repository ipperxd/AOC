using System;

namespace AOC.Interface;

/// <summary>
/// Option C - Repository Pattern
/// Abstracts data access so the controller doesn't know about file paths,
/// directory structure, or I/O concerns. This makes the API testable and
/// allows swapping storage (e.g., database, cache) without changing controllers.
/// </summary>
public interface IPuzzleDataRepository
{
    /// <summary>Returns the lines of puzzle input data for a given year/day.</summary>
    string[] GetDayData(int year, int day);

    /// <summary>Returns true if data exists for the given year/day.</summary>
    bool DayDataExists(int year, int day);
}
