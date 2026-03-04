using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Sharpfy.Run("apply_add", () =>
        {
            MathOp add = (a, b) => a + b;

            Sharpfy.AssertEq(DelegateOps.Apply(add, 3, 4), 7, "3 + 4 = 7");
            Sharpfy.AssertEq(DelegateOps.Apply(add, -1, 1), 0, "-1 + 1 = 0");
        });

        Sharpfy.Run("apply_multiply", () =>
        {
            MathOp mul = (a, b) => a * b;

            Sharpfy.AssertEq(DelegateOps.Apply(mul, 5, 6), 30, "5 * 6 = 30");
            Sharpfy.AssertEq(DelegateOps.Apply(mul, 0, 99), 0, "0 * 99 = 0");
        });

        Sharpfy.Run("create_multiplier", () =>
        {
            var triple = DelegateOps.CreateMultiplier(3);
            var double_ = DelegateOps.CreateMultiplier(2);

            Sharpfy.AssertEq(triple(5), 15, "triple(5) = 15");
            Sharpfy.AssertEq(double_(7), 14, "double(7) = 14");
            Sharpfy.AssertEq(DelegateOps.CreateMultiplier(0)(42), 0, "zero multiplier returns 0");
        });

        Sharpfy.Run("chain_actions", () =>
        {
            var log = new List<string>();
            Action<string> upper = s => log.Add(s.ToUpper());
            Action<string> lower = s => log.Add(s.ToLower());
            Action<string> raw = s => log.Add(s);

            var chained = DelegateOps.Chain(upper, lower, raw);
            chained("Hello");

            Sharpfy.AssertEq(log.Count, 3, "three actions executed");
            Sharpfy.AssertEq(log[0], "HELLO", "first action uppercased");
            Sharpfy.AssertEq(log[1], "hello", "second action lowercased");
            Sharpfy.AssertEq(log[2], "Hello", "third action kept raw");
        });

        Sharpfy.Run("chain_empty", () =>
        {
            var chained = DelegateOps.Chain();

            chained("test");
            Sharpfy.AssertTrue(true, "empty chain does nothing without error");
        });

        Sharpfy.Run("transform_all", () =>
        {
            int[] input = { 1, 2, 3, 4 };
            int[] result = DelegateOps.TransformAll(input, x => x * x);

            Sharpfy.AssertEq(result.Length, 4, "result has 4 elements");
            Sharpfy.AssertEq(result[0], 1, "1^2 = 1");
            Sharpfy.AssertEq(result[1], 4, "2^2 = 4");
            Sharpfy.AssertEq(result[2], 9, "3^2 = 9");
            Sharpfy.AssertEq(result[3], 16, "4^2 = 16");
        });

        Sharpfy.Run("transform_all_empty", () =>
        {
            int[] result = DelegateOps.TransformAll(new int[0], x => x + 1);

            Sharpfy.AssertEq(result.Length, 0, "empty array returns empty array");
        });

        Sharpfy.Report();
    }
}
