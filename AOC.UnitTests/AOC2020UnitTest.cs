using Xunit;

namespace AOC.UnitTests;

public class AOC2020UnitTest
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
        "1721",
        "979",
        "366",
        "299",
        "675",
        "1456"
       };

        AOC_2020.Day1Solution day1Solution = new AOC_2020.Day1Solution();
        // Act
        result = day1Solution.SolutionPart1(TestData);
        // Assert
        Assert.Equal(514579, result);
    }

    [Fact]
    public void Day1Part2()
    {
        // Arrange
        var result = 0;
        var TestData = new string[]
   {
        "1721",
        "979",
        "366",
        "299",
        "675",
        "1456"
   };

        AOC_2020.Day1Solution day1Solution = new AOC_2020.Day1Solution();
        // Act
        result = day1Solution.SolutionPart2(TestData);
        // Assert
        Assert.Equal(241861950, result);
    }
}
