using Core.Shared;
using Core.Shared.Extensions;

namespace Core.Tests
{
    public class GridTests
    {

        [Theory]
        [InlineData(0, 0, 'A')]
        [InlineData(1, 0, 'B')]
        [InlineData(2, 0, 'C')]
        [InlineData(3, 0, 'D')]
        [InlineData(0, 1, 'E')]
        [InlineData(1, 1, 'F')]
        [InlineData(2, 1, 'G')]
        [InlineData(3, 1, 'H')]
        [InlineData(0, 2, 'I')]
        [InlineData(1, 2, 'J')]
        [InlineData(2, 2, 'K')]
        [InlineData(3, 2, 'L')]
        public void CharacterGrid_CreationAndRetrieval_ValidCoordinatesTest(int x, int y, char expected)
        {
            var input = """
                ABCD
                EFGH
                IJKL
                """;

            var grid = input.ToGrid(removeEmptyLines: true);
            grid.Width.ShouldBe(4);
            grid.Height.ShouldBe(3);

            var coord = new GridCoordinate(x, y);

            coord.IsInBounds(grid).ShouldBeTrue();

            var actual = grid[coord];

            actual.ShouldBe(expected);
        }

        [Theory]
        [InlineData(1, 2, 1, 1, 2)]
        [InlineData(1, 2, 2, 2, 4)]
        [InlineData(1, 2, -1, -1, -2)]
        [InlineData(1, 2, 10, 10, 20)]
        [InlineData(1, 2, 0, 0, 0)]
        public void GridVector_Multiplication_ReturnsExpectedVector(int dx, int dy, int multiplier, int expecteddx, int expecteddy)
        {
            var vector = new GridVector(dx, dy);
            GridVector result = vector * multiplier;
            result.dX.ShouldBe(expecteddx);
            result.dY.ShouldBe(expecteddy);

            // reverse order
            GridVector result2 = multiplier * vector;
            result2.ShouldBe(result);
        }

        [Theory]
        [InlineData(5, 10, 0, 0, 5, 10)]
        [InlineData(5, 10, -5, -10, 10, 20)]
        public void GridCoordinate_Substraction_ReturnsExpectedVector(int ax, int ay, int bx, int by, int expecteddx, int expecteddy)
        {
            var a = new GridCoordinate(ax, ay);
            var b = new GridCoordinate(bx, by);

            GridVector result = a - b;

            result.dX.ShouldBe(expecteddx);
            result.dY.ShouldBe(expecteddy);
        }

        [Theory]
        [InlineData(0, 0, 0, 0, 0, 0)]
        [InlineData(0, 0, 2, 3, 2, 3)]
        [InlineData(5, 6, 4, 3, 9, 9)]
        public void GridCoordinate_VectorAddition_ReturnsExpectedCoordinate(int x, int y, int dx, int dy, int expectedx, int expectedy)
        {
            var coord = new GridCoordinate(x, y);
            var vect = new GridVector(dx, dy);

            GridCoordinate result = coord + vect;

            result.X.ShouldBe(expectedx);
            result.Y.ShouldBe(expectedy);
        }
    }
}
