using System;

public class BankAccount
{
    // TODO: Initialize account with owner name and initial balance. Validate inputs.
    public BankAccount(string ownerName, decimal initialBalance)
    {
        throw new NotImplementedException();
    }

    public string Owner { get; }
    public decimal Balance { get; private set; }
    public int TransactionCount { get; private set; }

    // TODO: Add amount to balance. Throw if amount is not positive.
    public void Deposit(decimal amount)
    {
        throw new NotImplementedException();
    }

    // TODO: Subtract amount from balance. Return false if insufficient funds. Throw if amount is not positive.
    public bool Withdraw(decimal amount)
    {
        throw new NotImplementedException();
    }

    // TODO: Withdraw from this account and deposit into target. Return false if withdrawal fails.
    public bool Transfer(decimal amount, BankAccount target)
    {
        throw new NotImplementedException();
    }
}
