using Xunit;

namespace AOC2016UnitTest;

public class AOC2016UnitTest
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
        "R5, L5, R5, R3"
       };

        AOC_2016.Day1Solution day1Solution = new AOC_2016.Day1Solution();
        // Act
        result = day1Solution.SolutionPart1(TestData);
        // Assert
        Assert.Equal(12, result);
    }

    [Fact]
    public void Day1Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "R8, R4, R4, R8"
       };

        AOC_2016.Day1Solution day1Solution = new AOC_2016.Day1Solution();
        // Act
        result = day1Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(4, result);
    }
}
