namespace Core.Shared.Extensions
{
    public static class EnumerableExtensions
    {
        /// <summary>
        /// Returns the first item and every item at the specified interval afterward
        /// </summary>
        public static IEnumerable<T> ItemsEvery<T>(this IEnumerable<T> source, int interval)
        {
            ArgumentNullException.ThrowIfNull(source, nameof(source));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(interval, nameof(interval));

            return source.Where((item, index) => index % interval == 0);
        }

    }
}
