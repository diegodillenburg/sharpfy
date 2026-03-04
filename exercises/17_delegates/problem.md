# 17 — Delegates

## Concept

Delegates are type-safe function pointers. They define a method signature that other methods can match, letting you pass behavior as data. `Func<>` and `Action<>` are built-in generic delegates that cover most cases. Delegates enable callbacks, strategy patterns, and are the foundation for events and LINQ.

## Tasks

1. Define a delegate `MathOp(int a, int b)` that returns `int`.
2. Static class `DelegateOps` with method `Apply(MathOp op, int a, int b)` — calls the delegate and returns its result.
3. Static method `DelegateOps.CreateMultiplier(int factor)` — returns a `Func<int, int>` that multiplies its argument by `factor`.
4. Static method `DelegateOps.Chain(params Action<string>[] actions)` — returns a single `Action<string>` that invokes all given actions in order.
5. Static method `DelegateOps.TransformAll(int[] arr, Func<int, int> transform)` — returns a new `int[]` with `transform` applied to each element.

## Key Ideas

- Custom delegates define a named signature: `delegate int MathOp(int a, int b)`
- `Func<T, TResult>` is a built-in delegate for functions that return a value
- `Action<T>` is a built-in delegate for functions that return void
- `params` allows a variable number of arguments
- Delegates can be combined to run multiple callbacks in sequence

## Hints

- `Apply`: just call `op(a, b)` and return the result.
- `CreateMultiplier`: return a lambda `x => x * factor`. The closure captures `factor`.
- `Chain`: iterate through the actions array and call each one with the argument.
- `TransformAll`: create a new array, loop through the input, apply the transform to each element.

## References

- [Delegates](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/delegates/)
- [Func delegate](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)
- [Action delegate](https://learn.microsoft.com/en-us/dotnet/api/system.action-1)
