using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC.UnitTests;
public class AOC2023UnitTest
{
    [Fact]
    public void Day1Part1()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
        {
            "1abc2",
            "pqr3stu8vwx",
            "a1b2c3d4e5f",
            "treb7uchet"
        };

        // Act
        AOC_2023.Day1Solution day1Solution = new AOC_2023.Day1Solution();
        result = day1Solution.SolutionPart1(TestData);

        // Assert
         Assert.Equal(142, result);
    }

    [Fact]
    public void Day1Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
        {
            "two1nine",
            "eightwothree",
            "abcone2threexyz",
            "xtwone3four",
            "4nineeightseven2",
            "zoneight234",
            "7pqrstsixteen"
        };

        // Act
        AOC_2023.Day1Solution day1Solution = new AOC_2023.Day1Solution();
        result = day1Solution.SolutionPart2(TestData);

        // Assert
        Assert.Equal(281, result);
    }

    //[Fact]
    //public void Day2Part1()
    //{
    //    // Arrange
    //    var result = 0;

    //    var TestData = new string[]
    //    {
    //        "Game 1: 3 blue, 4 red; 1 red, 2 green, 6 blue; 2 green",
    //        "Game 2: 1 blue, 2 green; 3 green, 4 blue, 1 red; 1 green, 1 blue",
    //        "Game 3: 8 green, 6 blue, 20 red; 5 blue, 4 red, 13 green; 5 green, 1 red",
    //        "Game 4: 1 green, 3 red, 6 blue; 3 green, 6 red; 3 green, 15 blue, 14 red",
    //        "Game 5: 6 red, 1 blue, 3 green; 2 blue, 1 red, 2 green"
    //    };

    //    // Act
    //    AOC_2023.Day2Solution day2Solution = new AOC_2023.Day2Solution();
    //    result = day2Solution.SolutionPart1(TestData);

    //    // Assert
    //    Assert.Equal(0, result);

    //}


    [Fact]
    public void Day3Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day3Solution day3Solution = new AOC_2023.Day3Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day3Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day3Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day3Solution day3Solution = new AOC_2023.Day3Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day3Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day4Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day4Solution day4Solution = new AOC_2023.Day4Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day4Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day4Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day4Solution day4Solution = new AOC_2023.Day4Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day4Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day5Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day5Solution day5Solution = new AOC_2023.Day5Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day5Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day5Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day5Solution day5Solution = new AOC_2023.Day5Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day5Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day6Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day6Solution day6Solution = new AOC_2023.Day6Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day6Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day6Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day6Solution day6Solution = new AOC_2023.Day6Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day6Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day7Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day7Solution day7Solution = new AOC_2023.Day7Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day7Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day7Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day7Solution day7Solution = new AOC_2023.Day7Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day7Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day8Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day8Solution day8Solution = new AOC_2023.Day8Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day8Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day8Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day8Solution day8Solution = new AOC_2023.Day8Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day8Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day9Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day9Solution day9Solution = new AOC_2023.Day9Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day9Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day9Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day9Solution day9Solution = new AOC_2023.Day9Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day9Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day10Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day10Solution day10Solution = new AOC_2023.Day10Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day10Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day10Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day10Solution day10Solution = new AOC_2023.Day10Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day10Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day11Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day11Solution day11Solution = new AOC_2023.Day11Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day11Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day11Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day11Solution day11Solution = new AOC_2023.Day11Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day11Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day12Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day12Solution day12Solution = new AOC_2023.Day12Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day12Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day12Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day12Solution day12Solution = new AOC_2023.Day12Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day12Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day13Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day13Solution day13Solution = new AOC_2023.Day13Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day13Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day13Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day13Solution day13Solution = new AOC_2023.Day13Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day13Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day14Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day14Solution day14Solution = new AOC_2023.Day14Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day14Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day14Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day14Solution day14Solution = new AOC_2023.Day14Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day14Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day15Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day15Solution day15Solution = new AOC_2023.Day15Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day15Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day15Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day15Solution day15Solution = new AOC_2023.Day15Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day15Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day16Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day16Solution day16Solution = new AOC_2023.Day16Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day16Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day16Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day16Solution day16Solution = new AOC_2023.Day16Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day16Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day17Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day17Solution day17Solution = new AOC_2023.Day17Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day17Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day17Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day17Solution day17Solution = new AOC_2023.Day17Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day17Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day18Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day18Solution day18Solution = new AOC_2023.Day18Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day18Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day18Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day18Solution day18Solution = new AOC_2023.Day18Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day18Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day19Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day19Solution day19Solution = new AOC_2023.Day19Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day19Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day19Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day19Solution day19Solution = new AOC_2023.Day19Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day19Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day20Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day20Solution day20Solution = new AOC_2023.Day20Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day20Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day20Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day20Solution day20Solution = new AOC_2023.Day20Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day20Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day21Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day21Solution day21Solution = new AOC_2023.Day21Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day21Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day21Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day21Solution day21Solution = new AOC_2023.Day21Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day21Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day22Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day22Solution day22Solution = new AOC_2023.Day22Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day22Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day22Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day22Solution day22Solution = new AOC_2023.Day22Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day22Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day23Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day23Solution day23Solution = new AOC_2023.Day23Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day23Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day23Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day23Solution day23Solution = new AOC_2023.Day23Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day23Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day24Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day24Solution day24Solution = new AOC_2023.Day24Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day24Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day24Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day24Solution day24Solution = new AOC_2023.Day24Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day24Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day25Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day25Solution day25Solution = new AOC_2023.Day25Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day25Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day25Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2023.Day25Solution day25Solution = new AOC_2023.Day25Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day25Solution.SolutionPart2(TestData));
    }
}