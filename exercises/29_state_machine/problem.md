# 29 — State Machine

## Concept

The State pattern lets an object change its behavior when its internal state changes. In game development, state machines control character behavior (idle, walking, attacking), UI flow, and AI. Each state encapsulates its own logic and transitions are managed by a central `StateMachine` class. This exercise implements the pattern in pure C# without any Unity dependency.

## Tasks

1. Interface `IState` with methods `Enter()`, `Exit()`, and `Update()`.
2. Class `StateMachine` with:
   - Property `IState? CurrentState` (read-only).
   - Method `SetState(IState state)` — calls `Exit()` on the old state (if any), sets the new state, then calls `Enter()` on it.
   - Method `Update()` — delegates to `CurrentState.Update()`. Does nothing if no state is set.
3. Class `IdleState : IState` — tracks `EnterCount` and `UpdateCount` (int properties). `Enter()` increments `EnterCount`. `Update()` increments `UpdateCount`. `Exit()` does nothing extra.
4. Class `WalkingState : IState` — same tracking as `IdleState`.
5. Class `AttackingState : IState` — same tracking as `IdleState`.

## Key Ideas

- States encapsulate behavior; the machine delegates to the current state
- Transitions are explicit: `Exit` old, `Enter` new
- Each state is a self-contained class — easy to add new states without modifying existing ones
- The state machine itself knows nothing about what each state does

## Hints

- `SetState`: check `CurrentState != null` before calling `Exit()`.
- Store `CurrentState` in a backing field, expose via a read-only property.
- All three sample states share the same structure — only the class name differs.

## References

- [Game Programming Patterns — State](https://gameprogrammingpatterns.com/state.html)
- [State pattern (refactoring.guru)](https://refactoring.guru/design-patterns/state)
