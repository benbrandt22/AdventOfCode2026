using Core.Shared.Extensions;

namespace Core.Tests
{
    public class EnumerableExtensionsTests
    {

        public void ItemsEvery_ShouldReturnEveryNthItem()
        {
            var source = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var result = source.ItemsEvery(3);
            
            result.ShouldBe(new List<int> { 1, 4, 7, 10 });
        }

        public void ItemsEvery_ShouldReturnEveryNthItem_AfterInitialSkip()
        {
            var source = "abcdefghijklmnop";
            var result = new string(source.Skip(10).ItemsEvery(2).ToArray());
            result.ShouldBe("kmo");
        }

    }
}
