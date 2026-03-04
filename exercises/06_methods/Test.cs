using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("clamp_within_range", () =>
        {
            Sharpfy.AssertEq(Methods.Clamp(5, 1, 10), 5, "5 clamped to [1,10] is 5");
            Sharpfy.AssertEq(Methods.Clamp(1, 1, 10), 1, "1 clamped to [1,10] is 1");
            Sharpfy.AssertEq(Methods.Clamp(10, 1, 10), 10, "10 clamped to [1,10] is 10");
        });

        Sharpfy.Run("clamp_outside_range", () =>
        {
            Sharpfy.AssertEq(Methods.Clamp(-5, 0, 100), 0, "-5 clamped to [0,100] is 0");
            Sharpfy.AssertEq(Methods.Clamp(200, 0, 100), 100, "200 clamped to [0,100] is 100");
        });

        Sharpfy.Run("clamp_invalid_range", () =>
        {
            Sharpfy.AssertThrows<ArgumentException>(() => Methods.Clamp(5, 10, 1), "min > max throws");
        });

        Sharpfy.Run("tryparse_valid_integers", () =>
        {
            bool ok = Methods.TryParse("42", out int result);

            Sharpfy.AssertTrue(ok, "parsing 42 succeeds");
            Sharpfy.AssertEq(result, 42, "result is 42");
        });

        Sharpfy.Run("tryparse_negative_number", () =>
        {
            bool ok = Methods.TryParse("-7", out int result);

            Sharpfy.AssertTrue(ok, "parsing -7 succeeds");
            Sharpfy.AssertEq(result, -7, "result is -7");
        });

        Sharpfy.Run("tryparse_invalid_strings", () =>
        {
            bool ok1 = Methods.TryParse("abc", out int r1);
            bool ok2 = Methods.TryParse("", out int r2);

            Sharpfy.AssertFalse(ok1, "parsing abc fails");
            Sharpfy.AssertEq(r1, 0, "result defaults to 0 on failure");
            Sharpfy.AssertFalse(ok2, "parsing empty string fails");
            Sharpfy.AssertEq(r2, 0, "result defaults to 0 on failure");
        });

        Sharpfy.Run("sum_various_inputs", () =>
        {
            Sharpfy.AssertEq(Methods.Sum(1, 2, 3), 6, "Sum(1,2,3) = 6");
            Sharpfy.AssertEq(Methods.Sum(10), 10, "Sum(10) = 10");
            Sharpfy.AssertEq(Methods.Sum(), 0, "Sum() = 0");
            Sharpfy.AssertEq(Methods.Sum(-1, 1), 0, "Sum(-1,1) = 0");
        });

        Sharpfy.Run("power_default_exponent", () =>
        {
            Sharpfy.AssertEq(Methods.Power(3), 9.0, "3^2 = 9 (default exponent)");
            Sharpfy.AssertEq(Methods.Power(5), 25.0, "5^2 = 25 (default exponent)");
        });

        Sharpfy.Run("power_explicit_exponent", () =>
        {
            Sharpfy.AssertEq(Methods.Power(2, 10), 1024.0, "2^10 = 1024");
            Sharpfy.AssertEq(Methods.Power(5, 0), 1.0, "5^0 = 1");
            Sharpfy.AssertEq(Methods.Power(2, 1), 2.0, "2^1 = 2");
        });

        Sharpfy.Report();
    }
}
