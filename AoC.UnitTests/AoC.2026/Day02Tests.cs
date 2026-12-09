using AoC._2026;
using AoC.UnitTests.AoC.Common;

namespace AoC.UnitTests.AoC._2026;

public class Day02Tests
{
    private readonly Day02 _sut = new();
    private const string TestDataFile = @"AoC.2026/Data/Day02.txt";

    [Theory(DisplayName = "gets the distance travelled by the program instructions")]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void DayTwoPartOne_TestInput(string value, int expected)
    {
        var input = new[] { value };

        var actual = _sut.PartOne(input);

        actual.Should().Be(expected);
    }

    [SkippableFact(
        TestDataFile,
        DisplayName = "gets the distance travelled by the program instructions for my input"
    )]
    public void DayTwoPartOne_ActualInput()
    {
        var input = FileReader.ReadAllLines(TestDataFile);

        var actual = _sut.PartOne(input);

        actual.Should().Be(3529);
    }

    [Theory(DisplayName = "gets the max distance travelled by the program instructions")]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void DayTwoPartTwo_TestInput(string value, int expected)
    {
        var input = new[] { value };

        var actual = _sut.PartTwo(input);

        actual.Should().Be(expected);
    }

    [SkippableFact(
        TestDataFile,
        DisplayName = "gets the max distance travelled by the program instructions for my input"
    )]
    public void DayTwoPartTwo_ActualInput()
    {
        var input = FileReader.ReadAllLines(TestDataFile);

        var actual = _sut.PartTwo(input);

        actual.Should().Be(5815);
    }
}
