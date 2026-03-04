using System;

public readonly struct Vector2
{
    public float X { get; }
    public float Y { get; }

    // TODO: Initialize vector with x and y components.
    public Vector2(float x, float y)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the length of the vector: sqrt(X*X + Y*Y).
    public float Magnitude()
    {
        throw new NotImplementedException();
    }

    // TODO: Return a new Vector2 with summed components.
    public static Vector2 Add(Vector2 a, Vector2 b)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the Euclidean distance between two vectors.
    public static float Distance(Vector2 a, Vector2 b)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the dot product: a.X*b.X + a.Y*b.Y.
    public static float Dot(Vector2 a, Vector2 b)
    {
        throw new NotImplementedException();
    }

    public static Vector2 operator +(Vector2 a, Vector2 b) => Add(a, b);

    public static bool operator ==(Vector2 a, Vector2 b)
        => a.X == b.X && a.Y == b.Y;

    public static bool operator !=(Vector2 a, Vector2 b)
        => !(a == b);

    public override bool Equals(object? obj)
        => obj is Vector2 other && this == other;

    public override int GetHashCode()
        => HashCode.Combine(X, Y);

    public override string ToString() => $"({X}, {Y})";
}
