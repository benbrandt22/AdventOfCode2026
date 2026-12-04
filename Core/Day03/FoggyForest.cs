using Core.Shared.Modules;
using Core.Shared.Extensions;
using Core.Shared;
using Combinatorics.Collections;

namespace Core.Day03;

public class FoggyForest : BaseDayModule
{
    public FoggyForest(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 3, "Foggy Forest");

    [Fact] public void Part1_Sample() => ExecutePart1(SampleData()).ShouldBe(5); // TODO: find a clean way to integrate all the other samples
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2(SampleData()).ShouldBe(6);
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
        var grid = LoadGrid(data);

        var treeCoordinates = grid.AllCoordinates().Where(c => grid[c] == '#').ToList();
        WriteLine($"Total tree coordinates: {treeCoordinates.Count}");

        var allTwoTreeCombos = new Combinations<GridCoordinate>(treeCoordinates, 2);
        WriteLine($"Total 2-tree combinations: {allTwoTreeCombos.Count()}");

        // using a hashset to avoid counting the same square multiple times (since we can find the same square from different pairs of trees)
        var foundSquares = new HashSet<TreeSquare>(new TreeSquareEqualityComparer());

        foreach (var pair in allTwoTreeCombos)
        {
            var potenialSquare1 = FindSquare(pair[0], pair[1], grid);
            var potenialSquare2 = FindSquare(pair[1], pair[0], grid);
            
            if (potenialSquare1 != null)
            {
                foundSquares.Add(potenialSquare1);
            }

            if (potenialSquare2 != null)
            {
                foundSquares.Add(potenialSquare2);
            }
        }

        var solution = foundSquares.Count();
        WriteLine($"Total unique squares: {solution}");
        return solution;
    }

    /// <summary>
    /// Takes input of two points, determines other points that could make a square. If all four
    /// points are marked in the grid, then a TreeSquare is returned
    /// </summary>
    private TreeSquare? FindSquare(GridCoordinate p1, GridCoordinate p2, Grid<char> grid, bool debugLog = false)
    {
        var dx = p2.X - p1.X;
        var dy = p2.Y - p1.Y;
        
        var p3 = new GridCoordinate(p2.X - dy, p2.Y + dx);
        var p4 = new GridCoordinate(p1.X - dy, p1.Y + dx);

        bool IsTree(GridCoordinate c) => c.IsInBounds(grid) && grid[c] == '#';

        bool isTreeSquare = IsTree(p1) && IsTree(p2) && IsTree(p3) && IsTree(p4);

        return isTreeSquare ? new TreeSquare(p1, p2, p3, p4) : null;
    }

    private Grid<char> LoadGrid(string data)
    {
        var grid = data.ToGrid(removeEmptyLines: true);
        WriteLine($"Grid loaded: {grid.Width}x{grid.Height}");
        return grid;
    }

    private record TreeSquare(GridCoordinate A, GridCoordinate B, GridCoordinate C, GridCoordinate D);

    /// <summary>
    /// Determines equality based on all 4 points regardless of order
    /// </summary>
    private class TreeSquareEqualityComparer : IEqualityComparer<TreeSquare>
    {
        public bool Equals(TreeSquare? sq1, TreeSquare? sq2)
        {
            if (sq1 is null || sq2 is null) return false;

            bool IsInOther(GridCoordinate c) => sq2.A == c || sq2.B == c || sq2.C == c || sq2.D == c;

            return IsInOther(sq1.A) && IsInOther(sq1.B) && IsInOther(sq1.C) && IsInOther(sq1.D);
        }
        public int GetHashCode(TreeSquare obj)
        {
            var points = new List<GridCoordinate> { obj.A, obj.B, obj.C, obj.D }.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();

            unchecked
            {
                int hash = 17;
                hash = hash * 23 + points[0].GetHashCode();
                hash = hash * 23 + points[1].GetHashCode();
                hash = hash * 23 + points[2].GetHashCode();
                hash = hash * 23 + points[3].GetHashCode();
                return hash;
            }
        }
    }

    [Fact]
    public void TreeSquare_EqualityTest_InHashset()
    {
        var square1 = new TreeSquare(new GridCoordinate(0, 0), new GridCoordinate(1, 0), new GridCoordinate(1, 1), new GridCoordinate(0, 1));
        var square2 = new TreeSquare(new GridCoordinate(1, 0), new GridCoordinate(1, 1), new GridCoordinate(0, 1), new GridCoordinate(0, 0));
        var hashSet = new HashSet<TreeSquare>(new TreeSquareEqualityComparer());
        hashSet.Add(square1);
        hashSet.Add(square2);
        hashSet.Count.ShouldBe(1); // should only contain one unique square
    }
}