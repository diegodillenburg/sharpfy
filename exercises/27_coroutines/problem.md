# 27 — Coroutines

## Concept

Unity's coroutine system lets you write sequential logic that spans multiple frames. Under the hood, coroutines are `IEnumerator` methods that `yield return` instructions telling the runner how long to wait before resuming. This exercise builds a pure C# coroutine runner that advances coroutines based on elapsed time, using the same `IEnumerator` mechanic Unity uses internally.

## Tasks

1. Class `WaitForSeconds` with a read-only `float Seconds` property, set via constructor.
2. Class `CoroutineRunner` — method `StartCoroutine(IEnumerator routine)` adds a coroutine. Method `Update(float deltaTime)` advances all running coroutines: if current yield is `WaitForSeconds`, accumulate time and resume when elapsed. Property `int Count` returns the number of active coroutines.
3. Static method `Coroutines.Countdown(int from, Action<int> onTick)` — returns `IEnumerator` that calls `onTick` with values from `from` down to 0, yielding `new WaitForSeconds(1)` between each tick.
4. Static method `Coroutines.Sequence(params IEnumerator[] routines)` — returns `IEnumerator` that runs each routine to completion before starting the next.

## Key Ideas

- `IEnumerator.MoveNext()` resumes execution until the next `yield return`
- `IEnumerator.Current` holds the yielded value (the wait instruction)
- The runner checks the yielded type to decide how long to pause
- Coroutines finish when `MoveNext()` returns `false`
- `Sequence` is a coroutine that yields from other coroutines (nested iteration)

## Hints

- Track each coroutine's state: the `IEnumerator`, remaining wait time.
- `Update`: for each coroutine, subtract deltaTime from wait time. When <= 0, call `MoveNext()`. If `Current` is `WaitForSeconds`, set new wait time.
- Remove coroutines when `MoveNext()` returns false.
- `Countdown`: `for (int i = from; i >= 0; i--) { onTick(i); yield return new WaitForSeconds(1); }` — but don't yield after the last tick.
- `Sequence`: `foreach (var r in routines) { while (r.MoveNext()) yield return r.Current; }`

## References

- [Unity Coroutines](https://docs.unity3d.com/Manual/Coroutines.html)
- [IEnumerator interface](https://learn.microsoft.com/en-us/dotnet/api/system.collections.ienumerator)
