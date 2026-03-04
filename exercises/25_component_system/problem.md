# 25 — Component System

## Concept

Game engines like Unity use the Component pattern to build entities from composable behaviors rather than deep inheritance hierarchies. An `Entity` is a container that holds `Component` instances. Each component encapsulates a single concern (health, movement, rendering) and can be added or removed at runtime. The entity delegates its `Update` tick to every attached component, enabling flexible, modular game objects.

## Tasks

1. Abstract class `Component` with property `Entity` (get/internal set), virtual method `Update()` (empty default), virtual method `OnAttach()` (empty default), virtual method `OnDetach()` (empty default).
2. Class `Entity` with a `Name` string property (set via constructor). Methods: `AddComponent<T>()` where `T : Component, new()` — creates, attaches, calls `OnAttach`, returns `T`. `GetComponent<T>()` — returns `T?` or null if not found. `RemoveComponent<T>()` — detaches, calls `OnDetach`, returns `bool`. `Update()` — calls `Update()` on all attached components.
3. Class `HealthComponent : Component` with `int Health` property (default 100), `TakeDamage(int amount)` clamps to 0 minimum, `Heal(int amount)` clamps to 100 maximum. `OnAttach()` sets Health to 100.

## Key Ideas

- Composition over inheritance: behaviors are plugged in, not baked into a class hierarchy
- Each component has lifecycle hooks (`OnAttach`, `OnDetach`) for setup and teardown
- `GetComponent<T>` uses type matching to find the first component of a given type
- Only one component of each type per entity (mirrors Unity's typical usage)
- The entity drives the update loop, not the components themselves

## Hints

- Store components in a `List<Component>` on `Entity`.
- `AddComponent<T>`: instantiate `new T()`, set its `Entity`, add to list, call `OnAttach()`.
- `GetComponent<T>`: use `OfType<T>().FirstOrDefault()` from LINQ.
- `RemoveComponent<T>`: find it, call `OnDetach()`, remove from list.
- `HealthComponent.TakeDamage`: `Health = Math.Max(0, Health - amount)`.

## References

- [Component pattern](https://gameprogrammingpatterns.com/component.html)
- [Unity Component system](https://docs.unity3d.com/Manual/Components.html)
