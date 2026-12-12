using Xunit;

namespace AOC2015UnitTest;

public class AOC2015UnitTest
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
        "()()"
       };

        AOC_2015.Day1Solution day1Solution = new AOC_2015.Day1Solution();
        // Act
        result = day1Solution.SolutionPart1(TestData);
        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Day1Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "()())"
       };

        AOC_2015.Day1Solution day1Solution = new AOC_2015.Day1Solution();
        // Act
        result = day1Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Day2Part1()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "2x3x4"
       };

        AOC_2015.Day2Solution day2Solution = new AOC_2015.Day2Solution();
        // Act
        result = day2Solution.SolutionPart1(TestData);
        // Assert
        Assert.Equal(58, result);
    }

    [Fact]
    public void Day2Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "()())"
       };

        AOC_2015.Day2Solution day2Solution = new AOC_2015.Day2Solution();
        // Act
        result = day2Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(5, result);
    }
}
