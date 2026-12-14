using Core.Shared.Modules;
using Core.Shared.Extensions;
using System.Text;

namespace Core.Day08;

public class WordPass : BaseDayModule
{
    public WordPass(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 8, "Word Pass");

    private string _sampleData = """
        Seed: abcde
        Password start: 60
        Password length: 8
        """;

    [Fact] public void Part1_Sample() => ExecutePart1(_sampleData).ShouldBe("dceacbed");
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2(SampleData()).ShouldBe(-1);
    [Fact] public void Part2() => ExecutePart2(InputData());

    public string ExecutePart1(string data)
    {
        var config = LoadConfig(data);

        var extendedSeed = new StringBuilder(config.Seed);
        var targetMinLength = (config.Start + config.Length - 1);
        var step = 1;
        while(extendedSeed.Length < targetMinLength)
        {
            var substring = extendedSeed.ToString().Substring(step - 1, step);
            extendedSeed.Append(substring.Reverse());
            step++;
        }
        var password = extendedSeed.ToString().Substring(config.Start - 1, config.Length);

        WriteLine($"Solution: {password}");
        return password;
    }

    public long ExecutePart2(string data)
    {
        var solution = 0;
        WriteLine($"Solution: {solution}");
        return solution;
    }

    public record PasswordConfig(string Seed, int Start, int Length);

    private PasswordConfig LoadConfig(string data)
    {
        var lines = data.ToLines(removeEmptyLines: true);
        var seed = lines[0].Split(": ").Last();
        var start = int.Parse(lines[1].Split(": ").Last());
        var length = int.Parse(lines[2].Split(": ").Last());
        var config = new PasswordConfig(seed, start, length);
        WriteLine($"Seed: \"{config.Seed}\" | Start: {config.Start} | Length: {config.Length}");
        return config;
    }
}