using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("constructor_sets_properties", () =>
        {
            var account = new BankAccount("Alice", 100m);

            Sharpfy.AssertEq(account.Owner, "Alice", "owner is Alice");
            Sharpfy.AssertEq(account.Balance, 100m, "initial balance is 100");
            Sharpfy.AssertEq(account.TransactionCount, 0, "no transactions yet");
        });

        Sharpfy.Run("constructor_validates_inputs", () =>
        {
            Sharpfy.AssertThrows<ArgumentException>(() => new BankAccount("", 100m), "empty name throws");
            Sharpfy.AssertThrows<ArgumentException>(() => new BankAccount(null!, 100m), "null name throws");
            Sharpfy.AssertThrows<ArgumentException>(() => new BankAccount("Bob", -50m), "negative balance throws");
        });

        Sharpfy.Run("deposit_increases_balance", () =>
        {
            var account = new BankAccount("Alice", 100m);
            account.Deposit(50m);

            Sharpfy.AssertEq(account.Balance, 150m, "balance after deposit is 150");
            Sharpfy.AssertEq(account.TransactionCount, 1, "transaction count is 1");
        });

        Sharpfy.Run("deposit_validates_amount", () =>
        {
            var account = new BankAccount("Alice", 100m);

            Sharpfy.AssertThrows<ArgumentException>(() => account.Deposit(0m), "zero deposit throws");
            Sharpfy.AssertThrows<ArgumentException>(() => account.Deposit(-10m), "negative deposit throws");
        });

        Sharpfy.Run("withdraw_sufficient_funds", () =>
        {
            var account = new BankAccount("Alice", 100m);

            bool result = account.Withdraw(40m);

            Sharpfy.AssertTrue(result, "withdraw succeeds");
            Sharpfy.AssertEq(account.Balance, 60m, "balance after withdraw is 60");
            Sharpfy.AssertEq(account.TransactionCount, 1, "transaction count is 1");
        });

        Sharpfy.Run("withdraw_insufficient_funds", () =>
        {
            var account = new BankAccount("Alice", 50m);

            bool result = account.Withdraw(100m);

            Sharpfy.AssertFalse(result, "withdraw fails with insufficient funds");
            Sharpfy.AssertEq(account.Balance, 50m, "balance unchanged");
            Sharpfy.AssertEq(account.TransactionCount, 0, "no transaction counted on failure");
        });

        Sharpfy.Run("transfer_between_accounts", () =>
        {
            var alice = new BankAccount("Alice", 200m);
            var bob = new BankAccount("Bob", 50m);

            bool result = alice.Transfer(75m, bob);

            Sharpfy.AssertTrue(result, "transfer succeeds");
            Sharpfy.AssertEq(alice.Balance, 125m, "alice balance after transfer");
            Sharpfy.AssertEq(bob.Balance, 125m, "bob balance after transfer");
        });

        Sharpfy.Run("transfer_insufficient_funds", () =>
        {
            var alice = new BankAccount("Alice", 30m);
            var bob = new BankAccount("Bob", 50m);

            bool result = alice.Transfer(100m, bob);

            Sharpfy.AssertFalse(result, "transfer fails with insufficient funds");
            Sharpfy.AssertEq(alice.Balance, 30m, "alice balance unchanged");
            Sharpfy.AssertEq(bob.Balance, 50m, "bob balance unchanged");
        });

        Sharpfy.Run("transfer_null_target_throws", () =>
        {
            var alice = new BankAccount("Alice", 100m);

            Sharpfy.AssertThrows<ArgumentNullException>(() => alice.Transfer(50m, null!), "null target throws");
        });

        Sharpfy.Report();
    }
}
