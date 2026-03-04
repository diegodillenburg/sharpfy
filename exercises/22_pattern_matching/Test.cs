using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Sharpfy.Run("classify_integer", () =>
        {
            Sharpfy.AssertEq(PatternOps.Classify(5), "integer: 5", "classifies int");
            Sharpfy.AssertEq(PatternOps.Classify(-3), "integer: -3", "classifies negative int");
        });

        Sharpfy.Run("classify_string", () =>
        {
            Sharpfy.AssertEq(PatternOps.Classify("hello"), "string: hello", "classifies string");
            Sharpfy.AssertEq(PatternOps.Classify(""), "string: ", "classifies empty string");
        });

        Sharpfy.Run("classify_list", () =>
        {
            var list = new List<object> { 1, 2, 3 };

            Sharpfy.AssertEq(PatternOps.Classify(list), "list: 3 items", "classifies list with 3 items");
        });

        Sharpfy.Run("classify_unknown", () =>
        {
            Sharpfy.AssertEq(PatternOps.Classify(3.14), "unknown", "classifies double as unknown");
            Sharpfy.AssertEq(PatternOps.Classify(true), "unknown", "classifies bool as unknown");
        });

        Sharpfy.Run("describe_number", () =>
        {
            Sharpfy.AssertEq(PatternOps.DescribeNumber(-5), "negative", "negative number");
            Sharpfy.AssertEq(PatternOps.DescribeNumber(0), "zero", "zero");
            Sharpfy.AssertEq(PatternOps.DescribeNumber(1), "small", "small lower bound");
            Sharpfy.AssertEq(PatternOps.DescribeNumber(10), "small", "small upper bound");
            Sharpfy.AssertEq(PatternOps.DescribeNumber(11), "large", "large");
            Sharpfy.AssertEq(PatternOps.DescribeNumber(1000), "large", "very large");
        });

        Sharpfy.Run("calculate_discount_regular", () =>
        {
            Sharpfy.AssertEq(PatternOps.CalculateDiscount(new RegularCustomer("Alice")), 0, "regular gets 0%");
        });

        Sharpfy.Run("calculate_discount_premium", () =>
        {
            Sharpfy.AssertEq(PatternOps.CalculateDiscount(new PremiumCustomer("Bob", 3)), 10, "premium < 5 years gets 10%");
            Sharpfy.AssertEq(PatternOps.CalculateDiscount(new PremiumCustomer("Carol", 5)), 15, "premium >= 5 years gets 15%");
            Sharpfy.AssertEq(PatternOps.CalculateDiscount(new PremiumCustomer("Dave", 10)), 15, "premium 10 years gets 15%");
        });

        Sharpfy.Run("calculate_discount_vip", () =>
        {
            Sharpfy.AssertEq(PatternOps.CalculateDiscount(new VipCustomer("Eve", 5000m)), 20, "vip < 10000 gets 20%");
            Sharpfy.AssertEq(PatternOps.CalculateDiscount(new VipCustomer("Frank", 10000m)), 25, "vip >= 10000 gets 25%");
            Sharpfy.AssertEq(PatternOps.CalculateDiscount(new VipCustomer("Grace", 50000m)), 25, "vip 50000 gets 25%");
        });

        Sharpfy.Run("calculate_discount_unknown_throws", () =>
        {
            Sharpfy.AssertThrows<ArgumentException>(() => PatternOps.CalculateDiscount("not a customer"), "unknown type throws");
        });

        Sharpfy.Run("traffic_light", () =>
        {
            Sharpfy.AssertEq(PatternOps.TrafficLight("green"), "go", "green means go");
            Sharpfy.AssertEq(PatternOps.TrafficLight("yellow"), "caution", "yellow means caution");
            Sharpfy.AssertEq(PatternOps.TrafficLight("red"), "stop", "red means stop");
            Sharpfy.AssertThrows<ArgumentException>(() => PatternOps.TrafficLight("blue"), "invalid color throws");
        });

        Sharpfy.Report();
    }
}
