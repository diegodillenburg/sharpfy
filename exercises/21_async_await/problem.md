# 21 — Async / Await

## Concept

Asynchronous programming lets you run long-running operations without blocking the calling thread. C# uses `async` and `await` keywords to write asynchronous code that reads like synchronous code. `Task<T>` represents a future value. `Task.WhenAll` runs multiple tasks concurrently. `Task.Delay` simulates I/O-bound work. Exception handling in async code works with standard `try`/`catch`, and `Task.WhenAny` enables timeout patterns.

## Tasks

1. Static method `AsyncOps.DelayedValue<T>(T value, int ms)` — Return a `Task<T>` that completes after `ms` milliseconds with the given `value`. Use `Task.Delay`.
2. Static method `AsyncOps.FetchAll(params Func<Task<string>>[] fetchers)` — Invoke every fetcher, await all tasks via `Task.WhenAll`, and return the results as `string[]`.
3. Static method `AsyncOps.RetryAsync<T>(Func<Task<T>> operation, int maxRetries)` — Call `operation()` and return its result. If it throws, retry up to `maxRetries` times. If all retries are exhausted, let the last exception propagate.
4. Static method `AsyncOps.TimeoutAfter<T>(Task<T> task, int ms)` — If `task` completes within `ms` milliseconds, return its result. Otherwise throw `TimeoutException`.

## Key Ideas

- `async` methods return `Task` or `Task<T>` and use `await` to yield control
- `Task.Delay` is the async equivalent of `Thread.Sleep`
- `Task.WhenAll` runs multiple tasks concurrently and waits for all to finish
- `Task.WhenAny` returns the first task to complete, useful for timeouts
- Exceptions inside async methods are captured in the `Task` and re-thrown on `await`

## Hints

- `DelayedValue`: `await Task.Delay(ms)` then return the value.
- `FetchAll`: call each fetcher to get a `Task<string>`, collect into an array, pass to `Task.WhenAll`.
- `RetryAsync`: loop up to `maxRetries + 1` total attempts, catch exceptions. On the last failure, rethrow.
- `TimeoutAfter`: use `Task.WhenAny(task, Task.Delay(ms))`. If the delay wins, throw `TimeoutException`. Otherwise return `await task`.

## References

- [Asynchronous programming](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)
- [Task.WhenAll](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.whenall)
- [Task.WhenAny](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.whenany)
