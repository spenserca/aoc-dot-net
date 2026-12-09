using System.Text.RegularExpressions;
using AoC.Common;

namespace AoC._2026;

public class Day02 : IDayPartOne
{
    public string Title => "--- Day 2: Fulminating Farmland ---";

    public object PartOne(string[] input)
    {
        var program = input.First();
        const string waypoints = "roygbv";
        var distance = 0;
        var currentPosition = 0;

        foreach (var p in program)
        {
            var nextPos = waypoints.IndexOf(p);
            if (nextPos > currentPosition)
            {
                distance += Math.Abs(nextPos - currentPosition);
            }
            else
            {
                distance += Math.Abs(currentPosition - waypoints.Length) + nextPos;
            }

            currentPosition = nextPos;
        }

        return distance;
    }
}
