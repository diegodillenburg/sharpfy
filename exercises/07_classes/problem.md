# 07 — Classes

## Concept

Classes are reference types that bundle data and behavior. They support constructors, properties with access control, and methods that operate on instance state. Encapsulation hides internal details behind a public API, ensuring objects remain in a valid state.

## Tasks

1. Constructor `BankAccount(string ownerName, decimal initialBalance)` — Initialize the account. Throw `ArgumentException` if `ownerName` is null/empty or `initialBalance` is negative.
2. Properties: `Owner` (string, read-only), `Balance` (decimal, read-only), `TransactionCount` (int, read-only).
3. `Deposit(decimal amount)` — Add to balance. Throw `ArgumentException` if amount is not positive. Increment transaction count.
4. `Withdraw(decimal amount)` — Subtract from balance and return `true`. Return `false` if insufficient funds. Throw `ArgumentException` if amount is not positive. Increment transaction count on success.
5. `Transfer(decimal amount, BankAccount target)` — Withdraw from this account and deposit into `target`. Return `false` if the withdrawal fails. Throw `ArgumentNullException` if `target` is null.

## Key Ideas

- Constructors validate and initialize state
- Properties expose data with controlled access (`get` only, `get`/`private set`)
- Methods modify internal state through a well-defined API
- Reference type semantics: multiple variables can point to the same object
- Guard clauses prevent invalid state transitions

## Hints

- Store balance and transaction count as private fields; expose through read-only properties.
- `Withdraw` should validate the amount first, then check the balance.
- `Transfer` reuses `Withdraw` and `Deposit` — don't duplicate logic.
- Transaction count increments only on successful operations.

## References

- [Classes](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/classes)
- [Properties](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/properties)
- [Constructors](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors)
