using AoC.Common;

namespace AoC._2024;

public class Day06: IDayPartOne
{
    public string Title => "--- Day 6: Guard Gallivant ---";
    
    public object PartOne(string[] input)
    {
        var grid = new Grid(input);

        var distinctPositions = new HashSet<GridCoordinate>();
        var guardPosition = GetGuardPosition(grid);
        distinctPositions.Add(guardPosition!);
        
        while (guardPosition is not null)
        {
            if (guardPosition.Value == "^")
            {
                while (guardPosition is not null || (guardPosition?.Value is not null && guardPosition.Value != "#"))
                {
                    guardPosition = grid.GetValueInDirection(guardPosition, Direction.Up);
                    distinctPositions.Add(guardPosition!);
                }

                if (guardPosition != null) guardPosition = guardPosition with { Value = ">" };
            }
            else if (guardPosition.Value == ">")
            {
                while (guardPosition is not null || (guardPosition?.Value is not null && guardPosition.Value != "#"))
                {
                    guardPosition = grid.GetValueInDirection(guardPosition, Direction.Right);
                    distinctPositions.Add(guardPosition!);
                }

                if (guardPosition != null) guardPosition = guardPosition with { Value = "v" };
            }
            else if (guardPosition.Value == "v")
            {
                while (guardPosition is not null || (guardPosition?.Value is not null && guardPosition.Value != "#"))
                {
                    guardPosition = grid.GetValueInDirection(guardPosition, Direction.Down);
                    distinctPositions.Add(guardPosition!);
                }

                if (guardPosition != null) guardPosition = guardPosition with { Value = "<" };
            }
            else if (guardPosition.Value == "<")
            {
                while (guardPosition is not null || (guardPosition?.Value is not null && guardPosition.Value != "#"))
                {
                    guardPosition = grid.GetValueInDirection(guardPosition, Direction.Left);
                    distinctPositions.Add(guardPosition!);
                }

                if (guardPosition != null) guardPosition = guardPosition with { Value = "^" };
            }
        }

        return distinctPositions.Count;
    }

    private GridCoordinate? GetGuardPosition(Grid grid)
    {
        return grid.GetByValue("^") ?? grid.GetByValue(">") ?? grid.GetByValue("v") ?? grid.GetByValue("<");
    }
}