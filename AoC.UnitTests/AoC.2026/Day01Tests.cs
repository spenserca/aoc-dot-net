using AoC._2026;

namespace AoC.UnitTests.AoC._2026;

public class Day01Tests
{
    private readonly Day01 _sut = new();
    private const string TestDataFile = @"AoC.2026/Data/Day01.txt";

    [Fact(DisplayName = "gets the product of the 3 most common ids in the list")]
    public void DayOnePartOne_TestInput()
    {
        var input = new[]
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
            "76",
        };

        var actual = _sut.PartOne(input);

        actual.Should().Be(186276);
    }

    [Fact(
        DisplayName = "gets the product of the 3 most common ids in the list for my input",
        Skip = "no real input in source control"
    )]
    public void DayOnePartOne_ActualInput()
    {
        var input = FileReader.ReadAllLines(TestDataFile);

        var actual = _sut.PartOne(input);

        actual.Should().Be(43117448);
    }

    [Fact(DisplayName = "gets the product of the 3 least common ids in the list")]
    public void DayOnePartTwo_TestInput()
    {
        var input = new[]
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
            "76",
        };

        var actual = _sut.PartTwo(input);

        actual.Should().Be(193050);
    }

    [Fact(
        DisplayName = "gets the product of the 3 least common ids in the list for my input",
        Skip = "no real input in source control"
    )]
    public void DayOnePartTwo_ActualInput()
    {
        var input = FileReader.ReadAllLines(TestDataFile);

        var actual = _sut.PartTwo(input);

        actual.Should().Be(9623400);
    }
}
