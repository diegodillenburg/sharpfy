using System;
using System.Collections.Generic;
using System.Linq;

public abstract class Component
{
    // TODO: Property that references the owning entity (get/internal set).
    public Entity Entity
    {
        get => throw new NotImplementedException();
        internal set => throw new NotImplementedException();
    }

    // TODO: Called each frame by the entity. Override in subclasses.
    public virtual void Update() { }

    // TODO: Called when this component is added to an entity.
    public virtual void OnAttach() { }

    // TODO: Called when this component is removed from an entity.
    public virtual void OnDetach() { }
}

public class Entity
{
    public string Name { get; }

    public Entity(string name)
    {
        Name = name;
    }

    // TODO: Create and attach a component of type T. Call OnAttach(). Return it.
    public T AddComponent<T>() where T : Component, new()
    {
        throw new NotImplementedException();
    }

    // TODO: Return the first component of type T, or null if not found.
    public T? GetComponent<T>() where T : Component
    {
        throw new NotImplementedException();
    }

    // TODO: Remove the component of type T. Call OnDetach(). Return true if removed.
    public bool RemoveComponent<T>() where T : Component
    {
        throw new NotImplementedException();
    }

    // TODO: Call Update() on all attached components.
    public void Update()
    {
        throw new NotImplementedException();
    }
}

public class HealthComponent : Component
{
    // TODO: Health property, default 100, clamped between 0 and 100.
    public int Health { get; private set; }

    // TODO: Reduce health by amount, minimum 0.
    public void TakeDamage(int amount)
    {
        throw new NotImplementedException();
    }

    // TODO: Increase health by amount, maximum 100.
    public void Heal(int amount)
    {
        throw new NotImplementedException();
    }

    // TODO: Set Health to 100 when attached.
    public override void OnAttach()
    {
        throw new NotImplementedException();
    }
}
