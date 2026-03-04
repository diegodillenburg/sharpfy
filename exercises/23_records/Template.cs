using System;

public record Point(double X, double Y)
{
    // TODO: Return the Euclidean distance to other.
    public double DistanceTo(Point other)
    {
        throw new NotImplementedException();
    }
}

public record Person(string Name, int Age);

public record struct Color(byte R, byte G, byte B)
{
    // TODO: Return hex string like "#FF8800" (uppercase, zero-padded).
    public string ToHex()
    {
        throw new NotImplementedException();
    }
}

public static class RecordOps
{
    // TODO: Return a new Person with the updated name using a with expression.
    public static Person Rename(Person p, string newName)
    {
        throw new NotImplementedException();
    }

    // TODO: Return true if a and b are equal by value.
    public static bool AreEqual(Person a, Person b)
    {
        throw new NotImplementedException();
    }
}
