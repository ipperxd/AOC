using Xunit;

namespace AOC.UnitTests;

public class AOC2026UnitTest
{
    [Fact]
    public void ProjectReferenceLoads() => Assert.True(true);

    [Fact]
    public void Day1Part1()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "57",
        "57",
        "55",
        "57",
        "76",
        "78",
        "57",
        "45",
        "43",
        "78",
        "43",
        "76",
        "43",
        "78",
        "57",
        "45",
        "57",
        "76",
        "43",
        "43",
        "76"
       };

        AOC_2026.Day1Solution day1Solution = new AOC_2026.Day1Solution();
        // Act
        result = day1Solution.SolutionPart1(TestData);
        // Assert
        Assert.Equal(186276, result);
    }

    [Fact]
    public void Day1Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "57",
        "57",
        "55",
        "57",
        "76",
        "78",
        "57",
        "45",
        "43",
        "78",
        "43",
        "76",
        "43",
        "78",
        "57",
        "45",
        "57",
        "76",
        "43",
        "43",
        "76"
       };

        AOC_2026.Day1Solution day1Solution = new AOC_2026.Day1Solution();
        // Act
        result = day1Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(193050, result);
    }

    [Fact]
    public void Day2Part1()
    {

        // arrange
        var TestData1 = new string[] { "roygbv" };
        var TestData2 = new string[] { "vbgyor" };
        var TestData3 = new string[] { "vvvvvv" };

        AOC_2026.Day2Solution day2Solution = new AOC_2026.Day2Solution();
        // Act
        var result1 = day2Solution.SolutionPart1(TestData1);
        var result2 = day2Solution.SolutionPart1(TestData2);
        var result3 = day2Solution.SolutionPart1(TestData3);
        // Assert
        Assert.Equal(11, result1);
        Assert.Equal(30, result2);
        Assert.Equal(35, result3);
    }

    [Fact]
    public void Day2Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[] { "rybryb" };

        AOC_2026.Day2Solution day2Solution = new AOC_2026.Day2Solution();
        // Act
        result = day2Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(32, result);
    }

    [Fact]
    public void Day3Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day3Solution day3Solution = new AOC_2026.Day3Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day3Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day3Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day3Solution day3Solution = new AOC_2026.Day3Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day3Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day4Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day4Solution day4Solution = new AOC_2026.Day4Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day4Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day4Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day4Solution day4Solution = new AOC_2026.Day4Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day4Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day5Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day5Solution day5Solution = new AOC_2026.Day5Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day5Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day5Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day5Solution day5Solution = new AOC_2026.Day5Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day5Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day6Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day6Solution day6Solution = new AOC_2026.Day6Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day6Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day6Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day6Solution day6Solution = new AOC_2026.Day6Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day6Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day7Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day7Solution day7Solution = new AOC_2026.Day7Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day7Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day7Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day7Solution day7Solution = new AOC_2026.Day7Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day7Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day8Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day8Solution day8Solution = new AOC_2026.Day8Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day8Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day8Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day8Solution day8Solution = new AOC_2026.Day8Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day8Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day9Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day9Solution day9Solution = new AOC_2026.Day9Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day9Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day9Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day9Solution day9Solution = new AOC_2026.Day9Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day9Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day10Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day10Solution day10Solution = new AOC_2026.Day10Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day10Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day10Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day10Solution day10Solution = new AOC_2026.Day10Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day10Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day11Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day11Solution day11Solution = new AOC_2026.Day11Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day11Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day11Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day11Solution day11Solution = new AOC_2026.Day11Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day11Solution.SolutionPart2(TestData));
    }

    [Fact]
    public void Day12Part1()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day12Solution day12Solution = new AOC_2026.Day12Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day12Solution.SolutionPart1(TestData));
    }

    [Fact]
    public void Day12Part2()
    {
        // Arrange
        var TestData = new string[] { };
        AOC_2026.Day12Solution day12Solution = new AOC_2026.Day12Solution();
        // Act & Assert
        Assert.Throws<NotImplementedException>(() => day12Solution.SolutionPart2(TestData));
    }
}