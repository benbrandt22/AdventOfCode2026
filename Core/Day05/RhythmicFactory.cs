using Core.Shared.Modules;
using static Core.Day05.Buttons;

namespace Core.Day05;

public class RhythmicFactory : BaseDayModule
{
    public RhythmicFactory(ITestOutputHelper outputHelper) : base(outputHelper) { }

    public override DayInfo DayInfo => new(2026, 5, "Rhythmic Factory");

    [Fact] public void Part1_Sample() => ExecutePart1("[9] [*9] [/2] [1->9] [oct] [bksp]").ShouldBe(4268);
    [Fact] public void Part1() => ExecutePart1(InputData());

    [Fact] public void Part2_Sample() => ExecutePart2("[9] [*9] [/2] [1->9] [oct] [bksp]").ShouldBe(35332647);
    [Fact] public void Part2() => ExecutePart2(InputData());

    public long ExecutePart1(string data)
    {
        var buttons = LoadButtons(data);

        // start with zero from pressing no buttons
        var allPossibleNumbers = new HashSet<long> { 0 }; // using Hashset since we want unique numbers only

        int totalPresses = 3;

        var previousRoundOutputs = new HashSet<long>(allPossibleNumbers);
        for (int press = 0; press < totalPresses; press++)
        {
            var thisRoundOutputs = new HashSet<long>();
            foreach (var previousRoundScreen in previousRoundOutputs)
            {
                buttons.ForEach(button =>
                {
                    thisRoundOutputs.Add(button.Press(previousRoundScreen));
                });
            }
            // save all the values from this "press" round into our collection of all possible numbers
            allPossibleNumbers.UnionWith(thisRoundOutputs);
            // pass the current round of outputs into the next round
            previousRoundOutputs = thisRoundOutputs;
        }

        WriteLine($"Found {allPossibleNumbers.Count} possible outputs for up to {totalPresses} presses");

        var solution = allPossibleNumbers.Sum();
        WriteLine($"Sum of all possible numbers: {solution}");
        return solution;
    }

    public long ExecutePart2(string data)
    {
        var buttons = LoadButtons(data, digitLimit: 4);

        // start with zero from pressing no buttons
        var allPossibleNumbers = new HashSet<long> { 0 }; // using Hashset since we want unique numbers only

        int press = 0;

        var previousRoundOutputs = new HashSet<long>(allPossibleNumbers);
        while (true)
        {
            var thisRoundOutputs = new HashSet<long>();
            foreach (var previousRoundScreen in previousRoundOutputs)
            {
                buttons.ForEach(button =>
                {
                    thisRoundOutputs.Add(button.Press(previousRoundScreen));
                });
            }
            // save all the values from this "press" round into our collection of all possible numbers
            var previousAllOutputCount = allPossibleNumbers.Count;
            allPossibleNumbers.UnionWith(thisRoundOutputs);

            press++;

            bool newOutputsFound = allPossibleNumbers.Count > previousAllOutputCount;

            if (!newOutputsFound)
            {
                // all outputs have been found
                break;
            }

            // pass the current round of outputs into the next round
            previousRoundOutputs = thisRoundOutputs;
        }

        WriteLine($"Found {allPossibleNumbers.Count} possible outputs after {press} presses");

        var solution = allPossibleNumbers.Sum();
        WriteLine($"Sum of all possible numbers: {solution}");
        return solution;
    }

    private List<IFancyButton> LoadButtons(string data, int? digitLimit = null)
    {
        var buttonTexts = data.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var buttons = new List<IFancyButton>();
        foreach (var buttonText in buttonTexts)
        {
            var button = Buttons.CreateButton(buttonText);
            if(button == null)
            {
                throw new InvalidOperationException($"No button found for text: {buttonText}");
            }

            if (digitLimit != null)
            {
                buttons.Add(new DigitLimitedButton(button, digitLimit.Value));
            }
            else
            {
                buttons.Add(button);
            }
        }
        WriteLine($"Loaded {buttons.Count} buttons:");
        buttons.ForEach(b => WriteLine($"  {b.Description}"));
        return buttons;
    }

}