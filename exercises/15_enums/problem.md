# 15 — Enums

## Concept

Enums define a set of named constants backed by an integer type. The `[Flags]` attribute enables bitwise combinations, turning an enum into a compact set of boolean options. Enums improve readability by replacing magic numbers with meaningful names and enable exhaustive pattern matching with `switch`.

## Tasks

1. Enum `Permission` with `[Flags]`: `None = 0`, `Read = 1`, `Write = 2`, `Execute = 4`, `Admin = Read | Write | Execute`.
2. Enum `Season`: `Spring`, `Summer`, `Autumn`, `Winter`.
3. Static method `EnumOps.HasPermission(Permission p, Permission flag)` — Return `true` if `p` contains `flag`.
4. Static method `EnumOps.AddPermission(Permission p, Permission flag)` — Return `p` with `flag` added.
5. Static method `EnumOps.RemovePermission(Permission p, Permission flag)` — Return `p` with `flag` removed.
6. Static method `EnumOps.Next(Season s)` — Return the next season (Winter wraps to Spring).
7. Static method `EnumOps.SeasonToString(Season s)` — Return the pretty display name (e.g., `Season.Autumn` returns `"Autumn"`).

## Key Ideas

- `[Flags]` enums use powers of 2 so values can be combined with `|`
- `HasFlag()` or `(p & flag) == flag` checks if a flag is set
- `p | flag` adds a flag; `p & ~flag` removes a flag
- Casting or modular arithmetic enables cycling through enum values
- `Enum.GetName()` or `.ToString()` converts enum values to their names

## Hints

- `HasPermission`: use `p.HasFlag(flag)` or `(p & flag) == flag`.
- `AddPermission`: return `p | flag`.
- `RemovePermission`: return `p & ~flag`.
- `Next`: cast to int, add 1, mod by 4, cast back. Or use a switch expression.
- `SeasonToString`: `s.ToString()` already returns the enum member name.

## References

- [Enumeration types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum)
- [Flags attribute](https://learn.microsoft.com/en-us/dotnet/api/system.flagsattribute)
