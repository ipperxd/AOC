using Xunit;

namespace AOC.UnitTests;

public class AOC2019UnitTest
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
        "100756",
       };

        AOC_2019.Day1Solution day1Solution = new AOC_2019.Day1Solution();
        // Act
        result = day1Solution.SolutionPart1(TestData);
        // Assert
        Assert.Equal(33583, result);
    }

    [Fact]
    public void Day1Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "100756",
       };

        AOC_2019.Day1Solution day1Solution = new AOC_2019.Day1Solution();
        // Act
        result = day1Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(50346, result);
    }
}
