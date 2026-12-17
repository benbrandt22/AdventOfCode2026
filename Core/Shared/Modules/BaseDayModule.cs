using System.Management;

namespace Core.Shared.Modules
{
    public abstract class BaseDayModule
    {
        private readonly ITestOutputHelper _testOutputHelper;
        private InputDataProvider _inputDataProvider = new InputDataProvider();

        public BaseDayModule(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper = testOutputHelper;

            // the test class gets instantiated once per test, so we can output the header here to make it display at the start of each unit test
            WriteLine($"Advent of Code {DayInfo.Year} - Day {DayInfo.Day}: {DayInfo.Title}");
        }

        public abstract DayInfo DayInfo { get; }

        protected string SampleData() => _inputDataProvider.GetInputData(DayInfo, InputType.Sample);
        protected string InputData() => _inputDataProvider.GetInputData(DayInfo, InputType.Input);

        /// <summary>
        /// Writes the provided line to the test output, followed by <see cref="Environment.NewLine"/>.
        /// </summary>
        public void WriteLine(string? line = null) => _testOutputHelper.WriteLine(line ?? string.Empty);

        /// <summary>
        /// Writes each of the provided lines to the test output,
        /// each followed by <see cref="Environment.NewLine"/>.
        /// </summary>
        public void WriteLines(IEnumerable<string> lines) => lines.ToList().ForEach(WriteLine);

        /// <summary>
        /// Writes each of the provided items to the test output, rendered
        /// via <see cref="object.ToString"/>, each followed by <see cref="Environment.NewLine"/>.
        /// </summary>
        public void WriteLines<T>(IEnumerable<T> items) => WriteLines(items.Select(item => item?.ToString() ?? ""));
    }
}
