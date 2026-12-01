namespace Core.Shared.Extensions
{
    public static class StringExtensions
    {
        extension(string source)
        {
            /// <summary>
            /// Split a string into a list of lines, accounting for windows (\r\n) and linux (\n) line endings.
            /// </summary>
            public List<string> ToLines(bool removeEmptyLines = false)
            {
                StringSplitOptions splitOptions = StringSplitOptions.None;
                if (removeEmptyLines)
                {
                    splitOptions = StringSplitOptions.RemoveEmptyEntries;
                }

                return source.Split(new string[] { "\r\n", "\r", "\n" }, splitOptions).ToList();
            }
        }
    }
}
