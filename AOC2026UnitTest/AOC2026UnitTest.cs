using Xunit;

namespace AOC2026UnitTest;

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
}
