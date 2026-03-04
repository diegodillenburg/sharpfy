# 23 — Records

## Concept

Records are reference types designed for immutable data. They provide value-based equality, built-in `ToString`, and non-destructive mutation via `with` expressions. Record structs are the value-type counterpart. Records reduce boilerplate for data-carrying types and work well with pattern matching.

## Tasks

1. Record `Point(double X, double Y)` with an instance method `DistanceTo(Point other)` that returns the Euclidean distance.
2. Record `Person(string Name, int Age)`.
3. Static class `RecordOps` with method `Rename(Person p, string newName)` — Return a new `Person` with the updated name using a `with` expression.
4. Record struct `Color(byte R, byte G, byte B)` with an instance method `ToHex()` that returns a string like `"#FF8800"` (uppercase hex, zero-padded).
5. Static method `RecordOps.AreEqual(Person a, Person b)` — Return `true` if `a` and `b` are equal by value (demonstrating built-in value equality).

## Key Ideas

- `record class` (default) is a reference type with value semantics for equality
- `record struct` is a value type with the same record features
- Positional records auto-generate a deconstructor
- `with` expressions create a shallow copy with modified properties
- Records override `Equals`, `GetHashCode`, `==`, and `ToString` automatically

## Hints

- `DistanceTo`: use `Math.Sqrt(dx*dx + dy*dy)`.
- `Rename`: `return p with { Name = newName };`
- `ToHex`: use `$"#{R:X2}{G:X2}{B:X2}"` for uppercase, zero-padded hex.
- `AreEqual`: just use `a == b` — records compare by value.

## References

- [Records](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)
- [With expressions](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/with-expression)
