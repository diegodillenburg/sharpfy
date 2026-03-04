using System;

public class Program
{
    public static void Main()
    {
        Sharpfy.Run("Add two positive numbers", () =>
        {
            var result = Variables.Add(3, 4);

            Sharpfy.AssertEq(result, 7, "Add(3, 4)");
        });

        Sharpfy.Run("Add with negative numbers", () =>
        {
            var result = Variables.Add(-5, 3);

            Sharpfy.AssertEq(result, -2, "Add(-5, 3)");
        });

        Sharpfy.Run("Add with zero", () =>
        {
            var result = Variables.Add(0, 0);

            Sharpfy.AssertEq(result, 0, "Add(0, 0)");
        });

        Sharpfy.Run("Swap exchanges values", () =>
        {
            int a = 10, b = 20;

            Variables.Swap(ref a, ref b);

            Sharpfy.AssertEq(a, 20, "a should be 20 after swap");
            Sharpfy.AssertEq(b, 10, "b should be 10 after swap");
        });

        Sharpfy.Run("Swap identical values", () =>
        {
            int a = 5, b = 5;

            Variables.Swap(ref a, ref b);

            Sharpfy.AssertEq(a, 5, "a stays 5 when swapping equal values");
            Sharpfy.AssertEq(b, 5, "b stays 5 when swapping equal values");
        });

        Sharpfy.Run("IsPositive with positive number", () =>
        {
            Sharpfy.AssertTrue(Variables.IsPositive(1), "1 is positive");
            Sharpfy.AssertTrue(Variables.IsPositive(100), "100 is positive");
        });

        Sharpfy.Run("IsPositive with zero and negative", () =>
        {
            Sharpfy.AssertFalse(Variables.IsPositive(0), "0 is not positive");
            Sharpfy.AssertFalse(Variables.IsPositive(-1), "-1 is not positive");
        });

        Sharpfy.Run("Circle area calculation", () =>
        {
            var c = new Circle { Radius = 1.0 };

            Sharpfy.AssertEq(Math.Round(c.Area(), 6), Math.Round(Math.PI, 6), "Circle(1).Area() = PI");
        });

        Sharpfy.Run("Circle area with radius 5", () =>
        {
            var c = new Circle { Radius = 5.0 };
            double expected = Math.PI * 25.0;

            Sharpfy.AssertEq(Math.Round(c.Area(), 6), Math.Round(expected, 6), "Circle(5).Area() = 25*PI");
        });

        Sharpfy.Report();
    }
}
