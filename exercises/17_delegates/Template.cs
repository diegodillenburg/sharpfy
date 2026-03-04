using System;

public delegate int MathOp(int a, int b);

public static class DelegateOps
{
    // TODO: Call the delegate op with a and b, return the result.
    public static int Apply(MathOp op, int a, int b)
    {
        throw new NotImplementedException();
    }

    // TODO: Return a Func<int, int> that multiplies its argument by factor.
    public static Func<int, int> CreateMultiplier(int factor)
    {
        throw new NotImplementedException();
    }

    // TODO: Return a single Action<string> that invokes all given actions in order.
    public static Action<string> Chain(params Action<string>[] actions)
    {
        throw new NotImplementedException();
    }

    // TODO: Return a new int[] with transform applied to each element.
    public static int[] TransformAll(int[] arr, Func<int, int> transform)
    {
        throw new NotImplementedException();
    }
}
