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

    }
}
