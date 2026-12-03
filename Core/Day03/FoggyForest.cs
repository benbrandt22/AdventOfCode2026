using Core.Shared.Modules;
using Core.Shared.Extensions;
using Core.Shared;

namespace Core.Day03;

public class FoggyForest : BaseDayModule
{
    public FoggyForest(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 3, "Foggy Forest");

    [Fact] public void Part1_Sample() => ExecutePart1(SampleData()).ShouldBe(5);
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2(SampleData()).ShouldBe(-1);
    [Fact] public void Part2() => ExecutePart2(InputData());

    public long ExecutePart1(string data)
    {
        var grid = LoadGrid(data);

        // find total squares
        var totalSquareCount = 0;

        var allPotentialTopLeftCorners = grid
            .AllCoordinates()
            .Where(c => c.X < (grid.Width - 1) && c.Y < (grid.Height - 1))
            .ToList();
        
        var cornerChar = '#';

        foreach (var topLeft in allPotentialTopLeftCorners)
        {
            // find the biggest possible square size from this top left corner
            var maxlength = Math.Min(grid.Width - topLeft.X, grid.Height - topLeft.Y);
            // check all possible squares starting from here, up to the max length
            for (int i = 1; i < maxlength; i++)
            {
                var topRight = topLeft.Translate(GridDirection.Right, i);
                var bottomLeft = topLeft.Translate(GridDirection.Down, i);
                var bottomRight = topLeft.Translate(GridDirection.DownRight, i);

                var isSquare = grid[topLeft] == cornerChar
                    && grid[topRight] == cornerChar
                    && grid[bottomLeft] == cornerChar
                    && grid[bottomRight] == cornerChar;

                if (isSquare)
                {
                    totalSquareCount++;
                }
            }
        }

        WriteLine($"Total squares: {totalSquareCount}");
        return totalSquareCount;
    }

    public long ExecutePart2(string data)
    {
        var solution = 0;
        WriteLine($"Solution: {solution}");
        return solution;
    }

    private Grid<char> LoadGrid(string data)
    {
        var grid = data.ToGrid(removeEmptyLines: true);
        WriteLine($"Grid loaded: {grid.Width}x{grid.Height}");
        return grid;
    }
}