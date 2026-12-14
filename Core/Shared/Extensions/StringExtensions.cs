using System.Text;

namespace Core.Shared.Extensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// Reverses a string
        /// </summary>
        public static string? Reverse(this string? input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        extension(string source) //TODO: stop using extension blocks for basic methods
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

            /// <summary>
            /// Returns the given string repeated
            /// </summary>
            public string Repeat(int count)
            {
                ArgumentOutOfRangeException.ThrowIfNegative(count, nameof(count));
                if (string.IsNullOrEmpty(source) || count == 0)
                {
                    return string.Empty;
                }

                var builder = new StringBuilder(source.Length * count);
                for (var i = 0; i < count; i++) builder.Append(source);
                return builder.ToString();
            }

            /// <summary>
            /// Converts a string to a 2D character grid, where each line is a row and each character is a column.
            /// </summary>
            public Grid<char> ToGrid(bool removeEmptyLines = false)
            {
                var lines = source.ToLines(removeEmptyLines);
                var charArray = new char[lines[0].Length, lines.Count];
                for (var y = 0; y < lines.Count; y++)
                {
                    for (var x = 0; x < lines[0].Length; x++)
                    {
                        charArray[x, y] = lines[y][x];
                    }
                }
                return new Grid<char>(charArray);
            }

        }

        extension(IEnumerable<string> strings)
        {
            /// <summary>
            /// Joins the collection of strings together with the specified separator.
            /// Acts as a shortcut to string.Join() to allow inline use with a collection of strings.
            /// </summary>
            public string JoinWith(string separator) => string.Join(separator, strings);
        }
    }
}
