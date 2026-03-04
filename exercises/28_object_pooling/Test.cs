using System;

class Program
{
    class PlainObject { }

    static void Main()
    {
        Sharpfy.Run("pool_initial_size", () =>
        {
            var pool = new ObjectPool<Bullet>(5);

            Sharpfy.AssertEq(pool.CountAvailable, 5, "5 objects pre-created");
            Sharpfy.AssertEq(pool.CountInUse, 0, "none in use");
        });

        Sharpfy.Run("get_returns_object_and_tracks_usage", () =>
        {
            var pool = new ObjectPool<Bullet>(3);
            var bullet = pool.Get();

            Sharpfy.AssertNotNull(bullet, "Get returns a bullet");
            Sharpfy.AssertEq(pool.CountAvailable, 2, "one less available");
            Sharpfy.AssertEq(pool.CountInUse, 1, "one in use");
        });

        Sharpfy.Run("return_puts_object_back", () =>
        {
            var pool = new ObjectPool<Bullet>(2);
            var bullet = pool.Get();
            pool.Return(bullet);

            Sharpfy.AssertEq(pool.CountAvailable, 2, "back to full");
            Sharpfy.AssertEq(pool.CountInUse, 0, "none in use after return");
        });

        Sharpfy.Run("get_creates_new_when_pool_empty", () =>
        {
            var pool = new ObjectPool<Bullet>(0);

            Sharpfy.AssertEq(pool.CountAvailable, 0, "pool starts empty");

            var bullet = pool.Get();

            Sharpfy.AssertNotNull(bullet, "creates new object");
            Sharpfy.AssertEq(pool.CountInUse, 1, "one in use");
            Sharpfy.AssertEq(pool.CountAvailable, 0, "still none available");
        });

        Sharpfy.Run("ipoolable_on_get_called", () =>
        {
            var pool = new ObjectPool<Bullet>(1);
            var bullet = pool.Get();

            Sharpfy.AssertTrue(bullet.IsActive, "OnGet sets IsActive to true");
        });

        Sharpfy.Run("ipoolable_on_return_called", () =>
        {
            var pool = new ObjectPool<Bullet>(1);
            var bullet = pool.Get();
            pool.Return(bullet);

            Sharpfy.AssertFalse(bullet.IsActive, "OnReturn sets IsActive to false");
        });

        Sharpfy.Run("non_poolable_objects_work", () =>
        {
            var pool = new ObjectPool<PlainObject>(2);
            var obj = pool.Get();

            Sharpfy.AssertNotNull(obj, "plain object returned");
            Sharpfy.AssertEq(pool.CountAvailable, 1, "one less available");

            pool.Return(obj);

            Sharpfy.AssertEq(pool.CountAvailable, 2, "returned to pool");
        });

        Sharpfy.Run("get_return_cycle", () =>
        {
            var pool = new ObjectPool<Bullet>(1);
            var b1 = pool.Get();
            pool.Return(b1);
            var b2 = pool.Get();

            Sharpfy.AssertTrue(ReferenceEquals(b1, b2), "reuses the same object");
            Sharpfy.AssertTrue(b2.IsActive, "OnGet called on reuse");
        });

        Sharpfy.Report();
    }
}
