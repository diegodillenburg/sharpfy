# sharpfy Curriculum

## Phase 1: C# Fundamentals

Build intuition for the type system, memory model, and basic syntax.

| # | Exercise | Core Concept |
|---|----------|-------------|
| 01 | hello_world | Main entry point, Console.WriteLine, string interpolation |
| 02 | variables | Value types, var, const, type inference |
| 03 | strings | String methods, interpolation, StringBuilder |
| 04 | arrays | Indexing, iteration, Array class methods |
| 05 | control_flow | if/else, switch, loops, ternary |
| 06 | methods | Parameters, ref/out, overloading, expression-bodied |
| 07 | classes | Fields, properties, constructors, access modifiers |
| 08 | structs | Value vs reference types, stack vs heap |

## Phase 2: Object-Oriented C#

Master the OOP pillars and the type system.

| # | Exercise | Core Concept |
|---|----------|-------------|
| 09 | inheritance | Virtual/override, base calls, sealed |
| 10 | interfaces | Implementation, multiple interfaces, default methods |
| 11 | abstract_classes | Abstract vs interface, template method pattern |
| 12 | polymorphism | Casting, is/as operators, runtime dispatch |
| 13 | generics | Generic classes/methods, constraints |
| 14 | collections | List, Dictionary, Queue, Stack, HashSet |
| 15 | enums | Declaration, Flags attribute, parsing, switch on enum |
| 16 | exceptions | try/catch/finally, custom exceptions, when filters |

## Phase 3: Modern C#

Language features that separate C# from older OOP languages.

| # | Exercise | Core Concept |
|---|----------|-------------|
| 17 | delegates | Delegate types, multicast, Func/Action/Predicate |
| 18 | events | Event keyword, EventHandler, pub/sub pattern |
| 19 | lambdas | Lambda expressions, closures, expression trees |
| 20 | linq | Query/method syntax, Where, Select, Aggregate, GroupBy |
| 21 | async_await | Task, async/await, Task.WhenAll, cancellation |
| 22 | pattern_matching | Switch expressions, type/property/relational patterns |
| 23 | records | Record types, init-only, with expressions, value equality |
| 24 | nullable | Nullable types, ??, ?., null-forgiving operator |

## Phase 4: Unity Patterns via Pure C#

Game architecture patterns implemented without Unity. Understand the pattern before the framework.

| # | Exercise | Core Concept |
|---|----------|-------------|
| 25 | component_system | Attach/detach behaviors to entities, Update loop |
| 26 | observer_pattern | Event-driven communication between game objects |
| 27 | coroutines | IEnumerator-based coroutines, yield return, scheduling |
| 28 | object_pooling | Pre-allocate and reuse objects, avoid GC pressure |
| 29 | state_machine | FSM for character/AI states, transitions, enter/exit |
| 30 | scriptable_data | Data containers decoupled from behavior |
| 31 | command_pattern | Input mapping, undo/redo, command queue |
| 32 | update_loop | Fixed timestep, delta time, game loop architecture |

## Phase 5: Unity Exercises (Future)

Requires Unity Editor. Documented for future implementation.

| # | Exercise | Core Concept |
|---|----------|-------------|
| 33 | unity_hello | MonoBehaviour lifecycle, Start/Update |
| 34 | unity_movement | Transform, Input, deltaTime |
| 35 | unity_physics | Rigidbody, collisions, triggers |
| 36 | unity_ui | Canvas, buttons, events |
| 37 | unity_scriptable_objects | ScriptableObject assets |
| 38 | unity_animation | Animator, state machines |
| 39 | unity_audio | AudioSource, AudioClip, spatial audio |
| 40 | unity_networking | Netcode basics |
