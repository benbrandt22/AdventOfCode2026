using Core.Shared.Modules;
using Core.Shared.Extensions;
using Core.Shared;

namespace Core.Day09;

public class PeacefulParlor : BaseDayModule
{
    public PeacefulParlor(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 9, "Peaceful Parlor");

    [Fact] public void Part1_Sample1() => ExecutePart1("""
        ...#..
        ......
        F...F.
        L..7..
        ......
        ...#..
        """).ShouldBe(290521);

    [Fact] public void Part1_Sample2() => ExecutePart1("""
        F-7
        |#|
        L-J
        """).ShouldBe(50104);
    [Fact] public void Part1_Sample3() => ExecutePart1("""
        ..........
        .|.F..|...
        ..|....-..
        ...L.F-..J
        L...#...-.
        .....-...|
        ..7#L..|..
        |.........
        ..||..-.-.
        ..........
        """).ShouldBe(1853455);

    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2(SampleData()).ShouldBe(-1);
    [Fact] public void Part2() => ExecutePart2(InputData());

    public long ExecutePart1(string data)
    {
        var board = LoadBoard(data);
        WriteLine();

        WriteLine("Starting Board:");
        WriteLine(board.Visualize());
        WriteLine();

        RepairBoard(board);

        WriteLine("Repaired Board:");
        WriteLine(board.Visualize());
        WriteLine();

        var printTimeMicroSeconds = GetPrintTimeMicroSeconds(board);
        WriteLine($"Print Time µs: {printTimeMicroSeconds}");
        return printTimeMicroSeconds;
    }

    public long ExecutePart2(string data)
    {
        var solution = 0;
        WriteLine($"Solution: {solution}");
        return solution;
    }

    private Grid<char> LoadBoard(string data)
    {
        var board = data.ToGrid(removeEmptyLines: true);
        WriteLine($"Loaded {board.Width} x {board.Height} grid");
        return board;
    }

    private long GetPrintTimeMicroSeconds(Grid<char> board)
    {
        var microSeconds = board.AllCoordinates()
            .Sum(c =>
            {
                long basePrintTime = board[c] switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => 0 // ignore non-trace characters
                };

                var positionFactor = (1L + c.Y + (1000 * c.X));

                return (basePrintTime * positionFactor);
            });

        return microSeconds;
    }

    private void RepairBoard(Grid<char> board)
    {
        while (true)
        {
            var damagedTraceCoords = board.AllCoordinates().Where(c => board[c] == '.').ToList();
            var repairedThisRound = 0;
            foreach (var repairCoord in damagedTraceCoords)
            {
                if(TryRepair(board, repairCoord))
                {
                    repairedThisRound++;
                }
            }
            if(repairedThisRound == 0) { break; }
        }
        return;
    }

    /// <summary>
    /// Checks the given coordinate in the grid. If it can be filled in, the grid is updated and this returns true
    /// </summary>
    private bool TryRepair(Grid<char> board, GridCoordinate c)
    {
        if (board[c] != '.') { return false; } // this is not a damaged trace
        var possibleDirectionNeighbors = new[] { GridDirection.Up, GridDirection.Down, GridDirection.Left, GridDirection.Right } // look in all 4 directions
            .Select(d => new { Direction = d, Coord = c.Translate(d) }) // find the coordinates of 4 neighbors
            .Where(x => x.Coord.IsInBounds(board)) // filter out out-of-bounds coordinates
            .Select(x => new { Direction = x.Direction.Name, Value = board[x.Coord] }) // pair up the direction with the value of that cell
            .Where(x => CanGo(x.Direction, x.Value)) // figure out if we can connect in that direction
            .ToList();

        if (possibleDirectionNeighbors.Count > 2)
        {
            //more than two ways to go? remove the cells we don't know for sure
            possibleDirectionNeighbors.RemoveAll(x => x.Value == '.');
        }

        var possibleDirections = possibleDirectionNeighbors.Select(x => x.Direction).ToList();

        if (possibleDirections.Count != 2) { return false; } // must have only two possible paths out

        // now we know we can go in only two possible directions, figure out what trace to put here
        bool Has(GridDirection.DirectionName d1, GridDirection.DirectionName d2) => possibleDirections.Contains(d1) && possibleDirections.Contains(d2);

        char newTrace = board[c];
        if (Has(GridDirection.DirectionName.Up, GridDirection.DirectionName.Down)) { newTrace = '|'; }
        if (Has(GridDirection.DirectionName.Left, GridDirection.DirectionName.Right)) { newTrace = '-'; }
        if (Has(GridDirection.DirectionName.Up, GridDirection.DirectionName.Right)) { newTrace = 'L'; }
        if (Has(GridDirection.DirectionName.Down, GridDirection.DirectionName.Right)) { newTrace = 'F'; }
        if (Has(GridDirection.DirectionName.Up, GridDirection.DirectionName.Left)) { newTrace = 'J'; }
        if (Has(GridDirection.DirectionName.Down, GridDirection.DirectionName.Left)) { newTrace = '7'; }

        // update the board
        board[c] = newTrace;
        return true;
    }

    private bool CanGo(GridDirection.DirectionName direction, char value)
    {
        bool canGo = direction switch
        {
            GridDirection.DirectionName.Up => ".|F7".Contains(value),
            GridDirection.DirectionName.Down => ".|LJ".Contains(value),
            GridDirection.DirectionName.Left => ".-FL".Contains(value),
            GridDirection.DirectionName.Right => ".-7J".Contains(value),
            _ => throw new ArgumentException($"{direction} not supported", nameof(direction))
        };
        return canGo;
    }


}