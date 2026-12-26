using System;
using System.Collections.Generic;
using AOC.Interface;

namespace AOC_2018;
public class FacadeYear2018 : IAocFacade
{
    private readonly Day1Solution _day1Solution = new Day1Solution();
    private readonly Day2Solution _day2Solution = new Day2Solution();
    private readonly Day3Solution _day3Solution = new Day3Solution();
    private readonly Day4Solution _day4Solution = new Day4Solution();
    private readonly Day5Solution _day5Solution = new Day5Solution();
    private readonly Day6Solution _day6Solution = new Day6Solution();
    private readonly Day7Solution _day7Solution = new Day7Solution();
    private readonly Day8Solution _day8Solution = new Day8Solution();
    private readonly Day9Solution _day9Solution = new Day9Solution();
    private readonly Day10Solution _day10Solution = new Day10Solution();
    private readonly Day11Solution _day11Solution = new Day11Solution();
    private readonly Day12Solution _day12Solution = new Day12Solution();
    private readonly Day13Solution _day13Solution = new Day13Solution();
    private readonly Day14Solution _day14Solution = new Day14Solution();
    private readonly Day15Solution _day15Solution = new Day15Solution();
    private readonly Day16Solution _day16Solution = new Day16Solution();
    private readonly Day17Solution _day17Solution = new Day17Solution();
    private readonly Day18Solution _day18Solution = new Day18Solution();
    private readonly Day19Solution _day19Solution = new Day19Solution();
    private readonly Day20Solution _day20Solution = new Day20Solution();
    private readonly Day21Solution _day21Solution = new Day21Solution();
    private readonly Day22Solution _day22Solution = new Day22Solution();
    private readonly Day23Solution _day23Solution = new Day23Solution();
    private readonly Day24Solution _day24Solution = new Day24Solution();
    private readonly Day25Solution _day25Solution = new Day25Solution();

    public int TotalDays => 25;

    public IEnumerable<int> GetImplementedDays() => new[] { 1, 2 };

    public int Day1Part1(string[] data) => _day1Solution.SolutionPart1(data);
    public int Day1Part2(string[] data) => _day1Solution.SolutionPart2(data);
    public int Day2Part1(string[] data) => _day2Solution.SolutionPart1(data);
    public int Day2Part2(string[] data) => _day2Solution.SolutionPart2(data);
    public int Day3Part1(string[] data) => _day3Solution.SolutionPart1(data);
    public int Day3Part2(string[] data) => _day3Solution.SolutionPart2(data);
    public int Day4Part1(string[] data) => _day4Solution.SolutionPart1(data);
    public int Day4Part2(string[] data) => _day4Solution.SolutionPart2(data);
    public int Day5Part1(string[] data) => _day5Solution.SolutionPart1(data);
    public int Day5Part2(string[] data) => _day5Solution.SolutionPart2(data);
    public int Day6Part1(string[] data) => _day6Solution.SolutionPart1(data);
    public int Day6Part2(string[] data) => _day6Solution.SolutionPart2(data);
    public int Day7Part1(string[] data) => _day7Solution.SolutionPart1(data);
    public int Day7Part2(string[] data) => _day7Solution.SolutionPart2(data);
    public int Day8Part1(string[] data) => _day8Solution.SolutionPart1(data);
    public int Day8Part2(string[] data) => _day8Solution.SolutionPart2(data);
    public int Day9Part1(string[] data) => _day9Solution.SolutionPart1(data);
    public int Day9Part2(string[] data) => _day9Solution.SolutionPart2(data);
    public int Day10Part1(string[] data) => _day10Solution.SolutionPart1(data);
    public int Day10Part2(string[] data) => _day10Solution.SolutionPart2(data);
    public int Day11Part1(string[] data) => _day11Solution.SolutionPart1(data);
    public int Day11Part2(string[] data) => _day11Solution.SolutionPart2(data);
    public int Day12Part1(string[] data) => _day12Solution.SolutionPart1(data);
    public int Day12Part2(string[] data) => _day12Solution.SolutionPart2(data);
    public int Day13Part1(string[] data) => _day13Solution.SolutionPart1(data);
    public int Day13Part2(string[] data) => _day13Solution.SolutionPart2(data);
    public int Day14Part1(string[] data) => _day14Solution.SolutionPart1(data);
    public int Day14Part2(string[] data) => _day14Solution.SolutionPart2(data);
    public int Day15Part1(string[] data) => _day15Solution.SolutionPart1(data);
    public int Day15Part2(string[] data) => _day15Solution.SolutionPart2(data);
    public int Day16Part1(string[] data) => _day16Solution.SolutionPart1(data);
    public int Day16Part2(string[] data) => _day16Solution.SolutionPart2(data);
    public int Day17Part1(string[] data) => _day17Solution.SolutionPart1(data);
    public int Day17Part2(string[] data) => _day17Solution.SolutionPart2(data);
    public int Day18Part1(string[] data) => _day18Solution.SolutionPart1(data);
    public int Day18Part2(string[] data) => _day18Solution.SolutionPart2(data);
    public int Day19Part1(string[] data) => _day19Solution.SolutionPart1(data);
    public int Day19Part2(string[] data) => _day19Solution.SolutionPart2(data);
    public int Day20Part1(string[] data) => _day20Solution.SolutionPart1(data);
    public int Day20Part2(string[] data) => _day20Solution.SolutionPart2(data);
    public int Day21Part1(string[] data) => _day21Solution.SolutionPart1(data);
    public int Day21Part2(string[] data) => _day21Solution.SolutionPart2(data);
    public int Day22Part1(string[] data) => _day22Solution.SolutionPart1(data);
    public int Day22Part2(string[] data) => _day22Solution.SolutionPart2(data);
    public int Day23Part1(string[] data) => _day23Solution.SolutionPart1(data);
    public int Day23Part2(string[] data) => _day23Solution.SolutionPart2(data);
    public int Day24Part1(string[] data) => _day24Solution.SolutionPart1(data);
    public int Day24Part2(string[] data) => _day24Solution.SolutionPart2(data);
    public int Day25Part1(string[] data) => _day25Solution.SolutionPart1(data);
    public int Day25Part2(string[] data) => _day25Solution.SolutionPart2(data);

