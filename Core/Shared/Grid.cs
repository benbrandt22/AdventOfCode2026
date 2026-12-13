using Core.Shared.Extensions;
using System.Diagnostics;

namespace Core.Shared
{
    /// <summary>
    /// A basic grid structure based on a 2D array items, with the 0,0 origin in the top left corner
    /// </summary>
    public class Grid<T>
    {
        private readonly T[,] _array;

        public Grid(int width, int height) : this(new T[width, height]) { }

        public Grid(T[,] array)
        {
            _array = array;
        }

        public int Height => _array.GetLength(1);
        public int Width => _array.GetLength(0);

        public T ValueAt(GridCoordinate coordinate) => _array[coordinate.X, coordinate.Y];

        public T this[int x, int y]
        {
            get => _array[x, y];
            set => _array[x, y] = value;
        }

        public T this[GridCoordinate coordinate]
        {
            get => _array[coordinate.X, coordinate.Y];
            set => _array[coordinate.X, coordinate.Y] = value;
        }

        public IEnumerable<GridCoordinate> AllCoordinates()
        {
            for (var y = 0; y < Height; y++)
            {
                for (var x = 0; x < Width; x++)
                {
                    yield return new GridCoordinate(x, y);
                }
            }
        }
    }

    [DebuggerDisplay("(x{X}, y{Y})")]
    public record GridCoordinate(int X, int Y)
    {
        public override string ToString() => $"({X},{Y})";

        /// <summary>
        /// Translates the coordinate in the given direction by the given distance, returning a new coordinate
        /// </summary>
        public GridCoordinate Translate(GridVector direction, int distance = 1) => this + (direction * distance);

        public bool IsInBounds<T>(Grid<T> grid)
        {
            return X >= 0 && X < grid.Width && Y >= 0 && Y < grid.Height;
        }

        public static GridVector operator -(GridCoordinate a, GridCoordinate b) => new GridVector(a.X - b.X, a.Y - b.Y);

        public static GridCoordinate operator +(GridCoordinate c, GridVector v) => new GridCoordinate(c.X + v.dX, c.Y + v.dY);
    }

    public record GridDirection(int dX, int dY, GridDirection.DirectionName Name) : GridVector(dX, dY)
    {
        public static readonly GridDirection Up = new(0, -1, DirectionName.Up);
        public static readonly GridDirection Down = new(0, 1, DirectionName.Down);
        public static readonly GridDirection Left = new(-1, 0, DirectionName.Left);
        public static readonly GridDirection Right = new(1, 0, DirectionName.Right);
        public static readonly GridDirection UpLeft = new(-1, -1, DirectionName.UpLeft);
        public static readonly GridDirection UpRight = new(1, -1, DirectionName.UpRight);
        public static readonly GridDirection DownLeft = new(-1, 1, DirectionName.DownLeft);
        public static readonly GridDirection DownRight = new(1, 1, DirectionName.DownRight);

        public static readonly IReadOnlyList<GridDirection> AllDirections = new[]
            { Up, Down, Left, Right, UpLeft, UpRight, DownLeft, DownRight };

        public enum DirectionName
        {
            Up, Down, Left, Right,
            UpLeft, UpRight, DownLeft, DownRight
        }
    }

    [DebuggerDisplay("(dx{X}, dy{Y})")]
    public record GridVector(int dX, int dY)
    {
        public override string ToString() => $"({dX},{dY})";
        public static GridVector operator +(GridVector a, GridVector b) => new GridVector(a.dX + b.dX, a.dY + b.dY);
        public static GridVector operator *(GridVector a, int scalar) => new GridVector(a.dX * scalar, a.dY * scalar);
        public static GridVector operator *(int scalar, GridVector a) => a * scalar;
    }

    public static class GridExtensions
    {
        public static string Visualize<T>(this Grid<T> grid, Func<T, string> visualizer)
        {
            var lines = new List<string>();
            for (int row = 0; row < grid.Height; row++)
            {
                var line = Enumerable.Range(0, grid.Width)
                    .Select(i => visualizer(grid[i, row]))
                    .JoinWith("");
                lines.Add(line);
            }
            return lines.JoinWith(Environment.NewLine);
        }

        public static string Visualize(this Grid<char> grid) => grid.Visualize(c => c.ToString());
    }
}
