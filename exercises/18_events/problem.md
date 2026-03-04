# 18 — Events

## Concept

Events let a class notify subscribers when something happens. They build on delegates but add restrictions: only the declaring class can raise the event, while external code can only subscribe or unsubscribe. The standard pattern uses `EventHandler<TEventArgs>`. Events are the backbone of UI frameworks, game engines, and reactive architectures.

## Tasks

1. Class `TimerEventArgs` extending `EventArgs` with a read-only `int Ticks` property, set via constructor.
2. Class `EventTimer` with an `event EventHandler<TimerEventArgs> Elapsed`. Method `Tick()` increments an internal counter and raises `Elapsed` with the current tick count.
3. Class `Thermostat` with an `event EventHandler<double> TemperatureChanged`. Property `double Temperature` fires the event when set to a new value.
4. Method `Thermostat.Subscribe(Action<double> handler)` — subscribes a handler that receives the new temperature. Returns an `Action` that, when called, unsubscribes the handler.

## Key Ideas

- `event` keyword restricts external code to `+=` and `-=` only
- `EventHandler<T>` is the standard delegate for events with data
- Custom `EventArgs` subclasses carry event-specific data
- Raising an event: use `?.Invoke(this, args)` for null safety
- Returning an unsubscribe action lets callers manage lifetime without holding a reference to the handler

## Hints

- `TimerEventArgs`: call `base()` and set the property from the constructor parameter.
- `EventTimer.Tick()`: increment a private `int _ticks` field, then invoke `Elapsed?.Invoke(this, new TimerEventArgs(_ticks))`.
- `Thermostat.Temperature`: use a backing field; in the setter, update the field and invoke the event.
- `Thermostat.Subscribe`: wrap the `Action<double>` in an `EventHandler<double>`, subscribe it, then return a lambda that unsubscribes it.

## References

- [Events overview](https://learn.microsoft.com/en-us/dotnet/csharp/events-overview)
- [EventHandler delegate](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1)
- [Standard event pattern](https://learn.microsoft.com/en-us/dotnet/csharp/event-pattern)
