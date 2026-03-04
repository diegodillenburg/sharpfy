using System;
using System.Collections.Generic;

public interface IUpdatable
{
    void OnUpdate(float dt);
    void OnFixedUpdate(float dt);
}

public class GameLoop
{
    public int UpdateCount { get; private set; }
    public int FixedUpdateCount { get; private set; }

    // TODO: Register an updatable object.
    public void Register(IUpdatable obj)
    {
        throw new NotImplementedException();
    }

    // TODO: Simulate the game loop.
    // For each frame in frameTimes:
    //   1. Call OnUpdate(frameTime) on all registered objects, increment UpdateCount per object.
    //   2. Add frameTime to the accumulator.
    //   3. While accumulator >= fixedTimestep: call OnFixedUpdate(fixedTimestep) on all objects,
    //      increment FixedUpdateCount per object, subtract fixedTimestep from accumulator.
    public void Run(float totalTime, float fixedTimestep, float[] frameTimes)
    {
        throw new NotImplementedException();
    }
}

public class Counter : IUpdatable
{
    public int UpdateCount { get; private set; }
    public int FixedUpdateCount { get; private set; }

    // TODO: Increment UpdateCount.
    public void OnUpdate(float dt)
    {
        throw new NotImplementedException();
    }

    // TODO: Increment FixedUpdateCount.
    public void OnFixedUpdate(float dt)
    {
        throw new NotImplementedException();
    }
}
