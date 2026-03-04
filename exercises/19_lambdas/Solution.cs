using System;

public static class LambdaOps
{
    // TODO: Return the count of elements in items where predicate returns true.
    public static int CountWhere<T>(T[] items, Func<T, bool> predicate)
    {
        throw new NotImplementedException();
    }

    // TODO: Apply f to value, then apply f again to the result.
    public static int ApplyTwice(Func<int, int> f, int value)
    {
        throw new NotImplementedException();
    }

    // TODO: Return a Func<T, T> that computes f(g(x)).
    public static Func<T, T> Compose<T>(Func<T, T> f, Func<T, T> g)
    {
        throw new NotImplementedException();
    }

    // TODO: Return a Func<int> that returns 1, 2, 3, ... on successive calls. Each MakeCounter call creates an independent counter.
    public static Func<int> MakeCounter()
    {
        throw new NotImplementedException();
    }
}
