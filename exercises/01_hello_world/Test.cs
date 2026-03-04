using System;

public class Program
{
    public static void Main()
    {
        Sharpfy.Run("Greet returns greeting with name", () =>
        {
            var result = HelloWorld.Greet("Alice");

            Sharpfy.AssertEq(result, "Hello, Alice!", "Greet('Alice')");
        });

        Sharpfy.Run("Greet with different name", () =>
        {
            var result = HelloWorld.Greet("World");

            Sharpfy.AssertEq(result, "Hello, World!", "Greet('World')");
        });

        Sharpfy.Run("Greet with empty string", () =>
        {
            var result = HelloWorld.Greet("");

            Sharpfy.AssertEq(result, "Hello, !", "Greet('')");
        });

        Sharpfy.Run("Shout uppercases message", () =>
        {
            var result = HelloWorld.Shout("hello");

            Sharpfy.AssertEq(result, "HELLO", "Shout('hello')");
        });

        Sharpfy.Run("Shout with mixed case", () =>
        {
            var result = HelloWorld.Shout("Hello World");

            Sharpfy.AssertEq(result, "HELLO WORLD", "Shout('Hello World')");
        });

        Sharpfy.Run("Repeat message multiple times", () =>
        {
            var result = HelloWorld.Repeat("ha", 3);

            Sharpfy.AssertEq(result, "ha ha ha", "Repeat('ha', 3)");
        });

        Sharpfy.Run("Repeat once returns original", () =>
        {
            var result = HelloWorld.Repeat("hello", 1);

            Sharpfy.AssertEq(result, "hello", "Repeat('hello', 1)");
        });

        Sharpfy.Run("Repeat zero times returns empty", () =>
        {
            var result = HelloWorld.Repeat("hello", 0);

            Sharpfy.AssertEq(result, "", "Repeat('hello', 0)");
        });

        Sharpfy.Report();
    }
}
