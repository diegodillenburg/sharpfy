using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("weapon_data_create", () =>
        {
            var sword = WeaponData.Create("Sword", 25, 1.5f, 1.0f);

            Sharpfy.AssertEq(sword.Name, "Sword", "name is Sword");
            Sharpfy.AssertEq(sword.Damage, 25, "damage is 25");
            Sharpfy.AssertEq(sword.Range, 1.5f, "range is 1.5");
            Sharpfy.AssertEq(sword.AttackSpeed, 1.0f, "attack speed is 1.0");
        });

        Sharpfy.Run("weapon_data_constructor", () =>
        {
            var bow = new WeaponData("Bow", 15, 20.0f, 0.5f);

            Sharpfy.AssertEq(bow.Name, "Bow", "name is Bow");
            Sharpfy.AssertEq(bow.Damage, 15, "damage is 15");
            Sharpfy.AssertEq(bow.Range, 20.0f, "range is 20.0");
            Sharpfy.AssertEq(bow.AttackSpeed, 0.5f, "attack speed is 0.5");
        });

        Sharpfy.Run("registry_register_and_get", () =>
        {
            var registry = new DataAssetRegistry();
            var sword = WeaponData.Create("Sword", 25, 1.5f, 1.0f);
            registry.Register(sword);

            var result = registry.Get<WeaponData>("Sword");

            Sharpfy.AssertNotNull(result, "found Sword in registry");
            Sharpfy.AssertEq(result!.Damage, 25, "retrieved sword has correct damage");
        });

        Sharpfy.Run("registry_get_returns_null_for_missing", () =>
        {
            var registry = new DataAssetRegistry();

            var result = registry.Get<WeaponData>("NonExistent");

            Sharpfy.AssertNull(result, "returns null for missing asset");
        });

        Sharpfy.Run("registry_duplicate_name_throws", () =>
        {
            var registry = new DataAssetRegistry();
            var sword1 = WeaponData.Create("Sword", 25, 1.5f, 1.0f);
            var sword2 = WeaponData.Create("Sword", 30, 2.0f, 0.8f);
            registry.Register(sword1);

            Sharpfy.AssertThrows<ArgumentException>(
                () => registry.Register(sword2),
                "duplicate name throws ArgumentException"
            );
        });

        Sharpfy.Run("registry_get_all_by_type", () =>
        {
            var registry = new DataAssetRegistry();
            registry.Register(WeaponData.Create("Sword", 25, 1.5f, 1.0f));
            registry.Register(WeaponData.Create("Bow", 15, 20.0f, 0.5f));
            registry.Register(WeaponData.Create("Dagger", 10, 0.8f, 2.0f));

            var weapons = registry.GetAll<WeaponData>();

            Sharpfy.AssertEq(weapons.Length, 3, "registry contains 3 weapons");
        });

        Sharpfy.Run("registry_get_wrong_type_returns_null", () =>
        {
            var registry = new DataAssetRegistry();
            registry.Register(WeaponData.Create("Sword", 25, 1.5f, 1.0f));

            var result = registry.Get<WeaponData>("Sword");

            Sharpfy.AssertNotNull(result, "correct type returns the asset");
            Sharpfy.AssertEq(result!.Name, "Sword", "name matches");
        });

        Sharpfy.Run("registry_get_all_empty", () =>
        {
            var registry = new DataAssetRegistry();

            var weapons = registry.GetAll<WeaponData>();

            Sharpfy.AssertEq(weapons.Length, 0, "empty registry returns empty array");
        });

        Sharpfy.Report();
    }
}
