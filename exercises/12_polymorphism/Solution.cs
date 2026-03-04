using System;
using System.Linq;

public abstract class Animal
{
    public string Name { get; }

    // TODO: Initialize animal with name.
    protected Animal(string name)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the sound this animal makes.
    public abstract string Speak();

    // TODO: Return "{Name} says {Speak()}".
    public override string ToString()
    {
        throw new NotImplementedException();
    }

    // TODO: Return an array of Speak() results for each animal.
    public static string[] MakeThemSpeak(Animal[] animals)
    {
        throw new NotImplementedException();
    }

    // TODO: Return the dog's name if animal is a Dog, otherwise null. Use "is" pattern.
    public static string? GetDogName(Animal animal)
    {
        throw new NotImplementedException();
    }

    // TODO: Count how many animals in the array are of type T.
    public static int CountByType<T>(Animal[] animals) where T : Animal
    {
        throw new NotImplementedException();
    }
}

public class Dog : Animal
{
    // TODO: Initialize dog with name.
    public Dog(string name) : base(name)
    {
        throw new NotImplementedException();
    }

    // TODO: Return "Woof".
    public override string Speak()
    {
        throw new NotImplementedException();
    }
}

public class Cat : Animal
{
    // TODO: Initialize cat with name.
    public Cat(string name) : base(name)
    {
        throw new NotImplementedException();
    }

    // TODO: Return "Meow".
    public override string Speak()
    {
        throw new NotImplementedException();
    }
}

public class Duck : Animal
{
    // TODO: Initialize duck with name.
    public Duck(string name) : base(name)
    {
        throw new NotImplementedException();
    }

    // TODO: Return "Quack".
    public override string Speak()
    {
        throw new NotImplementedException();
    }
}
