using Xunit;

namespace AOC2017UnitTest;

public class AOC2017UnitTest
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
        "91212129"
       };

        AOC_2017.Day1Solution day1Solution = new AOC_2017.Day1Solution();
        // Act
        result = day1Solution.SolutionPart1(TestData);
        // Assert
        Assert.Equal(9, result);
    }

    [Fact]
    public void Day1Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
       {
        "123425"
       };

        AOC_2017.Day1Solution day1Solution = new AOC_2017.Day1Solution();
        // Act
        result = day1Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(4, result);
    }
}
