using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("move_command_execute", () =>
        {
            var entity = new Entity();
            var cmd = new MoveCommand(entity, 3, 5);
            cmd.Execute();

            Sharpfy.AssertEq(entity.X, 3, "X moved to 3");
            Sharpfy.AssertEq(entity.Y, 5, "Y moved to 5");
        });

        Sharpfy.Run("move_command_undo", () =>
        {
            var entity = new Entity();
            var cmd = new MoveCommand(entity, 3, 5);
            cmd.Execute();
            cmd.Undo();

            Sharpfy.AssertEq(entity.X, 0, "X back to 0");
            Sharpfy.AssertEq(entity.Y, 0, "Y back to 0");
        });

        Sharpfy.Run("attack_command_execute_and_undo", () =>
        {
            var attacker = new Entity();
            var target = new Entity();
            var cmd = new AttackCommand(attacker, target, 30);
            cmd.Execute();

            Sharpfy.AssertEq(target.Health, 70, "target health reduced to 70");

            cmd.Undo();

            Sharpfy.AssertEq(target.Health, 100, "target health restored to 100");
        });

        Sharpfy.Run("history_execute_and_undo", () =>
        {
            var history = new CommandHistory();
            var entity = new Entity();
            history.Execute(new MoveCommand(entity, 10, 0));
            history.Execute(new MoveCommand(entity, 0, 5));

            Sharpfy.AssertEq(entity.X, 10, "X is 10 after two moves");
            Sharpfy.AssertEq(entity.Y, 5, "Y is 5 after two moves");
            Sharpfy.AssertTrue(history.CanUndo, "can undo after executions");

            history.Undo();

            Sharpfy.AssertEq(entity.X, 10, "X still 10 after undoing second move");
            Sharpfy.AssertEq(entity.Y, 0, "Y back to 0 after undo");
        });

        Sharpfy.Run("history_redo", () =>
        {
            var history = new CommandHistory();
            var entity = new Entity();
            history.Execute(new MoveCommand(entity, 5, 5));
            history.Undo();

            Sharpfy.AssertTrue(history.CanRedo, "can redo after undo");

            history.Redo();

            Sharpfy.AssertEq(entity.X, 5, "X restored to 5 after redo");
            Sharpfy.AssertEq(entity.Y, 5, "Y restored to 5 after redo");
            Sharpfy.AssertFalse(history.CanRedo, "cannot redo after redoing all");
        });

        Sharpfy.Run("new_execute_clears_redo_stack", () =>
        {
            var history = new CommandHistory();
            var entity = new Entity();
            history.Execute(new MoveCommand(entity, 5, 0));
            history.Execute(new MoveCommand(entity, 0, 5));
            history.Undo();

            Sharpfy.AssertTrue(history.CanRedo, "can redo before new execute");

            history.Execute(new MoveCommand(entity, 10, 0));

            Sharpfy.AssertFalse(history.CanRedo, "redo cleared after new execute");
            Sharpfy.AssertEq(entity.X, 15, "X is 5 + 10 = 15");
        });

        Sharpfy.Run("history_empty_state", () =>
        {
            var history = new CommandHistory();

            Sharpfy.AssertFalse(history.CanUndo, "cannot undo with empty history");
            Sharpfy.AssertFalse(history.CanRedo, "cannot redo with empty history");
        });

        Sharpfy.Run("multiple_undo_redo_sequence", () =>
        {
            var history = new CommandHistory();
            var entity = new Entity();
            history.Execute(new MoveCommand(entity, 1, 0));
            history.Execute(new MoveCommand(entity, 2, 0));
            history.Execute(new MoveCommand(entity, 3, 0));

            Sharpfy.AssertEq(entity.X, 6, "X is 1+2+3=6");

            history.Undo();
            history.Undo();

            Sharpfy.AssertEq(entity.X, 1, "X is 1 after undoing last two");

            history.Redo();

            Sharpfy.AssertEq(entity.X, 3, "X is 1+2=3 after one redo");
        });

        Sharpfy.Report();
    }
}
