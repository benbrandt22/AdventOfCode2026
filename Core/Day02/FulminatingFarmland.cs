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

    [Fact] public void Part2_Sample1() => ExecutePart2("rybryb").ShouldBe(32);
    [Fact] public void Part2_Sample2() => ExecutePart2("vrvbvg").ShouldBe(33);
    [Fact] public void Part2_Sample3() => ExecutePart2("groovyyoyo").ShouldBe(55);
    [Fact] public void Part2_Sample4() => ExecutePart2("roygbvroygbvroygbv").ShouldBe(103);

    [Fact] public void Part2() => ExecutePart2(InputData());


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

    private string LoadProgram(string data)
    {
        var program = data.ToLines(removeEmptyLines: true).First();
        WriteLine($"Loaded Program: {program}");
        return program;
    }

    public long ExecutePart1(string data)
    {
        var waypointPattern = "roygbv";
        var program = LoadProgram(data);

        var solution = GetProgramDistance(waypointPattern, program);
        WriteLine($"Solution: {solution}");
        return solution;
    }

    public long ExecutePart2(string data)
    {
        var waypointPattern = "roygbv";
        var program = LoadProgram(data).ToList();

        // rearrange the program to maximize the distance
        var currentWaypoint = waypointPattern[0];
        var newProgram = string.Empty;

        while (program.Count > 0)
        {
            // find the farthest waypoint from the current waypoint
            var farthestWaypoint = program
                .Select(w => new { Waypoint = w, Distance = NextDistance(waypointPattern, currentWaypoint, w) })
                .OrderByDescending(x => x.Distance)
                .First().Waypoint;
            newProgram += farthestWaypoint;
            program.Remove(farthestWaypoint);
            currentWaypoint = farthestWaypoint;
        }

        WriteLine($"Rearranged Program: {newProgram}");

        var solution = GetProgramDistance(waypointPattern, newProgram);
        WriteLine($"Solution: {solution}");
        return solution;
    }

    private static int NextDistance(string pattern, char currentWaypoint, char targetWaypoint)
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

    private static int GetProgramDistance(string waypointPattern, string program)
    {
        var totalDistance = 0;
        var currentWaypoint = waypointPattern[0];
        foreach (var w in program)
        {
            var thisDistance = NextDistance(waypointPattern, currentWaypoint, w);
            totalDistance += thisDistance;
            currentWaypoint = w;
        }
        return totalDistance;
    }

}