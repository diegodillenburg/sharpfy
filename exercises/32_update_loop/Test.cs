using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("single_frame_update", () =>
        {
            var loop = new GameLoop();
            var counter = new Counter();
            loop.Register(counter);
            loop.Run(0.016f, 0.02f, new[] { 0.016f });

            Sharpfy.AssertEq(counter.UpdateCount, 1, "one Update call for one frame");
            Sharpfy.AssertEq(counter.FixedUpdateCount, 0, "no FixedUpdate (0.016 < 0.02)");
        });

        Sharpfy.Run("fixed_update_fires_when_accumulated", () =>
        {
            var loop = new GameLoop();
            var counter = new Counter();
            loop.Register(counter);
            loop.Run(0.05f, 0.02f, new[] { 0.05f });

            Sharpfy.AssertEq(counter.UpdateCount, 1, "one Update call");
            Sharpfy.AssertEq(counter.FixedUpdateCount, 2, "two FixedUpdates (0.05 / 0.02 = 2 with 0.01 left)");
        });

        Sharpfy.Run("accumulator_carries_over", () =>
        {
            var loop = new GameLoop();
            var counter = new Counter();
            loop.Register(counter);
            loop.Run(0.05f, 0.02f, new[] { 0.015f, 0.015f });

            Sharpfy.AssertEq(counter.UpdateCount, 2, "two frames = two Update calls");
            Sharpfy.AssertEq(counter.FixedUpdateCount, 1, "0.015 + 0.015 = 0.03, one FixedUpdate at 0.02, 0.01 remains");
        });

        Sharpfy.Run("multiple_objects_registered", () =>
        {
            var loop = new GameLoop();
            var c1 = new Counter();
            var c2 = new Counter();
            loop.Register(c1);
            loop.Register(c2);
            loop.Run(0.04f, 0.02f, new[] { 0.04f });

            Sharpfy.AssertEq(c1.UpdateCount, 1, "first counter got 1 Update");
            Sharpfy.AssertEq(c2.UpdateCount, 1, "second counter got 1 Update");
            Sharpfy.AssertEq(c1.FixedUpdateCount, 2, "first counter got 2 FixedUpdates");
            Sharpfy.AssertEq(c2.FixedUpdateCount, 2, "second counter got 2 FixedUpdates");
        });

        Sharpfy.Run("game_loop_total_counts", () =>
        {
            var loop = new GameLoop();
            var c1 = new Counter();
            var c2 = new Counter();
            loop.Register(c1);
            loop.Register(c2);
            loop.Run(0.04f, 0.02f, new[] { 0.04f });

            Sharpfy.AssertEq(loop.UpdateCount, 2, "total UpdateCount = 2 objects * 1 frame");
            Sharpfy.AssertEq(loop.FixedUpdateCount, 4, "total FixedUpdateCount = 2 objects * 2 steps");
        });

        Sharpfy.Run("variable_frame_times", () =>
        {
            var loop = new GameLoop();
            var counter = new Counter();
            loop.Register(counter);
            loop.Run(0.1f, 0.02f, new[] { 0.01f, 0.03f, 0.06f });

            Sharpfy.AssertEq(counter.UpdateCount, 3, "three frames = three Update calls");
            // Frame 1: 0.01 accumulated, 0 fixed (0.01 < 0.02)
            // Frame 2: 0.01 + 0.03 = 0.04, 2 fixed (0.04 - 0.02 - 0.02 = 0.00)
            // Frame 3: 0.00 + 0.06 = 0.06, 3 fixed (0.06 - 0.02 - 0.02 - 0.02 = 0.00)
            Sharpfy.AssertEq(counter.FixedUpdateCount, 5, "0 + 2 + 3 = 5 FixedUpdate calls");
        });

        Sharpfy.Run("no_registered_objects", () =>
        {
            var loop = new GameLoop();
            loop.Run(0.1f, 0.02f, new[] { 0.05f, 0.05f });

            Sharpfy.AssertEq(loop.UpdateCount, 0, "no objects means 0 updates");
            Sharpfy.AssertEq(loop.FixedUpdateCount, 0, "no objects means 0 fixed updates");
        });

        Sharpfy.Run("large_frame_spike", () =>
        {
            var loop = new GameLoop();
            var counter = new Counter();
            loop.Register(counter);
            loop.Run(0.2f, 0.02f, new[] { 0.2f });

            Sharpfy.AssertEq(counter.UpdateCount, 1, "one frame regardless of duration");
            Sharpfy.AssertEq(counter.FixedUpdateCount, 10, "0.2 / 0.02 = 10 fixed updates");
        });

        Sharpfy.Report();
    }
}
