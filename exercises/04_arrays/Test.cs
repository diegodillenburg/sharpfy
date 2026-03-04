using System;
using System.Linq;

public class Program
{
    public static void Main()
    {
        Sharpfy.Run("Sum of array elements", () =>
        {
            var result = Arrays.Sum(new[] { 1, 2, 3, 4, 5 });

            Sharpfy.AssertEq(result, 15, "Sum([1,2,3,4,5])");
        });

        Sharpfy.Run("Sum of empty array", () =>
        {
            var result = Arrays.Sum(new int[] { });

            Sharpfy.AssertEq(result, 0, "Sum([]) = 0");
        });

        Sharpfy.Run("Sum with negative numbers", () =>
        {
            var result = Arrays.Sum(new[] { -1, -2, 3 });

            Sharpfy.AssertEq(result, 0, "Sum([-1,-2,3]) = 0");
        });

        Sharpfy.Run("FindMax in array", () =>
        {
            var result = Arrays.FindMax(new[] { 3, 1, 4, 1, 5, 9 });

            Sharpfy.AssertEq(result, 9, "FindMax([3,1,4,1,5,9])");
        });

        Sharpfy.Run("FindMax with negative numbers", () =>
        {
            var result = Arrays.FindMax(new[] { -5, -1, -3 });

            Sharpfy.AssertEq(result, -1, "FindMax([-5,-1,-3])");
        });

        Sharpfy.Run("FindMax throws on empty array", () =>
        {
            Sharpfy.AssertThrows<ArgumentException>(
                () => Arrays.FindMax(new int[] { }),
                "FindMax([]) throws ArgumentException"
            );
        });

        Sharpfy.Run("RemoveDuplicates preserves order", () =>
        {
            var result = Arrays.RemoveDuplicates(new[] { 3, 1, 2, 1, 3, 4 });

            Sharpfy.AssertTrue(result.SequenceEqual(new[] { 3, 1, 2, 4 }), "RemoveDuplicates([3,1,2,1,3,4])");
        });

        Sharpfy.Run("RemoveDuplicates no duplicates", () =>
        {
            var result = Arrays.RemoveDuplicates(new[] { 1, 2, 3 });

            Sharpfy.AssertTrue(result.SequenceEqual(new[] { 1, 2, 3 }), "RemoveDuplicates([1,2,3]) unchanged");
        });

        Sharpfy.Run("Rotate left by 2", () =>
        {
            var result = Arrays.Rotate(new[] { 1, 2, 3, 4, 5 }, 2);

            Sharpfy.AssertTrue(result.SequenceEqual(new[] { 3, 4, 5, 1, 2 }), "Rotate([1,2,3,4,5], 2)");
        });

        Sharpfy.Run("Rotate by array length returns same order", () =>
        {
            var result = Arrays.Rotate(new[] { 1, 2, 3 }, 3);

            Sharpfy.AssertTrue(result.SequenceEqual(new[] { 1, 2, 3 }), "Rotate([1,2,3], 3) unchanged");
        });

        Sharpfy.Run("Rotate by zero returns same order", () =>
        {
            var result = Arrays.Rotate(new[] { 1, 2, 3 }, 0);

            Sharpfy.AssertTrue(result.SequenceEqual(new[] { 1, 2, 3 }), "Rotate([1,2,3], 0) unchanged");
        });

        Sharpfy.Report();
    }
}
