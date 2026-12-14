using Core.Shared.Modules;
using Core.Shared.Extensions;
using Core.Shared;
using static Core.Day07.LocationInstructions;

namespace Core.Day07;

public class LavaFlows : BaseDayModule
{
    public LavaFlows(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 7, "Lava Flows");

    private string _sampleInput = """
        A is at 10606,13707
        B is +17,-161 from A
        C is -91,+60 from D
        E is at 10379,13888
        G is +0,-0 from H
        SHOVEL is between F and C
        F is at 9960,13817
        D is between E and B
        """;

    [Fact] public void Part1_Sample() => ExecutePart1(_sampleInput).ShouldBe(new GridCoordinate(10185, 13797));
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2(_sampleInput).ShouldBe(-1);
    [Fact] public void Part2() => ExecutePart2(InputData());

    public GridCoordinate ExecutePart1(string data)
    {
        var instructions = LoadInstructions(data);

        var map = new Dictionary<string, GridCoordinate>();
        var queue = new Queue<ILocationInstruction>(instructions);

        while (!map.ContainsKey("SHOVEL"))
        {
            var instruction = queue.Dequeue();
            var coord = instruction.GetCoordinate(map);
            if (coord == null)
            {
                // can't solve this one yet, put it back in the queue to check again later
                queue.Enqueue(instruction);
            }
            else
            {
                // save to the map and discard the completed instruction
                map[instruction.LocationId] = coord;
            }
        }

        var solution = map["SHOVEL"];
        WriteLine($"Solution: {solution}");
        return solution;
    }

    public long ExecutePart2(string data)
    {
        throw new NotImplementedException();
        //var solution = 0;
        //WriteLine($"Solution: {solution}");
        //return solution;
    }

    private List<ILocationInstruction> LoadInstructions(string data)
    {
        var instructions = data
            .ToLines(removeEmptyLines: true)
            .Select(LocationInstructions.CreateInstruction)
            .ToList();
        WriteLine($"Loaded {instructions.Count} instructions");
        return instructions;
    }

}