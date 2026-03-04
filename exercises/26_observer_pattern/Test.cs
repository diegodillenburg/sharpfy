using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Sharpfy.Run("game_event_subscribe_and_raise", () =>
        {
            var evt = new GameEvent();
            int count = 0;
            evt.Subscribe(() => count++);
            evt.Raise();
            evt.Raise();

            Sharpfy.AssertEq(count, 2, "handler called on each Raise");
        });

        Sharpfy.Run("game_event_unsubscribe", () =>
        {
            var evt = new GameEvent();
            int count = 0;
            var unsub = evt.Subscribe(() => count++);
            evt.Raise();
            unsub();
            evt.Raise();

            Sharpfy.AssertEq(count, 1, "handler not called after unsubscribe");
        });

        Sharpfy.Run("game_event_multiple_subscribers", () =>
        {
            var evt = new GameEvent();
            int a = 0, b = 0;
            evt.Subscribe(() => a++);
            evt.Subscribe(() => b++);
            evt.Raise();

            Sharpfy.AssertEq(a, 1, "first handler called");
            Sharpfy.AssertEq(b, 1, "second handler called");
        });

        Sharpfy.Run("generic_game_event_carries_data", () =>
        {
            var evt = new GameEvent<int>();
            int received = 0;
            evt.Subscribe(val => received = val);
            evt.Raise(42);

            Sharpfy.AssertEq(received, 42, "handler receives the data");
        });

        Sharpfy.Run("generic_game_event_unsubscribe", () =>
        {
            var evt = new GameEvent<string>();
            var messages = new List<string>();
            var unsub = evt.Subscribe(msg => messages.Add(msg));
            evt.Raise("hello");
            unsub();
            evt.Raise("world");

            Sharpfy.AssertEq(messages.Count, 1, "only one message received");
            Sharpfy.AssertEq(messages[0], "hello", "received hello before unsub");
        });

        Sharpfy.Run("event_bus_publish_subscribe", () =>
        {
            EventBus.Clear();
            int damage = 0;
            EventBus.Subscribe<int>(val => damage = val);
            EventBus.Publish(25);

            Sharpfy.AssertEq(damage, 25, "bus delivers int event");
        });

        Sharpfy.Run("event_bus_type_isolation", () =>
        {
            EventBus.Clear();
            int intVal = 0;
            string strVal = "";
            EventBus.Subscribe<int>(v => intVal = v);
            EventBus.Subscribe<string>(v => strVal = v);
            EventBus.Publish(10);
            EventBus.Publish("hi");

            Sharpfy.AssertEq(intVal, 10, "int handler got int");
            Sharpfy.AssertEq(strVal, "hi", "string handler got string");
        });

        Sharpfy.Run("event_bus_clear", () =>
        {
            EventBus.Clear();
            int count = 0;
            EventBus.Subscribe<int>(_ => count++);
            EventBus.Publish(1);
            EventBus.Clear();
            EventBus.Publish(2);

            Sharpfy.AssertEq(count, 1, "no events after Clear");
        });

        Sharpfy.Report();
    }
}
