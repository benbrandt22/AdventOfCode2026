using Core.Shared.Extensions;
using Core.Shared.Modules;

namespace Core.Day01;

public class DustyShed : BaseDayModule
{
    public DustyShed(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 1, "Dusty Shed");

    [Fact] public void Part1_Sample() => ExecutePart1(SampleData()).ShouldBe(186276);
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2(SampleData()).ShouldBe(-1);
    [Fact] public void Part2() => ExecutePart2(InputData());

    public long ExecutePart1(string data)
    {
        var topThreeMostCommonIds = LoadIdNumbers(data)
            .GroupBy(id => id)
            .OrderByDescending(group => group.Count())
            .Take(3)
            .Select(group => group.Key)
            .ToList();

        WriteLine("Top 3 Most Common IDs:");
        topThreeMostCommonIds.ForEach(value => WriteLine(value.ToString()));

        var multipliedResult = topThreeMostCommonIds.Aggregate(1L, (acc, id) => acc * id);

        WriteLine($"Multiplied Result Solution: {multipliedResult}");
        return multipliedResult;
    }

    public long ExecutePart2(string data)
    {
        var solution = 0;
        WriteLine($"Solution: {solution}");
        return solution;
    }

    private List<long> LoadIdNumbers(string inputData)
    {
        var idNumbers = inputData
            .ToLines(removeEmptyLines: true)
            .Select(long.Parse)
            .ToList();

        WriteLine($"Loaded {idNumbers.Count} ID numbers");
        return idNumbers;
    }
}