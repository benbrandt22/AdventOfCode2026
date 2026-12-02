using Core.Shared.Modules;
using Core.Shared.Extensions;

namespace Core.Day02;

public class FulminatingFarmland : BaseDayModule
{
    public FulminatingFarmland(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 2, "Fulminating Farmland");

    [Fact] public void Part1_Sample1() => ExecutePart1("obbvb").ShouldBe(16);
    [Fact] public void Part1_Sample2() => ExecutePart1("roygbv").ShouldBe(11);
    [Fact] public void Part1_Sample3() => ExecutePart1("vbgyor").ShouldBe(30);
    [Fact] public void Part1_Sample4() => ExecutePart1("vvvvvv").ShouldBe(35);
    [Fact] public void Part1() => ExecutePart1(InputData());


    [Theory]
    [InlineData("roygbv", 'r', 'o', 1)]
    [InlineData("roygbv", 'r', 'y', 2)]
    [InlineData("roygbv", 'r', 'v', 5)]
    [InlineData("roygbv", 'r', 'r', 6)]
    [InlineData("roygbv", 'b', 'v', 1)]
    [InlineData("roygbv", 'b', 'r', 2)]
    [InlineData("roygbv", 'b', 'g', 5)]
    [InlineData("roygbv", 'b', 'b', 6)]
    public void NextDistance_ShouldReturnCorrectDistance(string pattern, char currentWaypoint, char targetWaypoint, int expectedDistance)
    {
        var distance = NextDistance(pattern, currentWaypoint, targetWaypoint);
        distance.ShouldBe(expectedDistance);
    }


    [Fact] public void Part2_Sample() => ExecutePart2(SampleData()).ShouldBe(-1);
    [Fact] public void Part2() => ExecutePart2(InputData());

    public long ExecutePart1(string data)
    {
        var waypointPattern = "roygbv";
        var program = LoadProgram(data);

        var totalDistance = 0;
        var currentWaypoint = waypointPattern[0];
        foreach (var w in program)
        {
            var thisDistance = NextDistance(waypointPattern, currentWaypoint, w);
            totalDistance += thisDistance;
            currentWaypoint = w;
        }

        var solution = totalDistance;
        WriteLine($"Solution: {solution}");
        return solution;
    }

    public long ExecutePart2(string data)
    {
        var solution = 0;
        WriteLine($"Solution: {solution}");
        return solution;
    }

    private string LoadProgram(string data) => data.ToLines(removeEmptyLines: true).First();

    private int NextDistance(string pattern, char currentWaypoint, char targetWaypoint)
    {
        var currentIndex = pattern.IndexOf(currentWaypoint);
        var targetIndex = pattern.IndexOf(targetWaypoint);
        if (currentIndex == -1 || targetIndex == -1)
        {
            throw new ArgumentException("Waypoints must be in the pattern.");
        }
        int distance = (targetIndex - currentIndex);
        if(distance < 1)
        {
            distance += pattern.Length;
        }
        return distance;
    }
}