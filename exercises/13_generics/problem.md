# 13 — Generics

## Concept

Generics let you write type-safe code that works with any data type, avoiding duplication and boxing. Type parameters are resolved at compile time, so you get full IntelliSense and error checking. Constraints like `where T : IComparable<T>` restrict type parameters to types that support specific operations.

## Tasks

1. Generic class `Pair<T>` with read-only properties `First` and `Second`, set via constructor.
2. Method `Pair<T>.Contains(T item)` — Return `true` if `First` or `Second` equals `item`.
3. Static method `Swap<T>(ref T a, ref T b)` — Exchange the values of two variables in place.
4. Generic class `MinStack<T> where T : IComparable<T>` — A stack that tracks its minimum element.
5. `MinStack<T>.Push(T item)` — Push an item onto the stack.
6. `MinStack<T>.Pop()` — Remove and return the top item. Throw `InvalidOperationException` if empty.
7. `MinStack<T>.Min()` — Return the current minimum in O(1). Throw `InvalidOperationException` if empty.
8. Static method `Filter<T>(T[] arr, Func<T, bool> predicate)` — Return a new array containing only elements that satisfy the predicate.

## Key Ideas

- `<T>` declares a type parameter; the caller supplies the concrete type
- `where T : IComparable<T>` constrains `T` to types that can be compared
- `ref` parameters allow methods to modify the caller's variables
- `Func<T, bool>` is a delegate representing a function that takes `T` and returns `bool`
- MinStack uses a second internal stack to track minimums in O(1) time

## Hints

- `Pair<T>.Contains` can use `EqualityComparer<T>.Default.Equals` or `object.Equals`.
- `Swap` just needs a temp variable and three assignments.
- `MinStack` maintains a parallel stack of minimums: push the new min when it's <= current min, pop from the min stack when the popped value equals the current min.
- `Filter` can use a `List<T>` internally and call `.ToArray()` at the end.

## References

- [Generics](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics)
- [Generic constraints](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters)
- [Func delegate](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)
