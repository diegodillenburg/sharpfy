# 11 — Abstract Classes

## Concept

Abstract classes combine the contract-enforcing power of interfaces with the ability to hold state and provide concrete methods. They serve as partial implementations: defining what derived classes must do (abstract members) while also doing shared work themselves (concrete members). The decorator pattern layers behavior on top of existing objects through composition.

## Tasks

1. Enum `LogLevel` with values `Info`, `Warning`, `Error`.
2. Abstract class `Logger` with abstract method `void Write(string message)`.
3. Concrete method `void Log(LogLevel level, string message)` on `Logger` that calls `Write` with the formatted string `"[{level}] {message}"`.
4. Class `ConsoleLogger` extending `Logger`. Override `Write` to append the message to a `List<string> Messages` property (for testability).
5. Class `FilteredLogger` extending `Logger`. Constructor `FilteredLogger(LogLevel minLevel, Logger inner)`. Override `Write` to append to its own `Messages` list. Override `Log` to only call `base.Log` if the level is >= `minLevel`.

## Key Ideas

- Abstract classes can hold fields, properties, and concrete methods
- Abstract methods define a contract like interfaces but within a class hierarchy
- The Template Method pattern: a concrete method calls abstract methods that subclasses define
- Decorator pattern: wrapping an object to extend behavior without modifying it
- Enum comparison works with `>=` because enums are backed by integers

## Hints

- `ConsoleLogger.Write` just does `Messages.Add(message)`.
- `FilteredLogger` stores a `minLevel` and an `inner` logger. Its `Log` checks the level before delegating.
- Enum values are compared by their underlying int: `Info=0 < Warning=1 < Error=2`.
- `FilteredLogger.Write` should also store to its own `Messages` list so tests can inspect what passed the filter.

## References

- [Abstract classes](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members)
- [Enums](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum)
- [Template Method pattern](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/template-method)
