# 04 — Arrays

## Concept

Arrays are fixed-size, zero-indexed collections of elements of the same type. They are
reference types, but their elements can be value types. C# provides the `Array` class
with static utility methods, and LINQ extends arrays with powerful query operations.

## Tasks

1. `Sum(int[] arr)` — return the sum of all elements.
2. `FindMax(int[] arr)` — return the maximum value in the array. Throw `ArgumentException` if the array is empty.
3. `RemoveDuplicates(int[] arr)` — return a new array with duplicates removed, preserving original order.
4. `Rotate(int[] arr, int positions)` — return a new array rotated left by `positions`. For example, rotating `[1,2,3,4,5]` left by 2 gives `[3,4,5,1,2]`.

## Key Ideas

- `arr.Length` gives the element count.
- Arrays are zero-indexed: first element is `arr[0]`.
- `foreach` iterates without needing an index.
- Modulo (`%`) handles wrap-around for rotation.
- `List<int>` can convert to array with `.ToArray()`.

## Hints

- For `Sum`, accumulate in a loop or use `foreach`.
- For `FindMax`, start with the first element and compare through the rest. Handle empty arrays explicitly.
- For `RemoveDuplicates`, use a `HashSet<int>` to track seen values while preserving insertion order via a `List<int>`.
- For `Rotate`, use modulo to normalize positions, then combine two slices: `arr[positions..]` and `arr[..positions]`.

## References

- [Arrays](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/arrays)
- [Array class](https://learn.microsoft.com/en-us/dotnet/api/system.array)
- [List\<T\>](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1)
- [HashSet\<T\>](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1)
