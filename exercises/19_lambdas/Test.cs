using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("count_where_ints", () =>
        {
            int[] nums = { 1, 2, 3, 4, 5, 6 };

            Sharpfy.AssertEq(LambdaOps.CountWhere(nums, n => n % 2 == 0), 3, "three even numbers");
            Sharpfy.AssertEq(LambdaOps.CountWhere(nums, n => n > 4), 2, "two numbers greater than 4");
        });

        Sharpfy.Run("count_where_strings", () =>
        {
            string[] words = { "cat", "door", "hi", "elephant" };

            Sharpfy.AssertEq(LambdaOps.CountWhere(words, w => w.Length > 3), 2, "two words longer than 3");
            Sharpfy.AssertEq(LambdaOps.CountWhere(words, w => w.Contains("o")), 1, "one word contains 'o'");
        });

        Sharpfy.Run("count_where_empty", () =>
        {
            Sharpfy.AssertEq(LambdaOps.CountWhere(new int[0], n => true), 0, "empty array returns 0");
        });

        Sharpfy.Run("apply_twice", () =>
        {
            Sharpfy.AssertEq(LambdaOps.ApplyTwice(x => x + 1, 5), 7, "increment twice: 5 -> 6 -> 7");
            Sharpfy.AssertEq(LambdaOps.ApplyTwice(x => x * 2, 3), 12, "double twice: 3 -> 6 -> 12");
            Sharpfy.AssertEq(LambdaOps.ApplyTwice(x => x * x, 2), 16, "square twice: 2 -> 4 -> 16");
        });

        Sharpfy.Run("compose", () =>
        {
            Func<int, int> addOne = x => x + 1;
            Func<int, int> doubleIt = x => x * 2;
            var addOneThenDouble = LambdaOps.Compose(doubleIt, addOne);
            var doubleThenAddOne = LambdaOps.Compose(addOne, doubleIt);

            Sharpfy.AssertEq(addOneThenDouble(3), 8, "double(addOne(3)) = double(4) = 8");
            Sharpfy.AssertEq(doubleThenAddOne(3), 7, "addOne(double(3)) = addOne(6) = 7");
        });

        Sharpfy.Run("compose_string", () =>
        {
            Func<string, string> upper = s => s.ToUpper();
            Func<string, string> exclaim = s => s + "!";
            var shout = LambdaOps.Compose(upper, exclaim);

            Sharpfy.AssertEq(shout("hello"), "HELLO!", "upper(exclaim(hello)) = HELLO!");
        });

        Sharpfy.Run("make_counter", () =>
        {
            var counter = LambdaOps.MakeCounter();

            Sharpfy.AssertEq(counter(), 1, "first call returns 1");
            Sharpfy.AssertEq(counter(), 2, "second call returns 2");
            Sharpfy.AssertEq(counter(), 3, "third call returns 3");
        });

        Sharpfy.Run("make_counter_independent", () =>
        {
            var a = LambdaOps.MakeCounter();
            var b = LambdaOps.MakeCounter();

            Sharpfy.AssertEq(a(), 1, "counter a starts at 1");
            Sharpfy.AssertEq(a(), 2, "counter a is at 2");
            Sharpfy.AssertEq(b(), 1, "counter b starts at 1 independently");
            Sharpfy.AssertEq(a(), 3, "counter a continues at 3");
            Sharpfy.AssertEq(b(), 2, "counter b continues at 2");
        });

        Sharpfy.Report();
    }
}
