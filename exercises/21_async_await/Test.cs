using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Sharpfy.Run("delayed_value_returns_after_delay", () =>
        {
            var sw = Stopwatch.StartNew();
            var result = AsyncOps.DelayedValue(42, 100).GetAwaiter().GetResult();
            sw.Stop();

            Sharpfy.AssertEq(result, 42, "returns the value");
            Sharpfy.AssertTrue(sw.ElapsedMilliseconds >= 80, "waited at least ~100ms");
        });

        Sharpfy.Run("delayed_value_with_string", () =>
        {
            var result = AsyncOps.DelayedValue("hello", 50).GetAwaiter().GetResult();

            Sharpfy.AssertEq(result, "hello", "returns string value");
        });

        Sharpfy.Run("fetch_all_runs_all_fetchers", () =>
        {
            var results = AsyncOps.FetchAll(
                async () => { await Task.Delay(10); return "a"; },
                async () => { await Task.Delay(10); return "b"; },
                async () => { await Task.Delay(10); return "c"; }
            ).GetAwaiter().GetResult();

            Sharpfy.AssertEq(results.Length, 3, "returns 3 results");
            Sharpfy.AssertEq(results[0], "a", "first result is a");
            Sharpfy.AssertEq(results[1], "b", "second result is b");
            Sharpfy.AssertEq(results[2], "c", "third result is c");
        });

        Sharpfy.Run("fetch_all_empty", () =>
        {
            var results = AsyncOps.FetchAll().GetAwaiter().GetResult();

            Sharpfy.AssertEq(results.Length, 0, "returns empty array");
        });

        Sharpfy.Run("retry_succeeds_on_first_try", () =>
        {
            var result = AsyncOps.RetryAsync(
                () => Task.FromResult(99), maxRetries: 3
            ).GetAwaiter().GetResult();

            Sharpfy.AssertEq(result, 99, "returns 99 without retries");
        });

        Sharpfy.Run("retry_succeeds_after_failures", () =>
        {
            int attempts = 0;
            var result = AsyncOps.RetryAsync(async () =>
            {
                attempts++;
                if (attempts < 3) throw new InvalidOperationException("fail");
                return attempts;
            }, maxRetries: 3).GetAwaiter().GetResult();

            Sharpfy.AssertEq(result, 3, "succeeds on third attempt");
        });

        Sharpfy.Run("retry_exhausted_throws", () =>
        {
            Sharpfy.AssertThrows<InvalidOperationException>(() =>
            {
                AsyncOps.RetryAsync<int>(
                    () => throw new InvalidOperationException("always fails"),
                    maxRetries: 2
                ).GetAwaiter().GetResult();
            }, "throws after exhausting retries");
        });

        Sharpfy.Run("timeout_completes_in_time", () =>
        {
            var task = AsyncOps.DelayedValue(10, 50);
            var result = AsyncOps.TimeoutAfter(task, 500).GetAwaiter().GetResult();

            Sharpfy.AssertEq(result, 10, "returns value when task completes in time");
        });

        Sharpfy.Run("timeout_throws_when_exceeded", () =>
        {
            Sharpfy.AssertThrows<TimeoutException>(() =>
            {
                var task = AsyncOps.DelayedValue(10, 5000);
                AsyncOps.TimeoutAfter(task, 50).GetAwaiter().GetResult();
            }, "throws TimeoutException when task takes too long");
        });

        Sharpfy.Report();
    }
}
