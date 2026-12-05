using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Core.Day05
{
    public static class Buttons
    {
        public interface IPressableFancyButton
        {
            long Press(long screenInput);
        }

        public interface IFancyButton : IPressableFancyButton
        {
            static abstract Regex ButtonPattern { get; }
            void Configure(Match match);
        }

        public static IPressableFancyButton? CreateButton(string buttonText)
        {
            var buttonTypes = new List<Type>
            {
                typeof(NumberAppendButton),
                typeof(MultiplyByNumberButton),
                typeof(DivideByNumberButton),
                typeof(ReplaceDigitButton),
                typeof(OctalButton),
                typeof(BackspaceButton)
            };
            foreach (var buttonType in buttonTypes)
            {
                var patternProperty = buttonType.GetProperty(nameof(IFancyButton.ButtonPattern), System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
                if (patternProperty == null) continue;
                var pattern = (Regex)patternProperty.GetValue(null)!;
                var match = pattern.Match(buttonText);
                if (match.Success)
                {
                    var buttonInstance = (IFancyButton)Activator.CreateInstance(buttonType)!;
                    buttonInstance.Configure(match);
                    return buttonInstance;
                }
            }
            return null; // No matching button found
        }

        [DebuggerDisplay("Append {Number}")]
        public class NumberAppendButton : IFancyButton
        {
            public static Regex ButtonPattern => new(@"\[(?<number>\d+)\]");
            public int Number { get; private set; }
            public void Configure(Match match) => Number = int.Parse(match.Groups["number"].Value);
            public long Press(long screenInput) => (screenInput * 10) + Number;
        }

        [DebuggerDisplay("Multiply by {Number}")]
        public class MultiplyByNumberButton : IFancyButton
        {
            public static Regex ButtonPattern => new(@"\[\*(?<number>\d+)\]");
            public int Number { get; private set; }
            public void Configure(Match match) => Number = int.Parse(match.Groups["number"].Value);
            public long Press(long screenInput) => screenInput * Number;
        }

        [DebuggerDisplay("Divide by {Number}")]
        public class DivideByNumberButton : IFancyButton
        {
            public static Regex ButtonPattern => new(@"\[/(?<number>\d+)\]");
            public int Number { get; private set; }
            public void Configure(Match match) => Number = int.Parse(match.Groups["number"].Value);
            public long Press(long screenInput) => (long)Math.Floor((decimal)screenInput / Number);
        }

        [DebuggerDisplay("Replace {A} -> {B}")]
        public class ReplaceDigitButton : IFancyButton
        {
            public static Regex ButtonPattern => new(@"\[(?<A>\d+)\-\>(?<B>\d+)\]");
            public int A { get; private set; }
            public int B { get; private set; }
            public void Configure(Match match)
            {
                A = int.Parse(match.Groups["A"].Value);
                B = int.Parse(match.Groups["B"].Value);
            }
            public long Press(long screenInput) => long.Parse($"{screenInput:D}".Replace($"{A:D}", $"{B:D}"));
        }

        [DebuggerDisplay("Octal")]
        public class OctalButton : IFancyButton
        {
            public static Regex ButtonPattern => new(@"\[oct\]");
            public void Configure(Match match) { }
            public long Press(long screenInput)
            {
                var octalString = Convert.ToString(screenInput, 8);
                return long.Parse(octalString);
            }
        }

        [DebuggerDisplay("Backspace")]
        public class BackspaceButton : IFancyButton
        {
            public static Regex ButtonPattern => new(@"\[bksp\]");
            public void Configure(Match match) { }
            public long Press(long screenInput) => (long)Math.Floor((decimal)screenInput / 10m);
        }
    }

}