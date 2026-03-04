# 26 — Observer Pattern

## Concept

The Observer pattern lets objects communicate without tight coupling. In game engines, events fire when something happens (player takes damage, level completes, item collected) and any number of listeners react independently. Unity's event system and C# events both build on this idea. Here we implement three levels: a simple `GameEvent`, a generic `GameEvent<T>` carrying data, and a global `EventBus` for decoupled publish/subscribe.

## Tasks

1. Class `GameEvent` — method `Subscribe(Action handler)` returns an `Action` that unsubscribes. Method `Raise()` notifies all current subscribers.
2. Class `GameEvent<T>` — method `Subscribe(Action<T> handler)` returns an `Action` that unsubscribes. Method `Raise(T data)` notifies all with the data.
3. Static class `EventBus` — method `Subscribe<T>(Action<T> handler)` registers a handler for event type `T`. Method `Publish<T>(T data)` notifies all handlers registered for type `T`. Method `Clear()` removes all subscriptions.

## Key Ideas

- Subscribe returns an unsubscribe action, avoiding the need to track handler references
- `GameEvent` is a lightweight alternative to C# `event` keyword
- `GameEvent<T>` carries typed payloads (damage amount, score change, etc.)
- `EventBus` is a global message broker keyed by type, enabling fully decoupled systems
- Observers must handle the case where handlers unsubscribe during notification

## Hints

- Store handlers in a `List<Action>` (or `List<Action<T>>`).
- `Subscribe`: add to list, return `() => list.Remove(handler)`.
- `Raise`: iterate a copy of the list (`ToList()`) to handle mid-raise unsubscription.
- `EventBus`: use a `Dictionary<Type, object>` storing `List<Delegate>` per type.
- `Publish<T>`: get the list for `typeof(T)`, cast each delegate to `Action<T>`, invoke.

## References

- [Observer pattern](https://gameprogrammingpatterns.com/observer.html)
- [C# events](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/)
