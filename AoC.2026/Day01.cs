using AoC.Common;

namespace AoC._2026;

public class Day01 : IDayPartOne, IDayPartTwo
{
    public string Title => "--- Day 1: Dusty Shed ---";

    public object PartOne(string[] input)
    {
        var counts = new Dictionary<string, int>();
        foreach (var i in input)
        {
            if (!counts.TryAdd(i, 1))
            {
                counts[i] += 1;
            }
        }

        var top3 = counts
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Select(kvp => Convert.ToInt32(kvp.Key));

        return top3.Aggregate((x, y) => x * y);
    }

    public object PartTwo(string[] input)
    {
        var counts = new Dictionary<string, int>();
        foreach (var i in input)
        {
            if (!counts.TryAdd(i, 1))
            {
                counts[i] += 1;
            }
        }

        var top3 = counts
            .OrderByDescending(x => x.Value)
            .TakeLast(3)
            .Select(kvp => Convert.ToInt32(kvp.Key));

        return top3.Aggregate((x, y) => x * y);
    }
}
