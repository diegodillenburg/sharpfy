using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("constructor_sets_components", () =>
        {
            var v = new Vector2(3f, 4f);

            Sharpfy.AssertEq(v.X, 3f, "X is 3");
            Sharpfy.AssertEq(v.Y, 4f, "Y is 4");
        });

        Sharpfy.Run("magnitude", () =>
        {
            var v = new Vector2(3f, 4f);

            Sharpfy.AssertEq(v.Magnitude(), 5f, "magnitude of (3,4) is 5");
            Sharpfy.AssertEq(new Vector2(0f, 0f).Magnitude(), 0f, "magnitude of (0,0) is 0");
        });

        Sharpfy.Run("add_static", () =>
        {
            var a = new Vector2(1f, 2f);
            var b = new Vector2(3f, 4f);

            var result = Vector2.Add(a, b);

            Sharpfy.AssertEq(result.X, 4f, "add X = 4");
            Sharpfy.AssertEq(result.Y, 6f, "add Y = 6");
        });

        Sharpfy.Run("distance", () =>
        {
            var a = new Vector2(0f, 0f);
            var b = new Vector2(3f, 4f);

            Sharpfy.AssertEq(Vector2.Distance(a, b), 5f, "distance from origin to (3,4) is 5");
            Sharpfy.AssertEq(Vector2.Distance(a, a), 0f, "distance to self is 0");
        });

        Sharpfy.Run("dot_product", () =>
        {
            var a = new Vector2(1f, 0f);
            var b = new Vector2(0f, 1f);

            Sharpfy.AssertEq(Vector2.Dot(a, b), 0f, "perpendicular vectors have dot product 0");
            Sharpfy.AssertEq(Vector2.Dot(new Vector2(2f, 3f), new Vector2(4f, 5f)), 23f, "dot product of (2,3).(4,5) = 23");
        });

        Sharpfy.Run("operator_plus", () =>
        {
            var a = new Vector2(1f, 2f);
            var b = new Vector2(3f, 4f);

            var result = a + b;

            Sharpfy.AssertEq(result.X, 4f, "operator+ X = 4");
            Sharpfy.AssertEq(result.Y, 6f, "operator+ Y = 6");
        });

        Sharpfy.Run("operator_equality", () =>
        {
            var a = new Vector2(1f, 2f);
            var b = new Vector2(1f, 2f);
            var c = new Vector2(3f, 4f);

            Sharpfy.AssertTrue(a == b, "equal vectors are ==");
            Sharpfy.AssertFalse(a == c, "different vectors are not ==");
            Sharpfy.AssertTrue(a != c, "different vectors are !=");
        });

        Sharpfy.Run("value_type_semantics", () =>
        {
            var original = new Vector2(1f, 2f);
            var copy = original;

            Sharpfy.AssertTrue(original == copy, "copy equals original");
            Sharpfy.AssertTrue(original.Equals(copy), "Equals confirms equality");
        });

        Sharpfy.Report();
    }
}
