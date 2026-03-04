using System;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Sharpfy.Run("wait_for_seconds_stores_duration", () =>
        {
            var wait = new WaitForSeconds(2.5f);

            Sharpfy.AssertEq(wait.Seconds, 2.5f, "stores 2.5 seconds");
        });

        Sharpfy.Run("start_coroutine_increments_count", () =>
        {
            var runner = new CoroutineRunner();
            runner.StartCoroutine(SimpleRoutine());
            runner.StartCoroutine(SimpleRoutine());

            Sharpfy.AssertEq(runner.Count, 2, "two coroutines active");
        });

        Sharpfy.Run("coroutine_completes_after_wait", () =>
        {
            var runner = new CoroutineRunner();
            var ticks = new List<int>();
            runner.StartCoroutine(Coroutines.Countdown(2, v => ticks.Add(v)));

            // Initial MoveNext fires first tick immediately
            runner.Update(0f);
            Sharpfy.AssertEq(ticks.Count, 1, "first tick fires immediately");
            Sharpfy.AssertEq(ticks[0], 2, "first tick is 2");

            // Advance 1 second for next tick
            runner.Update(1.0f);
            Sharpfy.AssertEq(ticks.Count, 2, "second tick after 1s");
            Sharpfy.AssertEq(ticks[1], 1, "second tick is 1");

            // Advance 1 more second for final tick
            runner.Update(1.0f);
            Sharpfy.AssertEq(ticks.Count, 3, "third tick after 2s");
            Sharpfy.AssertEq(ticks[2], 0, "final tick is 0");
        });

        Sharpfy.Run("coroutine_removed_when_finished", () =>
        {
            var runner = new CoroutineRunner();
            runner.StartCoroutine(Coroutines.Countdown(0, _ => { }));
            runner.Update(0f); // fires tick 0, coroutine ends

            Sharpfy.AssertEq(runner.Count, 0, "finished coroutine removed");
        });

        Sharpfy.Run("multiple_coroutines_run_concurrently", () =>
        {
            var runner = new CoroutineRunner();
            var a = new List<int>();
            var b = new List<int>();
            runner.StartCoroutine(Coroutines.Countdown(1, v => a.Add(v)));
            runner.StartCoroutine(Coroutines.Countdown(1, v => b.Add(v)));

            runner.Update(0f);
            Sharpfy.AssertEq(a.Count, 1, "first coroutine ticked");
            Sharpfy.AssertEq(b.Count, 1, "second coroutine ticked");

            runner.Update(1.0f);
            Sharpfy.AssertEq(a.Count, 2, "first coroutine finished");
            Sharpfy.AssertEq(b.Count, 2, "second coroutine finished");
        });

        Sharpfy.Run("sequence_chains_routines", () =>
        {
            var runner = new CoroutineRunner();
            var log = new List<string>();

            IEnumerator First()
            {
                log.Add("A");
                yield return new WaitForSeconds(1);
                log.Add("B");
            }

            IEnumerator Second()
            {
                log.Add("C");
                yield return new WaitForSeconds(1);
                log.Add("D");
            }

            runner.StartCoroutine(Coroutines.Sequence(First(), Second()));

            runner.Update(0f);    // Sequence starts First, "A" logged, yields wait
            Sharpfy.AssertTrue(log.Contains("A"), "A logged first");

            runner.Update(1.0f);  // Wait expires, "B" logged, First ends, Second starts, "C" logged
            Sharpfy.AssertTrue(log.Contains("B"), "B logged after wait");
            Sharpfy.AssertTrue(log.Contains("C"), "C logged when second starts");

            runner.Update(1.0f);  // "D" logged
            Sharpfy.AssertTrue(log.Contains("D"), "D logged at end");
            Sharpfy.AssertEq(log.Count, 4, "four entries total");
        });

        Sharpfy.Run("partial_time_accumulates", () =>
        {
            var runner = new CoroutineRunner();
            var ticks = new List<int>();
            runner.StartCoroutine(Coroutines.Countdown(1, v => ticks.Add(v)));

            runner.Update(0f);   // first tick
            runner.Update(0.3f); // not enough time
            runner.Update(0.3f); // still not enough
            Sharpfy.AssertEq(ticks.Count, 1, "still waiting");

            runner.Update(0.4f); // 0.3+0.3+0.4 = 1.0, now fires
            Sharpfy.AssertEq(ticks.Count, 2, "fires after accumulated time");
        });

        Sharpfy.Report();
    }

    static IEnumerator SimpleRoutine()
    {
        yield return new WaitForSeconds(1);
    }
}
