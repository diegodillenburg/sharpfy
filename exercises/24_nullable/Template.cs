using System;
using System.Collections.Generic;

public static class NullableOps
{
    // TODO: Return the first element as int?, or null if the array is empty.
    public static int? FirstOrNull(int[] arr)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the first non-null value among a, b, fallback.
    public static string Coalesce(string? a, string? b, string fallback)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the string's length using ?. operator, or 0 if null.
    public static int SafeLength(string? s)
    {
        throw new NotImplementedException();
    }

    // TODO: Return parsed int? if valid integer, otherwise null.
    public static int? ParseOrNull(string? s)
    {
        throw new NotImplementedException();
    }
}

public class Config
{
    private readonly Dictionary<string, string> _store = new();

    public Config(params (string key, string value)[] pairs)
    {
        foreach (var (key, value) in pairs)
            _store[key] = value;
    }

    // TODO: Return the value for key, or null if not found.
    public string? GetValue(string key)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the value for key, or defaultValue if not found.
    public string GetValueOrDefault(string key, string defaultValue)
    {
        throw new NotImplementedException();
    }
}
