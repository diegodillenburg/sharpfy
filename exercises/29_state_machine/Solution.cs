using System;

public interface IState
{
    void Enter();
    void Exit();
    void Update();
}

public class StateMachine
{
    // TODO: Read-only property that returns the current state.
    public IState? CurrentState
    {
        get { throw new NotImplementedException(); }
    }

    // TODO: Transition to a new state. Call Exit on the old state (if any),
    // set the new state, then call Enter on it.
    public void SetState(IState state)
    {
        throw new NotImplementedException();
    }

    // TODO: Delegate to CurrentState.Update(). Do nothing if no state is set.
    public void Update()
    {
        throw new NotImplementedException();
    }
}

public class IdleState : IState
{
    public int EnterCount { get; private set; }
    public int UpdateCount { get; private set; }

    // TODO: Increment EnterCount.
    public void Enter()
    {
        throw new NotImplementedException();
    }

    public void Exit() { }

    // TODO: Increment UpdateCount.
    public void Update()
    {
        throw new NotImplementedException();
    }
}

public class WalkingState : IState
{
    public int EnterCount { get; private set; }
    public int UpdateCount { get; private set; }

    // TODO: Increment EnterCount.
    public void Enter()
    {
        throw new NotImplementedException();
    }

    public void Exit() { }

    // TODO: Increment UpdateCount.
    public void Update()
    {
        throw new NotImplementedException();
    }
}

public class AttackingState : IState
{
    public int EnterCount { get; private set; }
    public int UpdateCount { get; private set; }

    // TODO: Increment EnterCount.
    public void Enter()
    {
        throw new NotImplementedException();
    }

    public void Exit() { }

    // TODO: Increment UpdateCount.
    public void Update()
    {
        throw new NotImplementedException();
    }
}
