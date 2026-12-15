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

    [Fact] public void Part2_Sample() => ExecutePart2(_sampleData).ShouldBe("edebcaac");
    [Fact] public void Part2() => ExecutePart2(InputData());

    public record PasswordConfig(string Seed, long Start, int Length);

    private PasswordConfig LoadConfig(string data)
    {
        var lines = data.ToLines(removeEmptyLines: true);
        var seed = lines[0].Split(": ").Last();
        var start = int.Parse(lines[1].Split(": ").Last());
        var length = int.Parse(lines[2].Split(": ").Last());
        var config = new PasswordConfig(seed, start, length);
        WriteLine($"Seed: \"{config.Seed}\" (length {config.Seed.Length}) | Start: {config.Start} | Length: {config.Length}");
        return config;
    }

    public string ExecutePart1(string data)
    {
        var config = LoadConfig(data);
        //var solution = GetPassword_BruteForce(config);
        var solution = GetPassword_ViaAlgorithm(config);
        WriteLine($"Solution: {solution}");
        return solution;
    }

    public string ExecutePart2(string data)
    {
        var config = LoadConfig(data);
        config = config with { Start = config.Start + 100_000_000_000_000 };
        var solution = GetPassword_ViaAlgorithm(config);
        WriteLine($"Solution: {solution}");
        return solution;
    }

    /// <summary>
    /// Original Part 1 solution; simple brute force as described by the problem
    /// </summary>
    private string GetPassword_BruteForce(PasswordConfig config)
    {
        var extendedSeed = new StringBuilder(config.Seed);
        var targetMinLength = (config.Start + config.Length - 1);
        var step = 1;
        while (extendedSeed.Length < targetMinLength)
        {
            WriteLine($"Step {step} --------------------");

            var substringStart = (step - 1);
            var substringLength = step;

            WriteLine($"  Sub Length    {substringLength,4}");
            WriteLine($"  Start Indexes {substringStart,4} to {(substringStart + substringLength - 1),4}");

            var substring = extendedSeed.ToString().Substring(substringStart, step);
            extendedSeed.Append(substring.Reverse());

            WriteLine($"  End Indexes   {((extendedSeed.Length - substringLength)),4} to {(extendedSeed.Length - 1),4}");
            WriteLine($"  Extended Len  {(extendedSeed.Length),4}  ({config.Seed.Length} + {extendedSeed.Length - config.Seed.Length})");

            step++;
        }
        var password = extendedSeed.ToString().Substring((int)config.Start - 1, config.Length);

        return password;
    }

    /// <summary>
    /// Advanced solution built for part 2
    /// </summary>
    private string GetPassword_ViaAlgorithm(PasswordConfig config)
    {
        // find all "append windows" in the extended seed, so we can use them for positional lookups/backtracking
        var windows = new List<StepWindow>();
        var maxStep = (int)Math.Ceiling(ReverseTriangle(config.Start + config.Length));
        for (int step = 1; step <= maxStep; step++)
        {
            var endIndex = (config.Seed.Length - 1 + Triangle(step));
            windows.Add(new StepWindow(step, endIndex - (step - 1), endIndex));
        }

        long FindPreviousIndex(long index)
        {
            var window = windows.First(w => w.ContainsIndex(index));
            var offset = index - window.StartIndex; // relative position in the window
            // find where this section came from earlier in the string
            var sourceEndIndex = (window.step - 1) + (window.step - 1);
            var sourceIndex = sourceEndIndex - offset; // offset from the end because they get reversed
            return sourceIndex;
        }

        char FindSeedCharacter(long finalIndex)
        {
            long index = finalIndex;
            while(index >= config.Seed.Length)
            {
                index = FindPreviousIndex(index);
            }
            return config.Seed[(int)index];
        }

        var finalPasswordIndexValues = Enumerable.Range(0, config.Length).Select(x => x + config.Start - 1).ToList();

        var password = new string(finalPasswordIndexValues.Select(FindSeedCharacter).ToArray());
        return password;
    }

    public record StepWindow(int step, long StartIndex, long EndIndex)
    {
        public bool ContainsIndex(long index) => index >= StartIndex && index <= EndIndex;
    };

    /// <summary>
    ///  Calculates Triangle number (total items in a triangle of level n)
    /// </summary>
    private static long Triangle(long n) => (n * (n + 1)) / 2;

    /// <summary>
    /// Calculates the level (n) that would produce a triangle of T (input) items
    /// </summary>
    private static double ReverseTriangle(long T) => (Math.Sqrt((8 * (double)T) + 1) - 1) / 2;

}