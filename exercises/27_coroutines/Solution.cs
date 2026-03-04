using System;
using System.Collections;
using System.Collections.Generic;

public class WaitForSeconds
{
    // TODO: Read-only property for the number of seconds to wait.
    public float Seconds
    {
        get => throw new NotImplementedException();
    }

    public WaitForSeconds(float seconds)
    {
        throw new NotImplementedException();
    }
}

public class CoroutineRunner
{
    // TODO: Number of currently active coroutines.
    public int Count
    {
        get => throw new NotImplementedException();
    }

    // TODO: Add a coroutine to the runner.
    public void StartCoroutine(IEnumerator routine)
    {
        throw new NotImplementedException();
    }

    // TODO: Advance all coroutines by deltaTime. Remove finished ones.
    public void Update(float deltaTime)
    {
        throw new NotImplementedException();
    }
}

public static class Coroutines
{
    // TODO: Yield ticks from 'from' down to 0, with WaitForSeconds(1) between each.
    public static IEnumerator Countdown(int from, Action<int> onTick)
    {
        throw new NotImplementedException();
    }

    // TODO: Run each routine to completion before starting the next.
    public static IEnumerator Sequence(params IEnumerator[] routines)
    {
        throw new NotImplementedException();
    }
}
