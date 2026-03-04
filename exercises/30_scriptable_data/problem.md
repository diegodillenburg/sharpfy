# 30 — Scriptable Data

## Concept

Unity's `ScriptableObject` pattern separates data from behavior, letting designers create and tweak data assets without changing code. This exercise recreates the pattern in pure C#: an abstract `DataAsset` base class, a concrete `WeaponData` class, and a `DataAssetRegistry` that stores and retrieves assets by name and type. The result is a lightweight, data-driven architecture.

## Tasks

1. Abstract class `DataAsset` with a `string Name` property (set via constructor).
2. Class `WeaponData : DataAsset` with properties `Damage` (int), `Range` (float), `AttackSpeed` (float). Constructor takes all four values (name, damage, range, speed).
3. Static factory method `WeaponData.Create(string name, int damage, float range, float attackSpeed)` that returns a new `WeaponData`.
4. Class `DataAssetRegistry` with:
   - `Register(DataAsset asset)` — stores the asset. Throws `ArgumentException` if an asset with the same name already exists.
   - `Get<T>(string name)` where `T : DataAsset` — returns the asset cast to `T`, or `null` if not found or wrong type.
   - `GetAll<T>()` where `T : DataAsset` — returns a `T[]` of all registered assets of type `T`.

## Key Ideas

- Separating data from logic makes systems configurable and testable
- A registry provides a single lookup point for all data assets
- Generic methods with constraints (`where T : DataAsset`) ensure type safety
- Factory methods encapsulate object creation

## Hints

- Store assets in a `Dictionary<string, DataAsset>` keyed by name.
- `Get<T>`: use `TryGetValue`, then check `asset is T typed` before returning.
- `GetAll<T>`: iterate values, filter with `is T`, collect into a list, return `.ToArray()`.
- `Create` is just `return new WeaponData(name, damage, range, attackSpeed);`.

## References

- [Ryan Hipple — Scriptable Objects GDC Talk](https://www.youtube.com/watch?v=raQ3iHhE_Kk)
- [Unity ScriptableObject docs](https://docs.unity3d.com/Manual/class-ScriptableObject.html)
