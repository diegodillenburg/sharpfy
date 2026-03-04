using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("first_or_null_with_elements", () =>
        {
            Sharpfy.AssertEq(NullableOps.FirstOrNull(new[] { 10, 20, 30 }), (int?)10, "returns first element");
            Sharpfy.AssertEq(NullableOps.FirstOrNull(new[] { 42 }), (int?)42, "returns single element");
        });

        Sharpfy.Run("first_or_null_empty", () =>
        {
            Sharpfy.AssertNull(NullableOps.FirstOrNull(Array.Empty<int>()), "returns null for empty array");
        });

        Sharpfy.Run("coalesce_first_non_null", () =>
        {
            Sharpfy.AssertEq(NullableOps.Coalesce("a", "b", "c"), "a", "returns first when non-null");
            Sharpfy.AssertEq(NullableOps.Coalesce(null, "b", "c"), "b", "returns second when first is null");
            Sharpfy.AssertEq(NullableOps.Coalesce(null, null, "c"), "c", "returns fallback when both null");
        });

        Sharpfy.Run("safe_length", () =>
        {
            Sharpfy.AssertEq(NullableOps.SafeLength("hello"), 5, "length of hello is 5");
            Sharpfy.AssertEq(NullableOps.SafeLength(""), 0, "length of empty string is 0");
            Sharpfy.AssertEq(NullableOps.SafeLength(null), 0, "length of null is 0");
        });

        Sharpfy.Run("parse_or_null_valid", () =>
        {
            Sharpfy.AssertEq(NullableOps.ParseOrNull("42"), (int?)42, "parses 42");
            Sharpfy.AssertEq(NullableOps.ParseOrNull("-7"), (int?)-7, "parses -7");
            Sharpfy.AssertEq(NullableOps.ParseOrNull("0"), (int?)0, "parses 0");
        });

        Sharpfy.Run("parse_or_null_invalid", () =>
        {
            Sharpfy.AssertNull(NullableOps.ParseOrNull("abc"), "returns null for abc");
            Sharpfy.AssertNull(NullableOps.ParseOrNull(""), "returns null for empty string");
            Sharpfy.AssertNull(NullableOps.ParseOrNull(null), "returns null for null");
        });

        Sharpfy.Run("config_get_value", () =>
        {
            var config = new Config(("host", "localhost"), ("port", "8080"));

            Sharpfy.AssertEq(config.GetValue("host"), "localhost", "returns host value");
            Sharpfy.AssertNull(config.GetValue("missing"), "returns null for missing key");
        });

        Sharpfy.Run("config_get_value_or_default", () =>
        {
            var config = new Config(("host", "localhost"));

            Sharpfy.AssertEq(config.GetValueOrDefault("host", "0.0.0.0"), "localhost", "returns existing value");
            Sharpfy.AssertEq(config.GetValueOrDefault("port", "3000"), "3000", "returns default for missing key");
        });

        Sharpfy.Report();
    }
}
