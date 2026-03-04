using System;
using System.Collections.Generic;
using System.Linq;

public abstract class DataAsset
{
    // TODO: Property that returns the asset's name.
    public string Name
    {
        get { throw new NotImplementedException(); }
    }

    // TODO: Constructor that sets the name.
    protected DataAsset(string name)
    {
        throw new NotImplementedException();
    }
}

public class WeaponData : DataAsset
{
    public int Damage { get; }
    public float Range { get; }
    public float AttackSpeed { get; }

    // TODO: Constructor that sets name, damage, range, and attack speed.
    public WeaponData(string name, int damage, float range, float attackSpeed)
        : base(name)
    {
        throw new NotImplementedException();
    }

    // TODO: Static factory method that creates a new WeaponData.
    public static WeaponData Create(string name, int damage, float range, float attackSpeed)
    {
        throw new NotImplementedException();
    }
}

public class DataAssetRegistry
{
    // TODO: Register a DataAsset. Throw ArgumentException if name already exists.
    public void Register(DataAsset asset)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the asset cast to T by name, or null if not found or wrong type.
    public T? Get<T>(string name) where T : DataAsset
    {
        throw new NotImplementedException();
    }

    // TODO: Return all registered assets of type T as an array.
    public T[] GetAll<T>() where T : DataAsset
    {
        throw new NotImplementedException();
    }
}
