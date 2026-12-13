using Core.Shared;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Core.Day07
{
    public static class LocationInstructions
    {

        public interface ILocationInstruction
        {
            string Description { get; }
            string LocationId { get; }
            GridCoordinate? GetCoordinate(Dictionary<string, GridCoordinate> map);
        }

        public interface IParseableLocationInstruction : ILocationInstruction
        {
            static abstract Regex InputPattern { get; }
            void Configure(Match match);
        }

        public static ILocationInstruction CreateInstruction(string instructionText)
        {
            var instructionTypes = new List<Type>
            {
                typeof(KnownLocationInstruction),
                typeof(RelativeLocationInstruction),
                typeof(BetweenLocationInstruction)
            };
            foreach (var buttonType in instructionTypes)
            {
                var patternProperty = buttonType.GetProperty(nameof(IParseableLocationInstruction.InputPattern), System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
                if (patternProperty == null) continue;
                var pattern = (Regex)patternProperty.GetValue(null)!;
                var match = pattern.Match(instructionText);
                if (match.Success)
                {
                    var instructionInstance = (IParseableLocationInstruction)Activator.CreateInstance(buttonType)!;
                    instructionInstance.Configure(match);
                    return instructionInstance;
                }
            }
            throw new ArgumentException($"unable to parse instruction: \"{instructionText}\"", nameof(instructionText));
        }

        [DebuggerDisplay("{Description}")]
        public class KnownLocationInstruction : IParseableLocationInstruction
        {
            public string Description => $"{LocationId} = {Coordinate}";
            public static Regex InputPattern => new(@"(?<id>\S+) is at (?<x>-?\d+),(?<y>-?\d+)"); // sample: "A is at 10606,13707"
            public string LocationId { get; private set; } = "";
            public void Configure(Match match)
            {
                LocationId = match.Groups["id"].Value;
                var x = int.Parse(match.Groups["x"].Value);
                var y = int.Parse(match.Groups["y"].Value);
                Coordinate = new(x, y);
            }
            public GridCoordinate Coordinate { get; private set; } = null!;
            public GridCoordinate? GetCoordinate(Dictionary<string, GridCoordinate> map) => Coordinate;
        }

        [DebuggerDisplay("{Description}")]
        public class RelativeLocationInstruction : IParseableLocationInstruction
        {
            public string Description => $"{LocationId} is {Delta} from {OtherId}";
            public static Regex InputPattern => new(@"(?<id>\S+) is (?<dx>[+-]?\d+),(?<dy>[+-]?\d+) from (?<otherId>\S+)"); // sample: "B is +17,-161 from A"
            public string LocationId { get; private set; } = "";
            public void Configure(Match match)
            {
                LocationId = match.Groups["id"].Value;
                var dx = int.Parse(match.Groups["dx"].Value);
                var dy = int.Parse(match.Groups["dy"].Value);
                Delta = new(dx, dy);
                OtherId = match.Groups["otherId"].Value;
            }
            public GridVector Delta { get; private set; } = null!;
            public string OtherId { get; private set; } = null!;

            public GridCoordinate? GetCoordinate(Dictionary<string, GridCoordinate> map)
            {
                if(!map.ContainsKey(OtherId)) { return null; } // can't lookup other location
                var otherLoc = map[OtherId];
                var calculatedLoc = otherLoc + Delta;
                return calculatedLoc;
            }
        }

        [DebuggerDisplay("{Description}")]
        public class BetweenLocationInstruction : IParseableLocationInstruction
        {
            public string Description => $"{LocationId} Between {OtherA} & {OtherB}";
            public static Regex InputPattern => new(@"(?<id>\S+) is between (?<otherA>\S+) and (?<otherB>\S+)"); // sample: "SHOVEL is between F and C"
            public string LocationId { get; private set; } = "";
            public void Configure(Match match)
            {
                LocationId = match.Groups["id"].Value;
                OtherA = match.Groups["otherA"].Value;
                OtherB = match.Groups["otherB"].Value;
            }
            public string OtherA { get; private set; } = null!;
            public string OtherB { get; private set; } = null!;

            public GridCoordinate? GetCoordinate(Dictionary<string, GridCoordinate> map)
            {
                if (!map.ContainsKey(OtherA) || !map.ContainsKey(OtherB)) { return null; } // can't lookup other locations

                var a = map[OtherA];
                var b = map[OtherB];

                int midpoint(int v1, int v2) => (v1 + v2) / 2;

                return new GridCoordinate(midpoint(a.X, b.X), midpoint(a.Y, b.Y));
            }
        }

    }

}