# 32 — Update Loop

## Concept

Game engines separate rendering (variable framerate) from physics (fixed timestep). Unity calls `Update()` every frame and `FixedUpdate()` at a fixed interval. The fixed timestep accumulator pattern ensures physics runs the same number of times regardless of frame rate. This exercise builds a `GameLoop` simulation in pure C# that demonstrates this separation.

## Tasks

1. Interface `IUpdatable` with methods `OnUpdate(float dt)` and `OnFixedUpdate(float dt)`.
2. Class `GameLoop` with:
   - `Register(IUpdatable obj)` — adds an updatable object.
   - `Run(float totalTime, float fixedTimestep, float[] frameTimes)` — simulates the loop. For each frame time in `frameTimes`, calls `OnUpdate(frameTime)` on all registered objects, then accumulates time for fixed updates. While accumulated time >= `fixedTimestep`, calls `OnFixedUpdate(fixedTimestep)` and subtracts `fixedTimestep` from the accumulator.
   - `int UpdateCount` — total number of `Update` calls made (across all frames, per object counts separately).
   - `int FixedUpdateCount` — total number of `FixedUpdate` calls made.
3. Class `Counter : IUpdatable` — tracks its own `UpdateCount` and `FixedUpdateCount`. `OnUpdate` increments `UpdateCount`. `OnFixedUpdate` increments `FixedUpdateCount`.

## Key Ideas

- Variable frame times mean `Update` runs once per frame with the actual delta
- Fixed timestep means `FixedUpdate` can run 0, 1, or many times per frame
- The accumulator carries leftover time across frames
- This decouples game logic speed from rendering speed

## Hints

- `Run`: loop through `frameTimes`. Each iteration: call `OnUpdate(frameTime)` on all registered objects, add `frameTime` to `_accumulator`, then drain with a `while` loop.
- `UpdateCount` and `FixedUpdateCount` on `GameLoop` are totals across all objects and all frames.
- With `fixedTimestep = 0.02` and a frame of `0.05`, `FixedUpdate` runs twice (0.02 + 0.02 = 0.04, leaving 0.01 in accumulator).

## References

- [Game Programming Patterns — Game Loop](https://gameprogrammingpatterns.com/game-loop.html)
- [Fix Your Timestep!](https://gafferongames.com/post/fix_your_timestep/)
