# 08 — Structs

## Concept

Structs are value types that live on the stack (when local) and are copied on assignment. They suit small, immutable data like coordinates and colors. Unlike classes, structs cannot inherit from other structs and are passed by value by default. Operator overloading lets structs behave like built-in types.

## Tasks

1. Struct `Vector2` with `float X` and `float Y` properties (read-only).
2. Constructor `Vector2(float x, float y)`.
3. `Magnitude()` — Return the length of the vector: `sqrt(X*X + Y*Y)`.
4. Static method `Add(Vector2 a, Vector2 b)` — Return a new `Vector2` with summed components.
5. Static method `Distance(Vector2 a, Vector2 b)` — Return the Euclidean distance between two vectors.
6. Static method `Dot(Vector2 a, Vector2 b)` — Return the dot product: `a.X*b.X + a.Y*b.Y`.
7. Operator `+` — Add two vectors (delegates to `Add`).
8. Operator `==` and `!=` — Compare two vectors by component equality.

## Key Ideas

- Structs are value types: assignment copies data, not a reference
- `readonly struct` prevents mutation of fields after construction
- Operator overloading (`operator +`, `operator ==`) lets custom types use built-in syntax
- When overriding `==`, also override `!=`, `Equals`, and `GetHashCode`
- `MathF.Sqrt` for single-precision square root

## Hints

- Mark the struct `readonly` and both properties `{ get; }` for immutability.
- `Magnitude` uses `MathF.Sqrt(X * X + Y * Y)`.
- `Distance` is the magnitude of the difference: `(a - b).Magnitude()` or compute inline.
- For `==`, compare `X` and `Y` individually. Use a small epsilon for float comparison if you want robustness, but exact equality is fine for these tests.
- Override `Equals(object?)` and `GetHashCode()` to satisfy the compiler when overloading `==`.

## References

- [Struct types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/struct)
- [Operator overloading](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/operator-overloading)
- [Value types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-types)
