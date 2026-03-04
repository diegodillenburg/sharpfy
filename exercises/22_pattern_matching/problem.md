# 22 — Pattern Matching

## Concept

Pattern matching lets you test a value against a shape and extract data from it. C# supports type patterns, relational patterns, property patterns, and switch expressions. These replace verbose chains of `if`/`else` and type checks with concise, readable syntax. Combined with `record` types, pattern matching is a powerful tool for processing heterogeneous data.

## Tasks

1. Static method `PatternOps.Classify(object obj)` — Return a string description using type patterns:
   - `int` → `"integer: {value}"`
   - `string` → `"string: {value}"`
   - `IList<object>` → `"list: {count} items"`
   - anything else → `"unknown"`
2. Static method `PatternOps.DescribeNumber(int n)` — Return a string using relational patterns:
   - `n < 0` → `"negative"`
   - `n == 0` → `"zero"`
   - `n >= 1 && n <= 10` → `"small"`
   - `n > 10` → `"large"`
3. Record types `RegularCustomer(string Name)`, `PremiumCustomer(string Name, int Years)`, `VipCustomer(string Name, decimal AnnualSpend)`. Static method `PatternOps.CalculateDiscount(object customer)` using property patterns:
   - `RegularCustomer` → `0`
   - `PremiumCustomer` with `Years >= 5` → `15`
   - `PremiumCustomer` with `Years < 5` → `10`
   - `VipCustomer` with `AnnualSpend >= 10000` → `25`
   - `VipCustomer` with `AnnualSpend < 10000` → `20`
   - anything else → throw `ArgumentException`
4. Static method `PatternOps.TrafficLight(string color)` — Switch expression returning:
   - `"green"` → `"go"`
   - `"yellow"` → `"caution"`
   - `"red"` → `"stop"`
   - anything else → throw `ArgumentException`

## Key Ideas

- Type patterns match and cast in one step: `obj is int i`
- Relational patterns use `<`, `>`, `<=`, `>=` directly in switch arms
- Property patterns destructure object properties: `PremiumCustomer { Years: >= 5 }`
- Switch expressions are expression-bodied alternatives to switch statements
- The discard pattern `_` serves as a catch-all default

## Hints

- `Classify`: use `switch` with type patterns. For lists, match against `IList<object>` and use `.Count`.
- `DescribeNumber`: switch expression with relational patterns like `< 0`, `0`, `<= 10`, `> 10`.
- `CalculateDiscount`: combine type patterns with property patterns in the same switch arm.
- `TrafficLight`: a simple switch expression on the string value.

## References

- [Pattern matching](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns)
- [Switch expression](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression)