    /// <summary>
    /// Strategy Pattern entry point - dispatches to the correct day/part method.
    /// Allows the controller to call SolvePart(day, part, data) without reflection.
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
        (6, 1) => Day6Part1(data),
        (6, 2) => Day6Part2(data),
        (7, 1) => Day7Part1(data),
        (7, 2) => Day7Part2(data),
        (8, 1) => Day8Part1(data),
        (8, 2) => Day8Part2(data),
        (9, 1) => Day9Part1(data),
        (9, 2) => Day9Part2(data),
        (10, 1) => Day10Part1(data),
        (10, 2) => Day10Part2(data),
        (11, 1) => Day11Part1(data),
        (11, 2) => Day11Part2(data),
        (12, 1) => Day12Part1(data),
        (12, 2) => Day12Part2(data),
        (13, 1) => Day13Part1(data),
        (13, 2) => Day13Part2(data),
        (14, 1) => Day14Part1(data),
        (14, 2) => Day14Part2(data),
        (15, 1) => Day15Part1(data),
        (15, 2) => Day15Part2(data),
        (16, 1) => Day16Part1(data),
        (16, 2) => Day16Part2(data),
        (17, 1) => Day17Part1(data),
        (17, 2) => Day17Part2(data),
        (18, 1) => Day18Part1(data),
        (18, 2) => Day18Part2(data),
        (19, 1) => Day19Part1(data),
        (19, 2) => Day19Part2(data),
        (20, 1) => Day20Part1(data),
        (20, 2) => Day20Part2(data),
        (21, 1) => Day21Part1(data),
        (21, 2) => Day21Part2(data),
        (22, 1) => Day22Part1(data),
        (22, 2) => Day22Part2(data),
        (23, 1) => Day23Part1(data),
        (23, 2) => Day23Part2(data),
        (24, 1) => Day24Part1(data),
        (24, 2) => Day24Part2(data),
        (25, 1) => Day25Part1(data),
        (25, 2) => Day25Part2(data),
        _ => throw new NotSupportedException($"Day {day} Part {part} is not implemented for year 2018.")
    };
}