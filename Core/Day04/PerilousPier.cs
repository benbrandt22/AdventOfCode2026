using Core.Shared.Modules;
using Core.Shared.Extensions;
using System.Text;

namespace Core.Day04;

public class PerilousPier : BaseDayModule
{
    public PerilousPier(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 4, "Perilous Pier");

    [Fact] public void Part1_Sample() => ExecutePart1("""
        rgbrgbrgbr
        ?rv
        o??v???y
        ??bg?v??
        ??b?????
        ???
        """).ShouldBe(16);
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2("""
        rro??
        ?g
        ?g???
        ??r?????
        ??g?
        ??
        yy?v?o
        ???v
        b?g??
        ?y??v?or
        ????r?o
        ??
        ?????
        ?r??v?r
        """).ShouldBe(16);

    [Fact] public void Part2() => ExecutePart2(InputData());

    public long ExecutePart1(string data)
    {
        var barcodes = LoadBarcodes(data);

        var shortestInstructions = barcodes
            .Select(FindShortestInstruction)
            .ToList();

        var solution = shortestInstructions.Sum(i => i.Length);
        WriteLine($"Total of shortest instructions: {solution}");
        return solution;
    }

    public long ExecutePart2(string data)
    {
        var bigBarcode = new Barcode(string.Concat(data.ToLines(removeEmptyLines: true)));
        WriteLine($"Big barcode length: {bigBarcode.Length}");

        var instruction = FindShortestInstruction(bigBarcode);

        var solution = instruction.Length;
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

    private string FindShortestInstruction(Barcode barcode)
    {
        for (int instructionLength = 1; instructionLength <= barcode.Length; instructionLength++)
        {
            if(TryFindInstruction(barcode, instructionLength, out var instruction))
            {
                WriteLine($"{barcode.Value,-12} Found valid instruction: {instruction,-12} ({instruction.Length})");
                return instruction;
            }
        }
        throw new InvalidOperationException("No valid instruction found for the given barcode.");
    }

    private bool TryFindInstruction(Barcode barcode, int instructionLength, out string instruction)
    {
        var instructionBuilder = new StringBuilder(instructionLength);
        for (int instructionIndex = 0; instructionIndex < instructionLength; instructionIndex++)
        {
            // scan all possible positions along the barcode
            var possiblesHere = barcode.Value.Skip(instructionIndex).ItemsEvery(instructionLength)
                .Where(c => c != '?').Distinct().ToList();

            if(possiblesHere.Count > 1)
            {
                // this position does not have a solution, so this instruction length is invalid
                instruction = string.Empty;
                return false;
            }
            else if (possiblesHere.Count == 1)
            {
                instructionBuilder.Append(possiblesHere[0]);
            }
            else
            {
                // anything can go here
                instructionBuilder.Append('?');
            }
        }

        // we have a workable instruction
        instruction = instructionBuilder.ToString();
        return true;
    }

    public record Barcode(string Value)
    {
        public int Length => Value.Length;
    }
}