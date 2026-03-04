using System;
using System.Collections.Generic;

public class Pair<T>
{
    public T First { get; }
    public T Second { get; }

    // TODO: Initialize pair with first and second values.
    public Pair(T first, T second)
    {
        throw new NotImplementedException();
    }

    // TODO: Return true if First or Second equals item.
    public bool Contains(T item)
    {
        throw new NotImplementedException();
    }
}

public static class GenericUtils
{
    // TODO: Exchange the values of a and b using ref parameters.
    public static void Swap<T>(ref T a, ref T b)
    {
        throw new NotImplementedException();
    }

    // TODO: Return a new array containing only elements where predicate returns true.
    public static T[] Filter<T>(T[] arr, Func<T, bool> predicate)
    {
        throw new NotImplementedException();
    }
}

public class MinStack<T> where T : IComparable<T>
{
    private readonly Stack<T> _stack = new Stack<T>();
    private readonly Stack<T> _minStack = new Stack<T>();

    // TODO: Push item onto the stack and update the minimum tracker.
    public void Push(T item)
    {
        throw new NotImplementedException();
    }

    // TODO: Remove and return the top item. Throw InvalidOperationException if empty.
    public T Pop()
    {
        throw new NotImplementedException();
    }

    // TODO: Return the current minimum in O(1). Throw InvalidOperationException if empty.
    public T Min()
    {
        throw new NotImplementedException();
    }

    public int Count => _stack.Count;
}
