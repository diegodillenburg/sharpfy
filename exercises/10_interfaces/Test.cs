using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("constructor_sets_state", () =>
        {
            var e = new GameEntity(1.0, 2.0, 10.0);

            Sharpfy.AssertEq(e.Position, (1.0, 2.0), "position is (1, 2)");
            Sharpfy.AssertEq(e.Size, 10.0, "size is 10");
        });

        Sharpfy.Run("move_updates_position", () =>
        {
            var e = new GameEntity(0.0, 0.0, 5.0);
            e.Move(3.0, 4.0);

            Sharpfy.AssertEq(e.Position, (3.0, 4.0), "position after move is (3, 4)");
        });

        Sharpfy.Run("move_accumulates", () =>
        {
            var e = new GameEntity(1.0, 1.0, 5.0);
            e.Move(2.0, 3.0);
            e.Move(-1.0, 1.0);

            Sharpfy.AssertEq(e.Position, (2.0, 5.0), "position after two moves is (2, 5)");
        });

        Sharpfy.Run("resize_multiplies_size", () =>
        {
            var e = new GameEntity(0.0, 0.0, 10.0);
            e.Resize(2.0);

            Sharpfy.AssertEq(e.Size, 20.0, "size after 2x resize is 20");
        });

        Sharpfy.Run("resize_rejects_non_positive", () =>
        {
            var e = new GameEntity(0.0, 0.0, 10.0);

            Sharpfy.AssertThrows<ArgumentException>(() => e.Resize(0.0), "zero factor throws");
            Sharpfy.AssertThrows<ArgumentException>(() => e.Resize(-1.0), "negative factor throws");
        });

        Sharpfy.Run("describe_returns_formatted_string", () =>
        {
            var e = new GameEntity(3.0, 4.0, 8.0);

            Sharpfy.AssertEq(e.Describe(), "Entity at (3, 4) size=8", "describe format");
        });

        Sharpfy.Run("interface_reference_movable", () =>
        {
            IMovable m = new GameEntity(0.0, 0.0, 5.0);
            m.Move(1.0, 1.0);

            Sharpfy.AssertEq(m.Position, (1.0, 1.0), "move via IMovable reference");
        });

        Sharpfy.Run("default_interface_method", () =>
        {
            IDescribable d = new GameEntity(1.0, 2.0, 3.0);

            Sharpfy.AssertEq(d.Describe(), "Entity at (1, 2) size=3", "describe via IDescribable reference");
        });

        Sharpfy.Report();
    }
}
