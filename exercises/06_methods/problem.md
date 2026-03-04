# 06 — Methods

## Concept

Methods encapsulate reusable logic. C# methods support default parameters, `out` parameters for multiple return values, `params` for variable-length argument lists, and expression-bodied syntax for concise one-liners. Understanding parameter passing modes is key to writing clean APIs.

## Tasks

1. `Clamp(int value, int min, int max)` — Return `value` constrained to the range `[min, max]`. Throw `ArgumentException` if `min > max`.
2. `TryParse(string s, out int result)` — Return `true` and set `result` if `s` is a valid integer; return `false` and set `result` to `0` otherwise. Do not use `int.TryParse`.
3. `Sum(params int[] numbers)` — Return the sum of all arguments. Return `0` for an empty array.
4. `Power(double baseValue, int exponent = 2)` — Return `baseValue` raised to `exponent`. Use iteration, not `Math.Pow`.

## Key Ideas

- `out` parameters let a method return multiple values
- `params` keyword accepts a variable number of arguments as an array
- Default parameter values make arguments optional
- Expression-bodied members (`=>`) for single-expression methods
- Parameter validation with guard clauses

## Hints

- Clamp: The logic is `Math.Max(min, Math.Min(max, value))`, but implement it with `if` statements.
- TryParse: Walk each character. Handle an optional leading `'-'`. Multiply accumulator by 10 and add each digit. Watch for empty or null strings.
- Sum: A `foreach` loop over the `params` array is all you need.
- Power: Loop `exponent` times, multiplying an accumulator. Handle `exponent = 0` (returns 1) and negative exponents.

## References

- [Methods](https://learn.microsoft.com/en-us/dotnet/csharp/methods)
- [out parameter modifier](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/out-parameter-modifier)
- [params keyword](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/params)
