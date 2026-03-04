using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("point_distance_to", () =>
        {
            var a = new Point(0, 0);
            var b = new Point(3, 4);

            Sharpfy.AssertEq(a.DistanceTo(b), 5.0, "distance from origin to (3,4) is 5");
        });

        Sharpfy.Run("point_distance_to_same", () =>
        {
            var p = new Point(7, 11);

            Sharpfy.AssertEq(p.DistanceTo(p), 0.0, "distance to self is 0");
        });

        Sharpfy.Run("point_value_equality", () =>
        {
            var a = new Point(1.5, 2.5);
            var b = new Point(1.5, 2.5);

            Sharpfy.AssertTrue(a == b, "points with same values are equal");
        });

        Sharpfy.Run("person_record", () =>
        {
            var p = new Person("Alice", 30);

            Sharpfy.AssertEq(p.Name, "Alice", "name is Alice");
            Sharpfy.AssertEq(p.Age, 30, "age is 30");
        });

        Sharpfy.Run("rename_with_expression", () =>
        {
            var original = new Person("Alice", 30);
            var renamed = RecordOps.Rename(original, "Bob");

            Sharpfy.AssertEq(renamed.Name, "Bob", "renamed to Bob");
            Sharpfy.AssertEq(renamed.Age, 30, "age preserved");
            Sharpfy.AssertEq(original.Name, "Alice", "original unchanged");
        });

        Sharpfy.Run("color_to_hex", () =>
        {
            var white = new Color(255, 255, 255);
            var black = new Color(0, 0, 0);
            var custom = new Color(255, 136, 0);

            Sharpfy.AssertEq(white.ToHex(), "#FFFFFF", "white is #FFFFFF");
            Sharpfy.AssertEq(black.ToHex(), "#000000", "black is #000000");
            Sharpfy.AssertEq(custom.ToHex(), "#FF8800", "custom is #FF8800");
        });

        Sharpfy.Run("are_equal_same_values", () =>
        {
            var a = new Person("Alice", 30);
            var b = new Person("Alice", 30);

            Sharpfy.AssertTrue(RecordOps.AreEqual(a, b), "same values are equal");
        });

        Sharpfy.Run("are_equal_different_values", () =>
        {
            var a = new Person("Alice", 30);
            var b = new Person("Bob", 30);

            Sharpfy.AssertFalse(RecordOps.AreEqual(a, b), "different names are not equal");
        });

        Sharpfy.Report();
    }
}
