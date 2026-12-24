using Xunit;

namespace AOC2018UnitTest;

public class AOC2018UnitTest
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
        "+1",
        "+1",
        "+1"
       };

        AOC_2018.Day1Solution day1Solution = new AOC_2018.Day1Solution();
        // Act
        result = day1Solution.SolutionPart1(TestData);
        // Assert
        Assert.Equal(3, result);
    }
    [Fact]
    public void Day1Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "+7",
        "+7",
        "-2",
        "-7",
        "-4"
       };

        AOC_2018.Day1Solution day1Solution = new AOC_2018.Day1Solution();
        // Act
        result = day1Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(14, result);
    }
}
