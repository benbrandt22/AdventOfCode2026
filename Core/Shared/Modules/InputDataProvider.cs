using Microsoft.Extensions.Configuration;

namespace Core.Shared.Modules;

public class InputDataProvider
{
    public string GetInputData(DayInfo dayInfo, InputType inputType, bool normalizeLineEndings = true)
    {
        // try getting from the file system first
        var fileName = $"{dayInfo.Year}-d{dayInfo.Day:00}-{inputType}.txt";
        var filePath = Path.Combine(AppContext.BaseDirectory, $"Day{dayInfo.Day:00}", fileName);
        if(!File.Exists(filePath))
        {
            if (inputType == InputType.Input)
            {
                AsyncHelper.RunSync(() => DownloadAdventOfCodeInputFileAsync(dayInfo.Year, dayInfo.Day, filePath));
            }
        }
        var content = File.ReadAllText(filePath);

        return normalizeLineEndings ? content.ReplaceLineEndings() : content;
    }

    /// <summary>
    /// Downloads the specified AOC input file to the specified path.
    /// </summary>
    /// <remarks>
    /// Adapted from https://www.nuget.org/packages/AdventOfCodeSupport
    /// </remarks>
    private async Task DownloadAdventOfCodeInputFileAsync(int year, int day, string filePath)
    {
        var configBuilder = new ConfigurationBuilder();
        // the type specified here is just so the secrets library can find the UserSecretId in the csproj file
        configBuilder.AddUserSecrets<InputDataProvider>();
        var config = configBuilder.Build();
        var cookie = config["session"];
        if (string.IsNullOrWhiteSpace(cookie))
        {
            throw new InvalidOperationException(
                "Unable to get input from AdventOfCode.com. No session cookie found. See ReadMe for details.");
        }
        
        var handler = new HttpClientHandler { UseCookies = false };
        var adventHttpClient = new HttpClient(handler) { BaseAddress = new Uri("https://adventofcode.com/") };
        adventHttpClient.DefaultRequestHeaders.Add("cookie", $"session={cookie.Trim()}");
        
        var result = await adventHttpClient.GetAsync($"{year}/day/{day}/input");
        if (!result.IsSuccessStatusCode)
            throw new Exception($"Input download {year} Day {day} failed. {result.ReasonPhrase}");

        var text = await result.Content.ReadAsStringAsync();
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        await File.WriteAllTextAsync(filePath, text);
        await Task.Delay(1000); // Rate limit input downloads.
    }
}

public enum InputType
{
    /// <summary>
    /// Sample input data from the problem description
    /// </summary>
    Sample,

    /// <summary>
    /// The large input data for the user to solve
    /// </summary>
    Input
}