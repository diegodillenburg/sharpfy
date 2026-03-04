using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("circle_area", () =>
        {
            var c = new Circle(5.0);

            Sharpfy.AssertEq(Math.Round(c.Area(), 6), Math.Round(Math.PI * 25, 6), "area of circle with radius 5");
        });

        Sharpfy.Run("circle_describe", () =>
        {
            var c = new Circle(3.0);

            Sharpfy.AssertEq(c.Describe(), "Circle: radius=3", "circle describe");
        });

        Sharpfy.Run("rectangle_area", () =>
        {
            var r = new Rectangle(4.0, 6.0);

            Sharpfy.AssertEq(r.Area(), 24.0, "area of 4x6 rectangle");
        });

        Sharpfy.Run("rectangle_describe", () =>
        {
            var r = new Rectangle(4.0, 6.0);

            Sharpfy.AssertEq(r.Describe(), "Rectangle: 4x6", "rectangle describe");
        });

        Sharpfy.Run("square_inherits_rectangle", () =>
        {
            var s = new Square(5.0);

            Sharpfy.AssertEq(s.Area(), 25.0, "square area is side*side");
            Sharpfy.AssertEq(s.Width, 5.0, "square width equals side");
            Sharpfy.AssertEq(s.Height, 5.0, "square height equals side");
            Sharpfy.AssertTrue(s is Rectangle, "square is a Rectangle");
            Sharpfy.AssertTrue(s is Shape, "square is a Shape");
        });

        Sharpfy.Run("shape_default_describe", () =>
        {
            var f = new FinalShape();

            Sharpfy.AssertEq(f.Describe(), "Shape: FinalShape", "default describe uses class name");
        });

        Sharpfy.Run("final_shape_area", () =>
        {
            var f = new FinalShape();

            Sharpfy.AssertEq(f.Area(), 0.0, "FinalShape area is 0");
        });

        Sharpfy.Run("polymorphic_array", () =>
        {
            Shape[] shapes = { new Circle(1.0), new Rectangle(2.0, 3.0), new Square(4.0) };

            Sharpfy.AssertEq(Math.Round(shapes[0].Area(), 6), Math.Round(Math.PI, 6), "circle area via Shape reference");
            Sharpfy.AssertEq(shapes[1].Area(), 6.0, "rectangle area via Shape reference");
            Sharpfy.AssertEq(shapes[2].Area(), 16.0, "square area via Shape reference");
        });

        Sharpfy.Report();
    }
}
