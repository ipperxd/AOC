using AOC.Interface;

namespace AOC_2021;
public class FacadeYear2021 : IAocFacade
{
    private readonly Day1Solution _day1Solution = new Day1Solution();
    private readonly Day2Solution _day2Solution = new Day2Solution();

    public int Day1Part1(string[] data) => _day1Solution.SolutionPart1(data);
    public int Day1Part2(string[] data) => _day1Solution.SolutionPart2(data);
    public int Day2Part1(string[] data) => _day2Solution.SolutionPart1(data);
    public int Day2Part2(string[] data) => _day2Solution.SolutionPart2(data);
}