using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("fizzbuzz_multiples_of_3", () =>
        {
            Sharpfy.AssertEq(ControlFlow.FizzBuzz(3), "Fizz", "FizzBuzz(3) returns Fizz");
            Sharpfy.AssertEq(ControlFlow.FizzBuzz(9), "Fizz", "FizzBuzz(9) returns Fizz");
        });

        Sharpfy.Run("fizzbuzz_multiples_of_5", () =>
        {
            Sharpfy.AssertEq(ControlFlow.FizzBuzz(5), "Buzz", "FizzBuzz(5) returns Buzz");
            Sharpfy.AssertEq(ControlFlow.FizzBuzz(20), "Buzz", "FizzBuzz(20) returns Buzz");
        });

        Sharpfy.Run("fizzbuzz_multiples_of_both", () =>
        {
            Sharpfy.AssertEq(ControlFlow.FizzBuzz(15), "FizzBuzz", "FizzBuzz(15) returns FizzBuzz");
            Sharpfy.AssertEq(ControlFlow.FizzBuzz(30), "FizzBuzz", "FizzBuzz(30) returns FizzBuzz");
        });

        Sharpfy.Run("fizzbuzz_plain_numbers", () =>
        {
            Sharpfy.AssertEq(ControlFlow.FizzBuzz(1), "1", "FizzBuzz(1) returns 1");
            Sharpfy.AssertEq(ControlFlow.FizzBuzz(7), "7", "FizzBuzz(7) returns 7");
        });

        Sharpfy.Run("grade_boundaries", () =>
        {
            Sharpfy.AssertEq(ControlFlow.Grade(100), 'A', "100 is A");
            Sharpfy.AssertEq(ControlFlow.Grade(90), 'A', "90 is A");
            Sharpfy.AssertEq(ControlFlow.Grade(89), 'B', "89 is B");
            Sharpfy.AssertEq(ControlFlow.Grade(80), 'B', "80 is B");
            Sharpfy.AssertEq(ControlFlow.Grade(70), 'C', "70 is C");
            Sharpfy.AssertEq(ControlFlow.Grade(60), 'D', "60 is D");
            Sharpfy.AssertEq(ControlFlow.Grade(59), 'F', "59 is F");
            Sharpfy.AssertEq(ControlFlow.Grade(0), 'F', "0 is F");
        });

        Sharpfy.Run("grade_invalid_scores", () =>
        {
            Sharpfy.AssertThrows<ArgumentOutOfRangeException>(() => ControlFlow.Grade(-1), "negative score throws");
            Sharpfy.AssertThrows<ArgumentOutOfRangeException>(() => ControlFlow.Grade(101), "score > 100 throws");
        });

        Sharpfy.Run("fibonacci_sequence", () =>
        {
            Sharpfy.AssertEq(ControlFlow.Fibonacci(0), 0L, "F(0) = 0");
            Sharpfy.AssertEq(ControlFlow.Fibonacci(1), 1L, "F(1) = 1");
            Sharpfy.AssertEq(ControlFlow.Fibonacci(2), 1L, "F(2) = 1");
            Sharpfy.AssertEq(ControlFlow.Fibonacci(10), 55L, "F(10) = 55");
            Sharpfy.AssertEq(ControlFlow.Fibonacci(20), 6765L, "F(20) = 6765");
        });

        Sharpfy.Run("fibonacci_negative_throws", () =>
        {
            Sharpfy.AssertThrows<ArgumentOutOfRangeException>(() => ControlFlow.Fibonacci(-1), "negative input throws");
        });

        Sharpfy.Run("palindrome_basic", () =>
        {
            Sharpfy.AssertTrue(ControlFlow.IsPalindrome("racecar"), "racecar is a palindrome");
            Sharpfy.AssertTrue(ControlFlow.IsPalindrome("RaceCar"), "RaceCar is a palindrome (case-insensitive)");
            Sharpfy.AssertFalse(ControlFlow.IsPalindrome("hello"), "hello is not a palindrome");
        });

        Sharpfy.Run("palindrome_edge_cases", () =>
        {
            Sharpfy.AssertTrue(ControlFlow.IsPalindrome(""), "empty string is a palindrome");
            Sharpfy.AssertTrue(ControlFlow.IsPalindrome("a"), "single char is a palindrome");
            Sharpfy.AssertTrue(ControlFlow.IsPalindrome("abba"), "abba is a palindrome");
        });

        Sharpfy.Report();
    }
}
