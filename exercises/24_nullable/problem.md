# 24 — Nullable Types

## Concept

C# distinguishes between nullable value types (`int?`) and nullable reference types (`string?`). Nullable value types wrap a value type in a struct that can hold `null`. Nullable reference types are a compile-time safety feature that warns about potential null dereferences. The null-conditional (`?.`), null-coalescing (`??`), and null-forgiving (`!`) operators make null handling concise and safe.

## Tasks

1. Static method `NullableOps.FirstOrNull(int[] arr)` — Return the first element as `int?`, or `null` if the array is empty.
2. Static method `NullableOps.Coalesce(string? a, string? b, string fallback)` — Return the first non-null value among `a`, `b`, `fallback`.
3. Static method `NullableOps.SafeLength(string? s)` — Return the string's length using `?.` operator, or `0` if `s` is null.
4. Static method `NullableOps.ParseOrNull(string? s)` — Return the parsed `int?` if `s` is a valid integer, otherwise `null`.
5. Class `Config` with a `Dictionary<string, string>` backing store. Constructor takes `params (string key, string value)[]` pairs. Method `GetValue(string key)` returns `string?` (`null` if key not found). Method `GetValueOrDefault(string key, string defaultValue)` returns the value or the default.

## Key Ideas

- `int?` is shorthand for `Nullable<int>`, a value type that can be null
- `?.` short-circuits to null if the receiver is null
- `??` returns the left operand if non-null, otherwise the right
- `string?` is a nullable reference type annotation (compile-time only)
- `TryParse` paired with nullable types avoids exceptions for invalid input

## Hints

- `FirstOrNull`: check `arr.Length == 0`, return `null` or `arr[0]`.
- `Coalesce`: `return a ?? b ?? fallback;`
- `SafeLength`: `return s?.Length ?? 0;`
- `ParseOrNull`: use `int.TryParse(s, out var result)` and return `result` or `null`.
- `Config.GetValue`: use `Dictionary.TryGetValue`.

## References

- [Nullable value types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/nullable-value-types)
- [Nullable reference types](https://learn.microsoft.com/en-us/dotnet/csharp/nullable-references)
- [Null operators](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/member-access-operators#null-conditional-operators--and-)
