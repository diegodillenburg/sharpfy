# 02 — Variables

## Concept

C# is statically typed — every variable has a type known at compile time. Value types (`int`,
`bool`, `struct`) live on the stack; reference types live on the heap. The `ref` keyword lets
you pass variables by reference, allowing a method to modify the caller's variable directly.

## Tasks

1. `Add(int a, int b)` — return the sum of two integers.
2. `Swap(ref int a, ref int b)` — swap two integers in place using `ref` parameters.
3. `IsPositive(int n)` — return `true` if `n` is greater than zero, `false` otherwise.
4. Define a `Circle` struct with a `double Radius` property and an `Area()` method that returns `Math.PI * Radius * Radius`.

## Key Ideas

- `int`, `double`, `bool` are value types — copied on assignment.
- `ref` passes a variable by reference; the callee can change the caller's value.
- Structs are value types — no heap allocation, no inheritance.
- `Math.PI` is a built-in constant for pi.

## Hints

- `Swap` needs a temporary variable: store one value, overwrite it, then assign the temp.
- `IsPositive` is a single comparison — consider expression-bodied syntax.
- The `Circle` struct needs a constructor or property initializer to set `Radius`.

## References

- [Types in C#](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/)
- [ref keyword](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/ref)
- [Structs](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/struct)
- [Math.PI](https://learn.microsoft.com/en-us/dotnet/api/system.math.pi)
