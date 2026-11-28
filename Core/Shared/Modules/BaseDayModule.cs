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

        
        public void WriteLine(string line) => _testOutputHelper.WriteLine(line);
    }
}
