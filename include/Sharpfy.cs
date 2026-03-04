/*
 * Sharpfy.cs — minimal test framework
 *
 * No dependencies. Static methods that print pass/fail and count results.
 * Read this file. Understanding it is exercise zero.
 */

using System;

public static class Sharpfy
{
    private static int _pass = 0;
    private static int _fail = 0;
    private static int _total = 0;

    public static void Assert(bool condition, string msg)
    {
        _total++;
        if (condition)
        {
            _pass++;
            Console.WriteLine($"  \x1b[32m✓\x1b[0m {msg}");
        }
        else
        {
            _fail++;
            Console.WriteLine($"  \x1b[31m✗\x1b[0m {msg}");
        }
    }

    public static void AssertEq<T>(T a, T b, string msg)
    {
        _total++;
        bool eq = (a == null && b == null) || (a != null && a.Equals(b));
        if (eq)
        {
            _pass++;
            Console.WriteLine($"  \x1b[32m✓\x1b[0m {msg}");
        }
        else
        {
            _fail++;
            Console.WriteLine($"  \x1b[31m✗\x1b[0m {msg} (got {a}, expected {b})");
        }
    }

    public static void AssertNeq<T>(T a, T b, string msg)
    {
        _total++;
        bool eq = (a == null && b == null) || (a != null && a.Equals(b));
        if (!eq)
        {
            _pass++;
            Console.WriteLine($"  \x1b[32m✓\x1b[0m {msg}");
        }
        else
        {
            _fail++;
            Console.WriteLine($"  \x1b[31m✗\x1b[0m {msg} (values should differ, both are {a})");
        }
    }

    public static void AssertNull(object? obj, string msg)
        => Assert(obj == null, msg);

    public static void AssertNotNull(object? obj, string msg)
        => Assert(obj != null, msg);

    public static void AssertTrue(bool val, string msg)
        => Assert(val, msg);

    public static void AssertFalse(bool val, string msg)
        => Assert(!val, msg);

    public static void AssertThrows<T>(Action action, string msg) where T : Exception
    {
        _total++;
        try
        {
            action();
            _fail++;
            Console.WriteLine($"  \x1b[31m✗\x1b[0m {msg} (no exception thrown)");
        }
        catch (T)
        {
            _pass++;
            Console.WriteLine($"  \x1b[32m✓\x1b[0m {msg}");
        }
        catch (Exception ex)
        {
            _fail++;
            Console.WriteLine($"  \x1b[31m✗\x1b[0m {msg} (got {ex.GetType().Name}, expected {typeof(T).Name})");
        }
    }

    public static void Run(string name, Action test)
    {
        Console.WriteLine($"\n{name}:");
        try
        {
            test();
        }
        catch (Exception ex)
        {
            _total++;
            _fail++;
            Console.WriteLine($"  \x1b[31m✗\x1b[0m {ex.GetType().Name}: {ex.Message}");
        }
    }

    public static void Report()
    {
        Console.WriteLine("\n─────────────────────────────");
        var color = _fail == 0 ? "\x1b[32m" : "\x1b[31m";
        Console.WriteLine($"{color}{_pass}/{_total} passed\x1b[0m");
        Environment.Exit(_fail > 0 ? 1 : 0);
    }
}
