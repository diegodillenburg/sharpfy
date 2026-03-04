# 14 — Collections

## Concept

The `System.Collections.Generic` namespace provides type-safe collection classes like `List<T>`, `Dictionary<TKey, TValue>`, and `HashSet<T>`. Each has distinct performance characteristics: lists for ordered access, dictionaries for key-value lookup in O(1), and sets for uniqueness guarantees. Choosing the right collection shapes both correctness and performance.

## Tasks

1. Static method `CollectionOps.WordFrequency(string text)` — Split text on whitespace, return a `Dictionary<string, int>` mapping each word (case-insensitive) to its occurrence count.
2. Static method `CollectionOps.UniqueValues<T>(List<T> items)` — Return a `HashSet<T>` containing only distinct elements from the list.
3. Static method `CollectionOps.MergeAndSort(List<int> a, List<int> b)` — Combine both lists into a single sorted `List<int>`.
4. Static method `CollectionOps.GroupByLength(string[] words)` — Return a `Dictionary<int, List<string>>` grouping words by their length.

## Key Ideas

- `Dictionary<TKey, TValue>` provides O(1) average lookup by key
- `HashSet<T>` enforces uniqueness and provides O(1) `Contains`
- `List<T>.Sort()` sorts in place; `List<T>.AddRange()` appends a collection
- `string.Split()` with default args splits on whitespace
- `StringComparer.OrdinalIgnoreCase` or `.ToLower()` for case-insensitive operations

## Hints

- `WordFrequency`: split with `text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)`, then iterate and use `TryGetValue` or indexer to count.
- `UniqueValues`: the `HashSet<T>` constructor accepts an `IEnumerable<T>`.
- `MergeAndSort`: create a new list, `AddRange` both inputs, then `Sort()`.
- `GroupByLength`: iterate words, check if the key exists with `TryGetValue`, add to the list or create a new one.

## References

- [Collections](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/collections)
- [Dictionary](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2)
- [HashSet](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1)
