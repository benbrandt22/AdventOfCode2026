using Core.Shared.Extensions;
using Core.Shared.Modules;

namespace Core.Day01;

public class DustyShed : BaseDayModule
{
    public DustyShed(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 1, "Dusty Shed");

    private string SampleInput = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [Fact] public void Part1_Sample() => ExecutePart1(SampleInput).ShouldBe(186276);
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2(SampleInput).ShouldBe(193050);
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
        WriteLines(topThreeMostCommonIds.Select((value, index) => $" {index + 1}) {value}"));

        var multipliedResult = Multiplied(topThreeMostCommonIds);

        WriteLine($"Multiplied Result Solution: {multipliedResult}");
        return multipliedResult;
    }

    public long ExecutePart2(string data)
    {
        var topThreeLeastCommonIds = LoadIdNumbers(data)
            .GroupBy(id => id)
            .OrderBy(group => group.Count())
            .Take(3)
            .Select(group => group.Key)
            .ToList();

        WriteLine("Top 3 Least Common IDs:");
        WriteLines(topThreeLeastCommonIds.Select((value, index) => $" {index + 1}) {value}"));

        var multipliedResult = Multiplied(topThreeLeastCommonIds);

        WriteLine($"Multiplied Result Solution: {multipliedResult}");
        return multipliedResult;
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

    /// <summary>
    /// Returns all input values multiplied together
    /// </summary>
    private long Multiplied(List<long> numbers) => numbers.Aggregate(1L, (acc, id) => acc * id);

}