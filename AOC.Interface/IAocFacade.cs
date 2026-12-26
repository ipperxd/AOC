using System;

namespace AOC.Interface;

/// <summary>
/// Strategy Pattern interface for year-specific puzzle solvers.
/// Each year project implements this interface to provide solutions
/// for its days. The controller delegates to the appropriate strategy
/// without knowing the concrete type.
///
/// Methods return object to accommodate both int and long results
/// across different years/days (e.g. Day2Part1 may return long).
/// </summary>
public interface IAocFacade
{
    /// <summary>Solves a specific day/part for this year.</summary>
    /// <param name="day">The day number (1-25).</param>
    /// <param name="part">The part number (1 or 2).</param>
    /// <param name="data">The puzzle input lines.</param>
    /// <returns>The solution result.</returns>
    object SolvePart(int day, int part, string[] data);

    /// <summary>Total number of days in the calendar for this year (e.g. 25 or 12).</summary>
    int TotalDays { get; }

    /// <summary>Day numbers that have real solutions implemented (the rest are stubs).</summary>
    IEnumerable<int> GetImplementedDays();

    // Convenience methods for Day 1 and Day 2 (kept for backward compatibility
    // with existing facade implementations that define them directly).
    int Day1Part1(string[] data);
    int Day1Part2(string[] data);
    int Day2Part1(string[] data);
    int Day2Part2(string[] data);
}
