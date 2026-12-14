using Core.Shared.Extensions;

namespace Core.Tests
{
    public class StringExtensionTests
    {

        [Theory]
        [InlineData("a", 1, "a")]
        [InlineData("a", 3, "aaa")]
        [InlineData("ab", 2, "abab")]
        [InlineData("Hello", 5, "HelloHelloHelloHelloHello")]
        [InlineData("x", 0, "")]
        [InlineData("", 1, "")]
        [InlineData("", 10, "")]
        public void StringRepeat_ReturnsRepeatedString(string input, int repeatCount, string expected)
        {
            var result = input.Repeat(repeatCount);
            result.ShouldBe(expected);
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("A", "A")]
        [InlineData("Abc", "cbA")]
        public void StringReverse_ReturnsExpectedString(string? input, string? expected)
        {
            var result = input.Reverse();
            result.ShouldBe(expected);
        }

    }
}
