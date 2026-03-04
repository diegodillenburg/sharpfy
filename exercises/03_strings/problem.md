# 03 — Strings

## Concept

Strings in C# are immutable sequences of characters. The `System.String` class provides
rich methods for searching, splitting, and transforming text. When you need to build strings
incrementally, `StringBuilder` avoids the cost of repeated allocations.

## Tasks

1. `Reverse(string s)` — return the string reversed.
2. `CountVowels(string s)` — return the count of vowels (a, e, i, o, u — case-insensitive).
3. `ToCamelCase(string s)` — convert a snake_case string like `"hello_world"` to camelCase `"helloWorld"`.
4. `Truncate(string s, int maxLen)` — if the string length exceeds `maxLen`, truncate it and append `"..."` so the total length equals `maxLen`. Return the original string if it fits.

## Key Ideas

- Strings are immutable — every operation returns a new string.
- `char[]` can be reversed with `Array.Reverse`, then converted back.
- `string.Split('_')` breaks a string on a delimiter.
- `char.ToLower()` normalizes case for comparisons.
- Truncation must account for the 3 characters of `"..."`.

## Hints

- For `Reverse`, convert to a char array, reverse it, and create a new string.
- For `CountVowels`, iterate over each character and check membership in a vowel set.
- For `ToCamelCase`, split on `_`, keep the first segment lowercase, capitalize the first letter of each subsequent segment.
- For `Truncate`, `maxLen` must be at least 3 if you need to add `"..."`. If the string already fits, return it unchanged.

## References

- [Strings in C#](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/strings/)
- [String.Split](https://learn.microsoft.com/en-us/dotnet/api/system.string.split)
- [Array.Reverse](https://learn.microsoft.com/en-us/dotnet/api/system.array.reverse)
- [StringBuilder](https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder)
