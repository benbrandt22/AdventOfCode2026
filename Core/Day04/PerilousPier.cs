using Core.Shared.Modules;
using Core.Shared.Extensions;

namespace Core.Day04;

public class PerilousPier : BaseDayModule
{
    public PerilousPier(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 4, "Perilous Pier");

    [Fact] public void Part1_Sample() => ExecutePart1(SampleData()).ShouldBe(16);
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2(SampleData()).ShouldBe(-1);
    [Fact] public void Part2() => ExecutePart2(InputData());

    public long ExecutePart1(string data)
    {
        var barcodes = LoadBarcodes(data);

        var shortestInstructions = barcodes
            .Select(barcode => FindShortestInstruction(barcode))
            .ToList();

        var solution = shortestInstructions.Sum(i => i.Length);
        WriteLine($"Total of shortest instructions: {solution}");
        return solution;
    }

    public long ExecutePart2(string data)
    {
        var solution = 0;
        WriteLine($"Solution: {solution}");
        return solution;
    }

    private List<Barcode> LoadBarcodes(string data)
    {
        var barcodes = data.ToLines(removeEmptyLines: true)
            .Select(line => new Barcode(line))
            .ToList();
        WriteLine($"Loaded {barcodes.Count} barcodes");
        return barcodes;
    }

    public string FindShortestInstruction(Barcode barcode)
    {
        var possibleInstructions = new List<string>();

        for (int i = 0; i < barcode.Length; i++)
        {
            possibleInstructions = GetNextPossibleInstructions(possibleInstructions, barcode.Value[i]);
            foreach (var possibleInstruction in possibleInstructions)
            {
                if(barcode.TryPrintInstruction(possibleInstruction))
                {
                    WriteLine($"{barcode.Value, -12} => {possibleInstruction, -12} ({possibleInstruction.Length})");
                    return possibleInstruction;
                }
            }
        }
        throw new InvalidOperationException("No valid instruction found for the given barcode.");
    }

    private List<string> GetNextPossibleInstructions(List<string> previousInstructions, char nextChar)
    {
        var possibleChars = "roygbv";
        var nextInstructions = new List<string>();

        if(previousInstructions.Count == 0)
        {
            previousInstructions.Add(string.Empty);
        }

        foreach (var prevInstr in previousInstructions)
        {
            if(nextChar == '?')
            {
                foreach (var possibleChar in possibleChars)
                {
                    nextInstructions.Add(prevInstr + possibleChar);
                }
            }
            else
            {
                nextInstructions.Add(prevInstr + nextChar);
            }
        }

        return nextInstructions;
    }

    public class Barcode(string Value)
    {
        public int Length => Value.Length;

        public string Value { get; } = Value;

        /// <summary>
        /// Repeats the given instruction and checks to see if it's valid (true) for this barcode
        /// </summary>
        public bool TryPrintInstruction(string instruction)
        {
            ArgumentOutOfRangeException.ThrowIfZero(instruction.Length, nameof(instruction));
            // repeat the instruction out to the length of the barcode value
            var repeatedToLength = instruction
                .Repeat((int)Math.Ceiling((decimal)Value.Length / (decimal)instruction.Length))
                .Substring(0, Value.Length);
            // compare the repeated instruction to the barcode value
            for (int i = 0; i < Length; i++)
            {
                var currentBarcodeChar = Value[i];
                if (currentBarcodeChar != '?' && currentBarcodeChar != repeatedToLength[i])
                {
                    return false;
                }
            }
            // no issues found
            return true;
        }
    }
}