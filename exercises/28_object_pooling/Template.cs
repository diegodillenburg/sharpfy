using System;
using System.Collections.Generic;

public interface IPoolable
{
    void OnGet();
    void OnReturn();
}

public class ObjectPool<T> where T : class, new()
{
    // TODO: Number of objects available in the pool.
    public int CountAvailable
    {
        get => throw new NotImplementedException();
    }

    // TODO: Number of objects currently checked out.
    public int CountInUse
    {
        get => throw new NotImplementedException();
    }

    // TODO: Pre-create initialSize objects.
    public ObjectPool(int initialSize)
    {
        throw new NotImplementedException();
    }

    // TODO: Return an object from the pool (or create new). Call OnGet() if IPoolable.
    public T Get()
    {
        throw new NotImplementedException();
    }

    // TODO: Return an object to the pool. Call OnReturn() if IPoolable.
    public void Return(T obj)
    {
        throw new NotImplementedException();
    }
}

public class Bullet : IPoolable
{
    // TODO: Whether the bullet is currently active.
    public bool IsActive { get; private set; }

    // TODO: Set IsActive = true.
    public void OnGet()
    {
        throw new NotImplementedException();
    }

    // TODO: Set IsActive = false.
    public void OnReturn()
    {
        throw new NotImplementedException();
    }
}
