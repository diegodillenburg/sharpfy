using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("dog_speak", () =>
        {
            var dog = new Dog("Rex");

            Sharpfy.AssertEq(dog.Speak(), "Woof", "dog says Woof");
            Sharpfy.AssertEq(dog.Name, "Rex", "dog name is Rex");
        });

        Sharpfy.Run("cat_speak", () =>
        {
            var cat = new Cat("Whiskers");

            Sharpfy.AssertEq(cat.Speak(), "Meow", "cat says Meow");
        });

        Sharpfy.Run("duck_speak", () =>
        {
            var duck = new Duck("Donald");

            Sharpfy.AssertEq(duck.Speak(), "Quack", "duck says Quack");
        });

        Sharpfy.Run("to_string_override", () =>
        {
            var dog = new Dog("Buddy");

            Sharpfy.AssertEq(dog.ToString(), "Buddy says Woof", "ToString format");
        });

        Sharpfy.Run("make_them_speak", () =>
        {
            Animal[] animals = { new Dog("Rex"), new Cat("Whiskers"), new Duck("Donald") };

            string[] sounds = Animal.MakeThemSpeak(animals);

            Sharpfy.AssertEq(sounds.Length, 3, "three sounds returned");
            Sharpfy.AssertEq(sounds[0], "Woof", "first sound is Woof");
            Sharpfy.AssertEq(sounds[1], "Meow", "second sound is Meow");
            Sharpfy.AssertEq(sounds[2], "Quack", "third sound is Quack");
        });

        Sharpfy.Run("get_dog_name", () =>
        {
            Animal dog = new Dog("Rex");
            Animal cat = new Cat("Whiskers");

            Sharpfy.AssertEq(Animal.GetDogName(dog), "Rex", "returns dog name");
            Sharpfy.AssertNull(Animal.GetDogName(cat), "returns null for non-dog");
        });

        Sharpfy.Run("count_by_type", () =>
        {
            Animal[] animals = { new Dog("A"), new Cat("B"), new Dog("C"), new Duck("D"), new Dog("E") };

            Sharpfy.AssertEq(Animal.CountByType<Dog>(animals), 3, "three dogs");
            Sharpfy.AssertEq(Animal.CountByType<Cat>(animals), 1, "one cat");
            Sharpfy.AssertEq(Animal.CountByType<Duck>(animals), 1, "one duck");
        });

        Sharpfy.Run("polymorphic_behavior", () =>
        {
            Animal a = new Dog("Fido");

            Sharpfy.AssertEq(a.Speak(), "Woof", "polymorphic dispatch calls Dog.Speak");
            Sharpfy.AssertTrue(a is Dog, "is Dog returns true");
            Sharpfy.AssertFalse(a is Cat, "is Cat returns false");
        });

        Sharpfy.Report();
    }
}
