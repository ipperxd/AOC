using AOC.Interface;

namespace AOC_2020;
public class FacadeYear2020 : IAocFacade
{
    private readonly Day1Solution _day1Solution = new Day1Solution();
    private readonly Day2Solution _day2Solution = new Day2Solution();

    public int Day1Part1(string[] data) => _day1Solution.SolutionPart1(data);
    public int Day1Part2(string[] data) => _day1Solution.SolutionPart2(data);
    public int Day2Part1(string[] data) => _day2Solution.SolutionPart1(data);
    public int Day2Part2(string[] data) => _day2Solution.SolutionPart2(data);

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
        _ => throw new NotSupportedException($"Day {day} Part {part} is not implemented for year 2020.")
    };
}