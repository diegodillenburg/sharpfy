# 28 — Object Pooling

## Concept

Creating and destroying objects every frame (bullets, particles, enemies) causes garbage collection spikes and stutters. Object pooling pre-allocates a set of reusable objects. When you need one, you grab it from the pool; when done, you return it. Unity's `ObjectPool<T>` follows this pattern. Objects implementing `IPoolable` get lifecycle callbacks so they can reset state on reuse.

## Tasks

1. Interface `IPoolable` with methods `void OnGet()` (called when taken from pool) and `void OnReturn()` (called when returned to pool).
2. Class `ObjectPool<T>` where `T : class, new()` — constructor `ObjectPool(int initialSize)` pre-creates `initialSize` objects. Method `T Get()` returns an object from the pool or creates a new one if empty. Method `Return(T obj)` puts it back. Properties: `int CountAvailable` (in pool), `int CountInUse` (checked out). If `T` implements `IPoolable`, call `OnGet()` in `Get` and `OnReturn()` in `Return`.
3. Class `Bullet : IPoolable` with `bool IsActive` property. `OnGet()` sets `IsActive = true`. `OnReturn()` sets `IsActive = false`.

## Key Ideas

- Pools trade memory for performance: pre-allocate to avoid runtime allocation
- `Get` and `Return` form a borrow/return cycle
- `IPoolable` lifecycle hooks let objects reset themselves without the pool knowing their internals
- The pool checks `is IPoolable` at runtime to call hooks only on types that opt in
- `CountInUse + CountAvailable` equals total objects created

## Hints

- Store available objects in a `Stack<T>` or `Queue<T>`.
- Track in-use count with an `int` field, increment on `Get`, decrement on `Return`.
- Constructor: loop `initialSize` times, `new T()` and push to the stack.
- `Get`: pop from stack if any, else `new T()`. Check `if (obj is IPoolable p) p.OnGet()`.
- `Return`: `if (obj is IPoolable p) p.OnReturn()`, then push back to stack.

## References

- [Object Pool pattern](https://gameprogrammingpatterns.com/object-pool.html)
- [Unity ObjectPool](https://docs.unity3d.com/ScriptReference/Pool.ObjectPool_1.html)
