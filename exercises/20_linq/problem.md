# 20 — LINQ

## Concept

Language Integrated Query (LINQ) provides a declarative way to query and transform collections. Instead of writing loops, you chain methods like `Where`, `Select`, `OrderBy`, and `GroupBy`. LINQ works on any `IEnumerable<T>` and produces lazy sequences by default. It replaces dozens of lines of imperative code with concise, readable pipelines.

## Tasks

1. Static class `LinqOps` with method `TopStudents(List<(string Name, int Score)> students, int n)` — returns a `List<string>` of the top `n` student names, ordered by score descending.
2. Static method `LinqOps.WordLengths(string sentence)` — splits the sentence by spaces and returns a `Dictionary<string, int>` mapping each word to its length.
3. Static method `LinqOps.FlattenAndSort(int[][] jagged)` — flattens a jagged array into a single sorted `int[]` in ascending order.
4. Static method `LinqOps.GroupByFirstLetter(string[] words)` — returns a `Dictionary<char, string[]>` grouping words by their first character (lowercased).

## Key Ideas

- `Where` filters, `Select` transforms, `OrderBy`/`OrderByDescending` sorts
- `SelectMany` flattens nested collections into one sequence
- `GroupBy` partitions elements by a key
- `Take(n)` limits results to the first n elements
- `ToDictionary` and `ToArray` materialize lazy sequences into concrete collections
- LINQ methods chain fluently: `.Where(...).OrderBy(...).Select(...).ToList()`

## Hints

- `TopStudents`: `OrderByDescending(s => s.Score).Take(n).Select(s => s.Name).ToList()`.
- `WordLengths`: `sentence.Split(' ')` then `ToDictionary(w => w, w => w.Length)`.
- `FlattenAndSort`: `jagged.SelectMany(a => a).OrderBy(x => x).ToArray()`.
- `GroupByFirstLetter`: `GroupBy(w => char.ToLower(w[0]))`, then `ToDictionary(g => g.Key, g => g.ToArray())`.

## References

- [LINQ overview](https://learn.microsoft.com/en-us/dotnet/csharp/linq/)
- [Enumerable methods](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable)
- [GroupBy](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.groupby)
