# 10 — Interfaces

## Concept

Interfaces define a contract that classes must fulfill without providing state. A class can implement multiple interfaces, enabling a form of multiple inheritance for behavior. C# 8+ allows default interface method implementations, giving interfaces optional concrete behavior.

## Tasks

1. Interface `IMovable` with method `void Move(double dx, double dy)` and read-only property `(double X, double Y) Position`.
2. Interface `IResizable` with method `void Resize(double factor)` and read-only property `double Size`.
3. Class `GameEntity` implementing both `IMovable` and `IResizable`. Constructor `GameEntity(double x, double y, double size)`. `Move` adds deltas to position. `Resize` multiplies size by factor (throw `ArgumentException` if factor <= 0).
4. Interface `IDescribable` with a default method `string Describe()` that returns `"No description"`.
5. Update `GameEntity` to also implement `IDescribable`, overriding `Describe()` to return `"Entity at ({X}, {Y}) size={Size}"`.

## Key Ideas

- Interfaces define behavior contracts without implementation (pre-C# 8)
- A class can implement multiple interfaces
- Default interface methods (C# 8+) provide optional fallback behavior
- Interface properties can be read-only, write-only, or read-write
- Value tuples `(double X, double Y)` work as property types
- Program to interfaces, not implementations

## Hints

- Store position as two `double` fields; expose through the tuple property.
- `Resize` should guard against non-positive factors.
- For `IDescribable`, provide a default body in the interface itself.
- `GameEntity.Describe()` can be a regular method — it overrides the default.

## References

- [Interfaces](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces)
- [Default interface methods](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-8.0/default-interface-methods)
- [Value tuples](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)
