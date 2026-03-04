# 12 — Polymorphism

## Concept

Polymorphism lets code treat objects of different types uniformly through a common base. A variable typed as the base class can hold any derived instance, and method calls dispatch to the correct override at runtime. Type-testing operators (`is`, `as`) enable safe downcasting when you need the concrete type.

## Tasks

1. Abstract class `Animal` with a read-only `string Name` property set via constructor.
2. Abstract method `string Speak()` returning the animal's sound.
3. Override `ToString()` to return `"{Name} says {Speak()}"`.
4. Derived classes: `Dog` (speaks `"Woof"`), `Cat` (speaks `"Meow"`), `Duck` (speaks `"Quack"`).
5. Static method `string[] MakeThemSpeak(Animal[] animals)` — return an array of `Speak()` results.
6. Static method `string? GetDogName(Animal animal)` — return the dog's name if the animal is a `Dog`, otherwise return `null`. Use the `is` pattern.
7. Static method `int CountByType<T>(Animal[] animals) where T : Animal` — count how many animals match type `T`.

## Key Ideas

- Runtime polymorphism: the actual type determines which override runs
- `override` + `virtual`/`abstract` enables dynamic dispatch
- `ToString()` is virtual on `object` — override it for readable output
- `is` pattern: `if (animal is Dog dog)` tests and casts in one step
- `as` returns `null` on failed cast instead of throwing
- Generic type constraints (`where T : Animal`) enforce type safety

## Hints

- Each animal subclass only needs a constructor calling `base(name)` and a `Speak()` override.
- `MakeThemSpeak` can use LINQ `Select` or a simple loop.
- `GetDogName` uses `is Dog dog` to pattern-match and extract.
- `CountByType<T>` can use `is T` or LINQ `OfType<T>().Count()`.

## References

- [Polymorphism](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/polymorphism)
- [Pattern matching](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/pattern-matching)
- [Type-testing operators](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/type-testing-and-cast)
