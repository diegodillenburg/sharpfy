# sharpfy — C# Learning Exercises

A cl33t-style exercise system for learning C# targeting Unity development.

## Project Overview

32 exercises across 4 phases: C# Fundamentals, OOP, Modern C#, Unity Patterns (pure C#).
Ruby CLI, custom test framework, Neovim integration, dotnet-based compilation.

## File Structure

Each exercise lives in `exercises/NN_name/` with exactly 4 files:

| File | Purpose |
|------|---------|
| `problem.md` | Description, tasks, key ideas, hints, references |
| `Template.cs` | Stub implementations (never modified by user) |
| `Solution.cs` | Working copy (starts as copy of Template.cs) |
| `Test.cs` | Complete test suite using Sharpfy framework |

## Coding Conventions

### Stubs (Template.cs / Solution.cs)
- Each method throws `NotImplementedException()` or returns default
- One TODO comment per method describing the task
- Template.cs is never modified; it's the canonical blank slate

### Test Files (Test.cs)
- Use `Sharpfy.Run("test_name", () => { ... })` for each test
- Use `Sharpfy.Report()` at end of Main
- Separate setup from assertions with blank line

### problem.md Sections

In this order:
1. **Title** — `# NN — Name`
2. **Concept** — What this exercise teaches (2-3 sentences)
3. **Tasks** — Numbered list of methods/classes to implement
4. **Key Ideas** — Bullet points of core concepts
5. **Hints** — Implementation guidance without giving away the answer
6. **References** — Links to MS Docs, Game Programming Patterns, etc.

## Test Framework — `include/Sharpfy.cs`

Minimal static class. No external dependencies.

```csharp
Sharpfy.Assert(condition, "message");
Sharpfy.AssertEq(a, b, "message");
Sharpfy.AssertNeq(a, b, "message");
Sharpfy.AssertNull(obj, "message");
Sharpfy.AssertNotNull(obj, "message");
Sharpfy.AssertTrue(val, "message");
Sharpfy.AssertFalse(val, "message");
Sharpfy.AssertThrows<ExceptionType>(() => code, "message");
Sharpfy.Run("test_name", () => { ... });
Sharpfy.Report();
```

## Compilation

Each exercise compiles independently via `/tmp/sharpfy/` temp project:
```
dotnet run --project /tmp/sharpfy/sharpfy.csproj
```

Files copied: `include/Sharpfy.cs` + exercise's `Solution.cs` + `Test.cs`.
No cross-exercise dependencies.

## CLI — `bin/sharpfy`

| Command | Description |
|---------|-------------|
| `start <num>` | Reset Solution.cs to Template.cs |
| `test <num>` | Compile and run tests |
| `open <num>` | Open in Neovim (3-pane layout) |
| `list` | Show all exercises with status |
| `status` | Run all tests, show progress |
| `hint <num>` | Show hint from problem.md |

## Neovim Integration — `.nvim.lua`

Keybindings under `<leader>sp` (sharpfy):
- `<leader>spo` — Open exercise layout
- `<leader>spt` — Run tests
- `<leader>spr` — Reset to template
- `<leader>spp` — Read problem
- `<leader>sph` — Show hint

## Design Principles

- **Progressive difficulty**: within each exercise, tasks go from simple to complex
- **No magic**: students implement everything; understand the pattern before Unity uses it
- **Consistent structure**: all 32 exercises follow identical file layouts
- **Self-contained**: each exercise compiles and tests independently
- **References always**: every problem.md links to official documentation

## Curriculum Phases

1. **Phase 1 (01-08)**: C# Fundamentals — types, strings, arrays, control flow, methods, classes, structs
2. **Phase 2 (09-16)**: OOP — inheritance, interfaces, abstract classes, polymorphism, generics, collections, enums, exceptions
3. **Phase 3 (17-24)**: Modern C# — delegates, events, lambdas, LINQ, async/await, pattern matching, records, nullable
4. **Phase 4 (25-32)**: Unity Patterns — component system, observer, coroutines, object pooling, state machine, scriptable data, command pattern, update loop
5. **Phase 5 (future)**: Unity Editor exercises (documented in CURRICULUM.md)
