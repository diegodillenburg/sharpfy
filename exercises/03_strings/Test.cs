using System;

public class Program
{
    public static void Main()
    {
        Sharpfy.Run("Reverse a word", () =>
        {
            var result = Strings.Reverse("hello");

            Sharpfy.AssertEq(result, "olleh", "Reverse('hello')");
        });

        Sharpfy.Run("Reverse empty string", () =>
        {
            var result = Strings.Reverse("");

            Sharpfy.AssertEq(result, "", "Reverse('')");
        });

        Sharpfy.Run("Reverse palindrome", () =>
        {
            var result = Strings.Reverse("racecar");

            Sharpfy.AssertEq(result, "racecar", "Reverse('racecar')");
        });

        Sharpfy.Run("CountVowels in mixed case", () =>
        {
            var result = Strings.CountVowels("Hello World");

            Sharpfy.AssertEq(result, 3, "CountVowels('Hello World')");
        });

        Sharpfy.Run("CountVowels with no vowels", () =>
        {
            var result = Strings.CountVowels("rhythm");

            Sharpfy.AssertEq(result, 0, "CountVowels('rhythm')");
        });

        Sharpfy.Run("CountVowels all vowels", () =>
        {
            var result = Strings.CountVowels("aeiouAEIOU");

            Sharpfy.AssertEq(result, 10, "CountVowels('aeiouAEIOU')");
        });

        Sharpfy.Run("ToCamelCase basic conversion", () =>
        {
            var result = Strings.ToCamelCase("hello_world");

            Sharpfy.AssertEq(result, "helloWorld", "ToCamelCase('hello_world')");
        });

        Sharpfy.Run("ToCamelCase multi-segment", () =>
        {
            var result = Strings.ToCamelCase("get_user_name");

            Sharpfy.AssertEq(result, "getUserName", "ToCamelCase('get_user_name')");
        });

        Sharpfy.Run("ToCamelCase single word", () =>
        {
            var result = Strings.ToCamelCase("hello");

            Sharpfy.AssertEq(result, "hello", "ToCamelCase('hello')");
        });

        Sharpfy.Run("Truncate long string", () =>
        {
            var result = Strings.Truncate("Hello, World!", 10);

            Sharpfy.AssertEq(result, "Hello, ...", "Truncate('Hello, World!', 10)");
        });

        Sharpfy.Run("Truncate string that fits", () =>
        {
            var result = Strings.Truncate("Hi", 10);

            Sharpfy.AssertEq(result, "Hi", "Truncate('Hi', 10) unchanged");
        });

        Sharpfy.Run("Truncate exact length", () =>
        {
            var result = Strings.Truncate("Hello", 5);

            Sharpfy.AssertEq(result, "Hello", "Truncate('Hello', 5) unchanged");
        });

        Sharpfy.Report();
    }
}
