# 19 — Lambdas

## Concept

Lambda expressions are anonymous functions defined inline. They capture variables from their enclosing scope (closures), enabling powerful functional patterns. Lambdas are the primary way to pass behavior to LINQ methods, event handlers, and higher-order functions. Combined with `Func<>` and `Action<>`, they make C# a hybrid OOP/functional language.

## Tasks

1. Static class `LambdaOps` with method `CountWhere<T>(T[] items, Func<T, bool> predicate)` — returns the count of elements matching the predicate.
2. Static method `LambdaOps.ApplyTwice(Func<int, int> f, int value)` — applies `f` to `value`, then applies `f` again to the result.
3. Static method `LambdaOps.Compose<T>(Func<T, T> f, Func<T, T> g)` — returns a new `Func<T, T>` that computes `f(g(x))`.
4. Static method `LambdaOps.MakeCounter()` — returns a `Func<int>` that returns 1 on first call, 2 on second, etc. Each call to `MakeCounter` produces an independent counter (closure over a local variable).

## Key Ideas

- Lambda syntax: `(parameters) => expression` or `(parameters) => { statements; }`
- Closures capture variables by reference, not by value
- `Func<T, TResult>` represents a function taking T and returning TResult
- Function composition creates pipelines: `f(g(x))`
- Each closure gets its own captured variable instance when the variable is local

## Hints

- `CountWhere`: loop through items, increment a counter when `predicate(item)` is true.
- `ApplyTwice`: `return f(f(value))`.
- `Compose`: return `x => f(g(x))`.
- `MakeCounter`: declare `int count = 0` inside the method, return `() => ++count`.

## References

- [Lambda expressions](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions)
- [Closures in C#](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/local-functions#local-functions-and-lambdas)
- [Func delegate](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)
