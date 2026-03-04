# 31 — Command Pattern

## Concept

The Command pattern encapsulates an action as an object, enabling undo/redo, input replay, and action queuing. In games, every player action (move, attack, use item) can be a command that knows how to execute and undo itself. A `CommandHistory` manages the stack of executed commands and supports undo/redo navigation.

## Tasks

1. Interface `ICommand` with methods `Execute()` and `Undo()`.
2. Class `Entity` with `int` properties `X`, `Y`, and `Health` (all settable, default to 0 for position and 100 for health).
3. Class `MoveCommand : ICommand` — constructor takes `Entity entity, int dx, int dy`. `Execute()` adds dx/dy to the entity's position. `Undo()` subtracts dx/dy.
4. Class `AttackCommand : ICommand` — constructor takes `Entity entity, Entity target, int damage`. `Execute()` subtracts damage from target's `Health`. `Undo()` restores the damage.
5. Class `CommandHistory` with:
   - `Execute(ICommand cmd)` — executes the command and pushes it onto the undo stack. Clears the redo stack.
   - `Undo()` — undoes the last command, pushes it onto the redo stack.
   - `Redo()` — redoes the last undone command, pushes it back onto the undo stack.
   - `bool CanUndo` — true if there are commands to undo.
   - `bool CanRedo` — true if there are commands to redo.

## Key Ideas

- Commands decouple the invoker from the receiver
- Each command carries enough data to reverse its own effect
- The redo stack is cleared whenever a new command is executed after an undo
- Undo/redo stacks are just `Stack<ICommand>` collections

## Hints

- Use two `Stack<ICommand>` fields: `_undoStack` and `_redoStack`.
- `Execute`: call `cmd.Execute()`, push to undo stack, clear redo stack.
- `Undo`: pop from undo stack, call `Undo()`, push to redo stack.
- `Redo`: pop from redo stack, call `Execute()`, push to undo stack.

## References

- [Game Programming Patterns — Command](https://gameprogrammingpatterns.com/command.html)
- [Command pattern (refactoring.guru)](https://refactoring.guru/design-patterns/command)
