using System.Diagnostics;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Core.Day05
{
    public static class Buttons
    {
        public interface IFancyButton
        {
            string Description { get; }
            long Press(long screenInput);
        }

        public interface IParseableButton : IFancyButton
        {
            static abstract Regex ButtonPattern { get; }
            void Configure(Match match);
        }

        public static IFancyButton? CreateButton(string buttonText)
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
                var patternProperty = buttonType.GetProperty(nameof(IParseableButton.ButtonPattern), System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
                if (patternProperty == null) continue;
                var pattern = (Regex)patternProperty.GetValue(null)!;
                var match = pattern.Match(buttonText);
                if (match.Success)
                {
                    var buttonInstance = (IParseableButton)Activator.CreateInstance(buttonType)!;
                    buttonInstance.Configure(match);
                    return buttonInstance;
                }
            }
            return null; // No matching button found
        }

        [DebuggerDisplay("{Description}")]
        public class NumberAppendButton : IParseableButton
        {
            public string Description => $"Append {Number}";
            public static Regex ButtonPattern => new(@"\[(?<number>\d+)\]");
            public int Number { get; private set; }
            public void Configure(Match match) => Number = int.Parse(match.Groups["number"].Value);
            public long Press(long screenInput) => (screenInput * 10) + Number;
        }

        [DebuggerDisplay("{Description}")]
        public class MultiplyByNumberButton : IParseableButton
        {
            public string Description => $"Multiply by {Number}";
            public static Regex ButtonPattern => new(@"\[\*(?<number>\d+)\]");
            public int Number { get; private set; }
            public void Configure(Match match) => Number = int.Parse(match.Groups["number"].Value);
            public long Press(long screenInput) => screenInput * Number;
        }

        [DebuggerDisplay("{Description}")]
        public class DivideByNumberButton : IParseableButton
        {
            public string Description => $"Divide By {Number}";
            public static Regex ButtonPattern => new(@"\[/(?<number>\d+)\]");
            public int Number { get; private set; }
            public void Configure(Match match) => Number = int.Parse(match.Groups["number"].Value);
            public long Press(long screenInput) => (long)Math.Floor((decimal)screenInput / Number);
        }

        [DebuggerDisplay("{Description}")]
        public class ReplaceDigitButton : IParseableButton
        {
            public string Description => $"Replace {A} -> {B}";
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

        [DebuggerDisplay("{Description}")]
        public class OctalButton : IParseableButton
        {
            public string Description => "Octal";
            public static Regex ButtonPattern => new(@"\[oct\]");
            public void Configure(Match match) { }
            public long Press(long screenInput)
            {
                var octalString = Convert.ToString(screenInput, 8);
                return long.Parse(octalString);
            }
        }

        [DebuggerDisplay("{Description}")]
        public class BackspaceButton : IParseableButton
        {
            public string Description => "Backspace";
            public static Regex ButtonPattern => new(@"\[bksp\]");
            public void Configure(Match match) { }
            public long Press(long screenInput) => (long)Math.Floor((decimal)screenInput / 10m);
        }

        /// <summary>
        /// Wraps the supplied button behavior to prevent it from returning a value over a specified number of digits
        /// </summary>
        [DebuggerDisplay("{Description}")]
        public class DigitLimitedButton : IFancyButton
        {
            public DigitLimitedButton(IFancyButton button, int digitLimit)
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(digitLimit, nameof(digitLimit));
                Button = button;
                DigitLimit = digitLimit;
                _exclusiveUpperBound = (long)Math.Pow(10, digitLimit);
            }

            public int DigitLimit { get; }
            public IFancyButton Button { get; }

            public string Description => $"{DigitLimit}-Digit Limited: {Button.Description}";

            private long _exclusiveUpperBound;

            public long Press(long screenInput)
            {
                var newValue = Button.Press(screenInput);
                // return value unchanged if press would have pushed it over 4 digits
                return newValue >= _exclusiveUpperBound ? screenInput : newValue;
            }
        }
    }

}