using System;
using System.Collections.Generic;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class Entity
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Health { get; set; } = 100;
}

public class MoveCommand : ICommand
{
    private readonly Entity _entity;
    private readonly int _dx;
    private readonly int _dy;

    public MoveCommand(Entity entity, int dx, int dy)
    {
        _entity = entity;
        _dx = dx;
        _dy = dy;
    }

    // TODO: Add dx/dy to the entity's X/Y.
    public void Execute()
    {
        throw new NotImplementedException();
    }

    // TODO: Subtract dx/dy from the entity's X/Y.
    public void Undo()
    {
        throw new NotImplementedException();
    }
}

public class AttackCommand : ICommand
{
    private readonly Entity _entity;
    private readonly Entity _target;
    private readonly int _damage;

    public AttackCommand(Entity entity, Entity target, int damage)
    {
        _entity = entity;
        _target = target;
        _damage = damage;
    }

    // TODO: Subtract damage from target's Health.
    public void Execute()
    {
        throw new NotImplementedException();
    }

    // TODO: Add damage back to target's Health.
    public void Undo()
    {
        throw new NotImplementedException();
    }
}

public class CommandHistory
{
    // TODO: Property that returns true if there are commands to undo.
    public bool CanUndo
    {
        get { throw new NotImplementedException(); }
    }

    // TODO: Property that returns true if there are commands to redo.
    public bool CanRedo
    {
        get { throw new NotImplementedException(); }
    }

    // TODO: Execute the command, push to undo stack, clear redo stack.
    public void Execute(ICommand cmd)
    {
        throw new NotImplementedException();
    }

    // TODO: Undo the last command, move it to the redo stack.
    public void Undo()
    {
        throw new NotImplementedException();
    }

    // TODO: Redo the last undone command, move it back to the undo stack.
    public void Redo()
    {
        throw new NotImplementedException();
    }
}
