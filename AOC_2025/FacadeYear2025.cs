using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AOC.Interface;

namespace AOC_2025;

/// <summary>
/// Strategy Pattern implementation for Advent of Code 2025.
/// Implements IAocFacade so the AocFacadeFactory can discover it via assembly scanning.
/// Covers Days 1-5 with both parts each.
/// </summary>
public class FacadeYear2025 : IAocFacade
{
    private readonly Day1Solution _day1Solution = new();
    private readonly Day2Solution _day2Solution = new();
    private readonly Day3Solution _day3Solution = new();
    private readonly Day4Solution _day4Solution = new();
    private readonly Day5Solution _day5Solution = new();

    public int Day1Part1(string[] data) => _day1Solution.SolutionPart1(data);
    public int Day1Part2(string[] data) => _day1Solution.SolutionPart2(data);
    public int Day2Part1(string[] data) => (int)_day2Solution.SolutionPart1(data);
    public int Day2Part2(string[] data) => (int)_day2Solution.SolutionPart2(data);
    public int Day3Part1(string[] data) => _day3Solution.SolutionPart1(data);
    public long Day3Part2(string[] data) => _day3Solution.SolutionPart2(data);
    public int Day4Part1(string[] data) => _day4Solution.SolutionPart1(data);
    public int Day4Part2(string[] data) => _day4Solution.SolutionPart2(data);
    public long Day5Part1(string[] data) => _day5Solution.SolutionPart1(data);
    public int Day5Part2(string[] data) => _day5Solution.SolutionPart2(data);

    /// <summary>
    /// Strategy Pattern entry point - dispatches to the correct day/part method.
    /// Returns object to accommodate both int and long results.
    /// </summary>
    public object SolvePart(int day, int part, string[] data) => (day, part) switch
    {
        (1, 1) => Day1Part1(data),
        (1, 2) => Day1Part2(data),
        (2, 1) => Day2Part1(data),
        (2, 2) => Day2Part2(data),
        (3, 1) => Day3Part1(data),
        (3, 2) => Day3Part2(data),
        (4, 1) => Day4Part1(data),
        (4, 2) => Day4Part2(data),
        (5, 1) => Day5Part1(data),
        (5, 2) => Day5Part2(data),
        _ => throw new NotSupportedException($"Day {day} Part {part} is not implemented for year 2025.")
    };
}
