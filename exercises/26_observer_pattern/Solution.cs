using System;
using System.Collections.Generic;
using System.Linq;

public class GameEvent
{
    // TODO: Register a handler. Return an Action that unsubscribes it.
    public Action Subscribe(Action handler)
    {
        throw new NotImplementedException();
    }

    // TODO: Notify all subscribers.
    public void Raise()
    {
        throw new NotImplementedException();
    }
}

public class GameEvent<T>
{
    // TODO: Register a typed handler. Return an Action that unsubscribes it.
    public Action Subscribe(Action<T> handler)
    {
        throw new NotImplementedException();
    }

    // TODO: Notify all subscribers with data.
    public void Raise(T data)
    {
        throw new NotImplementedException();
    }
}

public static class EventBus
{
    // TODO: Subscribe a handler for events of type T.
    public static void Subscribe<T>(Action<T> handler)
    {
        throw new NotImplementedException();
    }

    // TODO: Publish data to all handlers registered for type T.
    public static void Publish<T>(T data)
    {
        throw new NotImplementedException();
    }

    // TODO: Remove all subscriptions.
    public static void Clear()
    {
        throw new NotImplementedException();
    }
}
