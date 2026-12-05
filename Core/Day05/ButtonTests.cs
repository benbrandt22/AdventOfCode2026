namespace Core.Day05
{
    public class ButtonTests
    {
        [Theory]
        // append input
        [InlineData(0, "[0]", 0)]
        [InlineData(0, "[3]", 3)]
        [InlineData(5, "[7]", 57)]
        [InlineData(78, "[3]", 783)]
        // multiply
        [InlineData(0, "[*11]", 0)]
        [InlineData(123, "[*11]", 1353)]
        [InlineData(5, "[*3]", 15)]
        // divide
        [InlineData(118, "[/7]", 16)]
        [InlineData(16, "[/7]", 2)]
        [InlineData(8, "[/2]", 4)]
        [InlineData(0, "[/2]", 0)]
        // replace
        [InlineData(101, "[1->8]", 808)]
        [InlineData(0, "[0->8]", 8)]
        [InlineData(123, "[1->9]", 923)]
        // octal
        [InlineData(123, "[oct]", 173)]
        [InlineData(173, "[oct]", 255)]
        [InlineData(8, "[oct]", 10)]
        // backspace
        [InlineData(26, "[bksp]", 2)]
        [InlineData(2, "[bksp]", 0)]
        [InlineData(0, "[bksp]", 0)]
        public void Button_UpdatesScreen_AsExpected(int initialScreen, string buttonText, int expectedScreen)
        {
            var button = Buttons.CreateButton(buttonText);
            if (button == null)
            {
                throw new InvalidOperationException($"No button found for text: {buttonText}");
            }

            var result = button.Press(initialScreen);

            result.ShouldBe(expectedScreen);
        }

        [Theory]
        // Examples from part 2
        [InlineData(4096, "[*2]", 8192)] // (still under 4-digit limit)
        [InlineData(8192, "[*2]", 8192)] // no change
        // append input
        [InlineData(123, "[4]", 1234)]
        [InlineData(1234, "[5]", 1234)]
        // multiply
        [InlineData(222, "[*2]", 444)]
        [InlineData(9999, "[*1]", 9999)]
        [InlineData(5000, "[*2]", 5000)]
        public void FourDigitLimitedButton_UpdatesScreen_AsExpected(int initialScreen, string buttonText, int expectedScreen)
        {
            var baseButton = Buttons.CreateButton(buttonText);
            if (baseButton == null)
            {
                throw new InvalidOperationException($"No button found for text: {buttonText}");
            }

            var limitedButton = new Buttons.DigitLimitedButton(baseButton, 4);

            var result = limitedButton.Press(initialScreen);

            result.ShouldBe(expectedScreen);
        }

    }
}
