# 16 — Exceptions

## Concept

Exceptions signal errors that a method cannot handle locally. C# uses `try`/`catch`/`finally` for structured error handling. Custom exceptions extend `Exception` to carry domain-specific data. The `throw` statement propagates errors up the call stack until a matching `catch` block handles them.

## Tasks

1. Custom exception `InsufficientFundsException` extending `Exception` with `decimal Amount` and `decimal Balance` properties, set via constructor. The message should be `"Insufficient funds: tried to withdraw {amount} but balance is {balance}"`.
2. Static method `SafeParser.ParseInt(string s)` — Parse the string as an int. Throw `FormatException` with the message `"Cannot parse '{s}' as an integer"` if invalid.
3. Static method `SafeParser.ParseIntOrDefault(string s, int defaultValue)` — Parse the string as an int, returning `defaultValue` if parsing fails. Never throws.
4. Static method `SafeParser.Divide(int a, int b)` — Return `a / b`. Throw `DivideByZeroException` with the message `"Cannot divide {a} by zero"` if `b` is zero.
5. Static method `SafeParser.TryExecute(Action action)` — Execute the action and return `(true, null)` on success, or `(false, exceptionMessage)` on any exception.

## Key Ideas

- Custom exceptions carry domain data beyond just a message string
- `int.TryParse` returns `bool` and avoids exceptions for expected failures
- `try`/`catch` catches exceptions by type, most specific first
- Returning tuples `(bool, string?)` is an alternative to exceptions for expected failures
- `finally` runs cleanup code regardless of whether an exception occurred

## Hints

- `InsufficientFundsException`: call `base(message)` in the constructor and set the properties.
- `ParseInt`: use `int.TryParse`; if it fails, throw. Or use `int.Parse` inside try/catch and rethrow with a custom message.
- `ParseIntOrDefault`: wrap `int.TryParse` and return the default on failure.
- `Divide`: check `b == 0` before dividing, throw with the custom message.
- `TryExecute`: wrap `action()` in try/catch, return the tuple from each path.

## References

- [Exceptions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/exceptions/)
- [Creating custom exceptions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/exceptions/creating-and-throwing-exceptions)
- [int.TryParse](https://learn.microsoft.com/en-us/dotnet/api/system.int32.tryparse)
