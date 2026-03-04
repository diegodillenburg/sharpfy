using System;

public abstract class Shape
{
    // TODO: Return the area of the shape.
    public abstract double Area();

    // TODO: Return "Shape: {type}" where {type} is the concrete class name.
    public virtual string Describe()
    {
        throw new NotImplementedException();
    }
}

public class Circle : Shape
{
    public double Radius { get; }

    // TODO: Initialize circle with radius.
    public Circle(double radius)
    {
        throw new NotImplementedException();
    }

    // TODO: Return Math.PI * radius * radius.
    public override double Area()
    {
        throw new NotImplementedException();
    }

    // TODO: Return "Circle: radius={radius}".
    public override string Describe()
    {
        throw new NotImplementedException();
    }
}

public class Rectangle : Shape
{
    public double Width { get; }
    public double Height { get; }

    // TODO: Initialize rectangle with width and height.
    public Rectangle(double width, double height)
    {
        throw new NotImplementedException();
    }

    // TODO: Return width * height.
    public override double Area()
    {
        throw new NotImplementedException();
    }

    // TODO: Return "Rectangle: {width}x{height}".
    public override string Describe()
    {
        throw new NotImplementedException();
    }
}

public class Square : Rectangle
{
    // TODO: Initialize square with side, passing side for both width and height.
    public Square(double side) : base(side, side)
    {
        throw new NotImplementedException();
    }
}

public sealed class FinalShape : Shape
{
    // TODO: Return 0.
    public override double Area()
    {
        throw new NotImplementedException();
    }
}
