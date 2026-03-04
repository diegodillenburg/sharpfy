# 09 — Inheritance

## Concept

Inheritance lets a class derive from another, reusing and extending its behavior. Abstract methods force derived classes to provide an implementation, while virtual methods offer a default that subclasses can override. Sealed classes prevent further derivation.

## Tasks

1. Abstract class `Shape` with an abstract method `double Area()`.
2. Virtual method `string Describe()` on `Shape` that returns `"Shape: {type}"` where `{type}` is the concrete class name (use `GetType().Name`).
3. Class `Circle` deriving from `Shape` with constructor `Circle(double radius)`. Override `Area()` to return `Math.PI * radius * radius`. Override `Describe()` to return `"Circle: radius={radius}"`.
4. Class `Rectangle` deriving from `Shape` with constructor `Rectangle(double width, double height)`. Override `Area()` to return `width * height`. Override `Describe()` to return `"Rectangle: {width}x{height}"`.
5. Class `Square` deriving from `Rectangle` with constructor `Square(double side)` that passes `side` for both width and height.
6. Sealed class `FinalShape` deriving from `Shape`. Override `Area()` to return `0`. Cannot be inherited.

## Key Ideas

- `abstract` classes cannot be instantiated directly
- `abstract` methods have no body; derived classes must override them
- `virtual` methods have a default implementation that can be overridden
- `override` replaces the base implementation in derived classes
- `base(...)` calls the parent constructor
- `sealed` prevents a class from being used as a base class
- A class can only inherit from one base class (single inheritance)

## Hints

- Store `radius`, `width`, and `height` as private readonly fields exposed through read-only properties.
- `Square` constructor calls `base(side, side)` — no additional fields needed.
- `Describe()` in Shape can use `GetType().Name` for the default message.
- `FinalShape` just needs to satisfy the abstract contract with a minimal implementation.

## References

- [Inheritance](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/inheritance)
- [Abstract and sealed classes](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members)
- [Virtual methods](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/virtual)
