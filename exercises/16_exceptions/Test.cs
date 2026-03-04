using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("insufficient_funds_exception", () =>
        {
            var ex = new InsufficientFundsException(150m, 100m);

            Sharpfy.AssertEq(ex.Amount, 150m, "amount is 150");
            Sharpfy.AssertEq(ex.Balance, 100m, "balance is 100");
            Sharpfy.AssertEq(ex.Message, "Insufficient funds: tried to withdraw 150 but balance is 100", "message is correct");
        });

        Sharpfy.Run("parse_int_valid", () =>
        {
            Sharpfy.AssertEq(SafeParser.ParseInt("42"), 42, "parses 42");
            Sharpfy.AssertEq(SafeParser.ParseInt("-7"), -7, "parses -7");
            Sharpfy.AssertEq(SafeParser.ParseInt("0"), 0, "parses 0");
        });

        Sharpfy.Run("parse_int_invalid_throws", () =>
        {
            Sharpfy.AssertThrows<FormatException>(() => SafeParser.ParseInt("abc"), "abc throws FormatException");
            Sharpfy.AssertThrows<FormatException>(() => SafeParser.ParseInt(""), "empty string throws FormatException");
            Sharpfy.AssertThrows<FormatException>(() => SafeParser.ParseInt("12.5"), "decimal throws FormatException");
        });

        Sharpfy.Run("parse_int_or_default_valid", () =>
        {
            Sharpfy.AssertEq(SafeParser.ParseIntOrDefault("42", -1), 42, "parses 42");
            Sharpfy.AssertEq(SafeParser.ParseIntOrDefault("0", -1), 0, "parses 0");
        });

        Sharpfy.Run("parse_int_or_default_invalid", () =>
        {
            Sharpfy.AssertEq(SafeParser.ParseIntOrDefault("abc", -1), -1, "returns default for abc");
            Sharpfy.AssertEq(SafeParser.ParseIntOrDefault("", 99), 99, "returns default for empty string");
        });

        Sharpfy.Run("divide_valid", () =>
        {
            Sharpfy.AssertEq(SafeParser.Divide(10, 3), 3, "10 / 3 = 3 (integer division)");
            Sharpfy.AssertEq(SafeParser.Divide(0, 5), 0, "0 / 5 = 0");
            Sharpfy.AssertEq(SafeParser.Divide(-6, 2), -3, "-6 / 2 = -3");
        });

        Sharpfy.Run("divide_by_zero_throws", () =>
        {
            Sharpfy.AssertThrows<DivideByZeroException>(() => SafeParser.Divide(10, 0), "divide by zero throws");
        });

        Sharpfy.Run("try_execute_success", () =>
        {
            var result = SafeParser.TryExecute(() => { var x = 1 + 1; });

            Sharpfy.AssertTrue(result.success, "success is true");
            Sharpfy.AssertNull(result.error, "error is null on success");
        });

        Sharpfy.Run("try_execute_failure", () =>
        {
            var result = SafeParser.TryExecute(() => throw new InvalidOperationException("boom"));

            Sharpfy.AssertFalse(result.success, "success is false");
            Sharpfy.AssertEq(result.error, "boom", "error contains exception message");
        });

        Sharpfy.Report();
    }
}
