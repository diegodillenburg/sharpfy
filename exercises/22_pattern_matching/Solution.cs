using System;
using System.Collections.Generic;

public record RegularCustomer(string Name);
public record PremiumCustomer(string Name, int Years);
public record VipCustomer(string Name, decimal AnnualSpend);

public static class PatternOps
{
    // TODO: Return type-based description: "integer: {v}", "string: {v}", "list: {count} items", or "unknown".
    public static string Classify(object obj)
    {
        throw new NotImplementedException();
    }

    // TODO: Return "negative", "zero", "small" (1-10), or "large" (>10) using relational patterns.
    public static string DescribeNumber(int n)
    {
        throw new NotImplementedException();
    }

    // TODO: Return discount percentage using property patterns on customer records.
    public static int CalculateDiscount(object customer)
    {
        throw new NotImplementedException();
    }

    // TODO: Return "go", "caution", or "stop" for "green", "yellow", "red". Throw ArgumentException otherwise.
    public static string TrafficLight(string color)
    {
        throw new NotImplementedException();
    }
}
