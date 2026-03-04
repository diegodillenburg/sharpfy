# 01 — Hello World

## Concept

Every C# program starts with a `Main` method. String interpolation (`$"..."`) lets you embed
expressions inside strings. Basic string methods like `ToUpper()` and `string.Join()` handle
common text operations without external libraries.

## Tasks

1. `Greet(string name)` — return `"Hello, {name}!"` using string interpolation.
2. `Shout(string msg)` — return the message converted to uppercase.
3. `Repeat(string msg, int n)` — return the message repeated `n` times, separated by spaces.

## Key Ideas

- `$"text {expression}"` is string interpolation — cleaner than concatenation.
- `string.ToUpper()` returns a new string; strings are immutable in C#.
- `string.Join(separator, collection)` combines elements with a delimiter.
- Methods can be expression-bodied: `int Double(int x) => x * 2;`

## Hints

- For `Greet`, use `$"Hello, {name}!"` directly.
- For `Shout`, look at `string.ToUpper()`.
- For `Repeat`, consider creating an array of `n` copies and joining them, or use `string.Join` with `Enumerable.Repeat`.

## References

- [A tour of C#](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/)
- [String interpolation](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated)
- [String.ToUpper](https://learn.microsoft.com/en-us/dotnet/api/system.string.toupper)
- [String.Join](https://learn.microsoft.com/en-us/dotnet/api/system.string.join)
