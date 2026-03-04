using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("pair_stores_values", () =>
        {
            var p = new Pair<int>(10, 20);

            Sharpfy.AssertEq(p.First, 10, "first is 10");
            Sharpfy.AssertEq(p.Second, 20, "second is 20");
        });

        Sharpfy.Run("pair_contains", () =>
        {
            var p = new Pair<string>("hello", "world");

            Sharpfy.AssertTrue(p.Contains("hello"), "contains first element");
            Sharpfy.AssertTrue(p.Contains("world"), "contains second element");
            Sharpfy.AssertFalse(p.Contains("other"), "does not contain absent element");
        });

        Sharpfy.Run("swap_exchanges_values", () =>
        {
            int a = 1, b = 2;
            GenericUtils.Swap(ref a, ref b);

            Sharpfy.AssertEq(a, 2, "a is now 2");
            Sharpfy.AssertEq(b, 1, "b is now 1");

            string x = "foo", y = "bar";
            GenericUtils.Swap(ref x, ref y);

            Sharpfy.AssertEq(x, "bar", "x is now bar");
            Sharpfy.AssertEq(y, "foo", "y is now foo");
        });

        Sharpfy.Run("filter_returns_matching_elements", () =>
        {
            int[] nums = { 1, 2, 3, 4, 5, 6 };

            int[] evens = GenericUtils.Filter(nums, n => n % 2 == 0);

            Sharpfy.AssertEq(evens.Length, 3, "three even numbers");
            Sharpfy.AssertEq(evens[0], 2, "first even is 2");
            Sharpfy.AssertEq(evens[1], 4, "second even is 4");
            Sharpfy.AssertEq(evens[2], 6, "third even is 6");
        });

        Sharpfy.Run("filter_empty_result", () =>
        {
            string[] words = { "cat", "dog" };

            string[] result = GenericUtils.Filter(words, w => w.Length > 5);

            Sharpfy.AssertEq(result.Length, 0, "no matches yields empty array");
        });

        Sharpfy.Run("minstack_push_pop", () =>
        {
            var stack = new MinStack<int>();
            stack.Push(3);
            stack.Push(1);
            stack.Push(2);

            Sharpfy.AssertEq(stack.Count, 3, "count is 3");
            Sharpfy.AssertEq(stack.Pop(), 2, "pop returns 2");
            Sharpfy.AssertEq(stack.Pop(), 1, "pop returns 1");
            Sharpfy.AssertEq(stack.Pop(), 3, "pop returns 3");
        });

        Sharpfy.Run("minstack_tracks_minimum", () =>
        {
            var stack = new MinStack<int>();
            stack.Push(5);
            Sharpfy.AssertEq(stack.Min(), 5, "min is 5 after pushing 5");

            stack.Push(3);
            Sharpfy.AssertEq(stack.Min(), 3, "min is 3 after pushing 3");

            stack.Push(7);
            Sharpfy.AssertEq(stack.Min(), 3, "min is still 3 after pushing 7");

            stack.Pop();
            Sharpfy.AssertEq(stack.Min(), 3, "min is still 3 after popping 7");

            stack.Pop();
            Sharpfy.AssertEq(stack.Min(), 5, "min is back to 5 after popping 3");
        });

        Sharpfy.Run("minstack_empty_throws", () =>
        {
            var stack = new MinStack<int>();

            Sharpfy.AssertThrows<InvalidOperationException>(() => stack.Pop(), "pop on empty throws");
            Sharpfy.AssertThrows<InvalidOperationException>(() => stack.Min(), "min on empty throws");
        });

        Sharpfy.Report();
    }
}
