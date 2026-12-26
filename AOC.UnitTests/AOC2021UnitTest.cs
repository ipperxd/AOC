using Xunit;

namespace AOC.UnitTests;

public class AOC2021UnitTest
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
        "199",
        "200",
        "208",
        "210",
        "200",
        "207",
        "240",
        "269",
        "260",
        "263"
       };

        AOC_2021.Day1Solution day1Solution = new AOC_2021.Day1Solution();
        // Act
        result = day1Solution.SolutionPart1(TestData);
        // Assert
        Assert.Equal(7, result);
    }
    [Fact]
    public void Day1Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "199",
        "200",
        "208",
        "210",
        "200",
        "207",
        "240",
        "269",
        "260",
        "263"
       };

        AOC_2021.Day1Solution day1Solution = new AOC_2021.Day1Solution();
        // Act
        result = day1Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(5, result);
    }
}
