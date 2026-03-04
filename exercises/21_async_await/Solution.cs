using System;
using System.Threading.Tasks;

public static class AsyncOps
{
    // TODO: Return a Task<T> that completes after ms milliseconds with the given value.
    public static async Task<T> DelayedValue<T>(T value, int ms)
    {
        throw new NotImplementedException();
    }

    // TODO: Invoke every fetcher, await all via Task.WhenAll, return results as string[].
    public static async Task<string[]> FetchAll(params Func<Task<string>>[] fetchers)
    {
        throw new NotImplementedException();
    }

    // TODO: Call operation(). If it throws, retry up to maxRetries times. On final failure, let the exception propagate.
    public static async Task<T> RetryAsync<T>(Func<Task<T>> operation, int maxRetries)
    {
        throw new NotImplementedException();
    }

    // TODO: If task completes within ms milliseconds, return its result. Otherwise throw TimeoutException.
    public static async Task<T> TimeoutAfter<T>(Task<T> task, int ms)
    {
        throw new NotImplementedException();
    }
}
