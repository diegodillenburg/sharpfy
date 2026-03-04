using System;

public interface IMovable
{
    (double X, double Y) Position { get; }
    void Move(double dx, double dy);
}

public interface IResizable
{
    double Size { get; }
    void Resize(double factor);
}

public interface IDescribable
{
    string Describe() => "No description";
}

public class GameEntity : IMovable, IResizable, IDescribable
{
    public (double X, double Y) Position { get; private set; }
    public double Size { get; private set; }

    // TODO: Initialize entity with position (x, y) and size.
    public GameEntity(double x, double y, double size)
    {
        throw new NotImplementedException();
    }

    // TODO: Add dx to X and dy to Y.
    public void Move(double dx, double dy)
    {
        throw new NotImplementedException();
    }

    // TODO: Multiply size by factor. Throw ArgumentException if factor <= 0.
    public void Resize(double factor)
    {
        throw new NotImplementedException();
    }

    // TODO: Return "Entity at ({X}, {Y}) size={Size}".
    public string Describe()
    {
        throw new NotImplementedException();
    }
}
