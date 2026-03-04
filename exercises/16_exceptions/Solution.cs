using System;

public class InsufficientFundsException : Exception
{
    public decimal Amount { get; }
    public decimal Balance { get; }

    // TODO: Initialize with amount and balance. Set message to "Insufficient funds: tried to withdraw {amount} but balance is {balance}".
    public InsufficientFundsException(decimal amount, decimal balance)
        : base("")
    {
        throw new NotImplementedException();
    }
}

public static class SafeParser
{
    // TODO: Parse s as int. Throw FormatException with message "Cannot parse '{s}' as an integer" if invalid.
    public static int ParseInt(string s)
    {
        throw new NotImplementedException();
    }

    // TODO: Parse s as int, returning defaultValue if parsing fails. Never throws.
    public static int ParseIntOrDefault(string s, int defaultValue)
    {
        throw new NotImplementedException();
    }

    // TODO: Return a / b. Throw DivideByZeroException with message "Cannot divide {a} by zero" if b is zero.
    public static int Divide(int a, int b)
    {
        throw new NotImplementedException();
    }

    // TODO: Execute action. Return (true, null) on success or (false, exception.Message) on failure.
    public static (bool success, string? error) TryExecute(Action action)
    {
        throw new NotImplementedException();
    }
}
