using AoC.Common;

namespace AoC._2026;

public class Day02 : IDayPartOne, IDayPartTwo
{
    public string Title => "--- Day 2: Fulminating Farmland ---";
    private const string Waypoints = "roygbv";

    public object PartOne(string[] input)
    {
        var program = input.First();

        var distance = 0;
        var currentPosition = 0;

        foreach (var nextPos in program.Select(p => Waypoints.IndexOf(p)))
        {
            distance += CalculateDistance(currentPosition, nextPos);

            currentPosition = nextPos;
        }

        return distance;
    }

    public object PartTwo(string[] input)
    {
        var program = input.First();

        var r = string.Join(string.Empty, program.Where(c => c.Equals('r')));
        var v = string.Join(string.Empty, program.Where(c => c.Equals('v')));
        var b = string.Join(string.Empty, program.Where(c => c.Equals('b')));
        var g = string.Join(string.Empty, program.Where(c => c.Equals('g')));
        var y = string.Join(string.Empty, program.Where(c => c.Equals('y')));
        var o = string.Join(string.Empty, program.Where(c => c.Equals('o')));

        var maxProgram = r + v + b + g + y + o;

        return PartOne([maxProgram]);
    }

    private static int CalculateDistance(int current, int next)
    {
        var distance = 0;
        if (next > current)
        {
            distance += Math.Abs(next - current);
        }
        else
        {
            distance += Math.Abs(current - Waypoints.Length) + next;
        }

        return distance;
    }
}
