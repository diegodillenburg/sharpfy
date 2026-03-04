using System;

class Program
{
    static int _updateCount = 0;

    class CounterComponent : Component
    {
        public override void Update() => _updateCount++;
    }

    static void Main()
    {
        Sharpfy.Run("add_and_get_component", () =>
        {
            var entity = new Entity("Player");
            var health = entity.AddComponent<HealthComponent>();

            Sharpfy.AssertNotNull(health, "AddComponent returns the component");
            Sharpfy.AssertEq(health.Health, 100, "HealthComponent starts at 100");
            Sharpfy.AssertEq(health.Entity.Name, "Player", "component references its entity");
        });

        Sharpfy.Run("get_component_returns_null_when_missing", () =>
        {
            var entity = new Entity("Empty");
            var health = entity.GetComponent<HealthComponent>();

            Sharpfy.AssertNull(health, "returns null when component not attached");
        });

        Sharpfy.Run("remove_component", () =>
        {
            var entity = new Entity("Player");
            entity.AddComponent<HealthComponent>();
            bool removed = entity.RemoveComponent<HealthComponent>();

            Sharpfy.AssertTrue(removed, "RemoveComponent returns true");
            Sharpfy.AssertNull(entity.GetComponent<HealthComponent>(), "component is gone after removal");
        });

        Sharpfy.Run("remove_missing_component_returns_false", () =>
        {
            var entity = new Entity("Player");
            bool removed = entity.RemoveComponent<HealthComponent>();

            Sharpfy.AssertFalse(removed, "returns false when component not found");
        });

        Sharpfy.Run("entity_update_calls_component_update", () =>
        {
            _updateCount = 0;
            var entity = new Entity("Player");
            entity.AddComponent<CounterComponent>();
            entity.Update();
            entity.Update();

            Sharpfy.AssertEq(_updateCount, 2, "Update called twice on component");
        });

        Sharpfy.Run("health_take_damage", () =>
        {
            var entity = new Entity("Player");
            var health = entity.AddComponent<HealthComponent>();
            health.TakeDamage(30);

            Sharpfy.AssertEq(health.Health, 70, "100 - 30 = 70");

            health.TakeDamage(200);

            Sharpfy.AssertEq(health.Health, 0, "health clamps to 0");
        });

        Sharpfy.Run("health_heal", () =>
        {
            var entity = new Entity("Player");
            var health = entity.AddComponent<HealthComponent>();
            health.TakeDamage(50);
            health.Heal(20);

            Sharpfy.AssertEq(health.Health, 70, "50 + 20 = 70");

            health.Heal(999);

            Sharpfy.AssertEq(health.Health, 100, "health clamps to 100");
        });

        Sharpfy.Run("on_attach_and_on_detach_lifecycle", () =>
        {
            var entity = new Entity("Player");
            var health = entity.AddComponent<HealthComponent>();

            Sharpfy.AssertEq(health.Health, 100, "OnAttach sets health to 100");

            entity.RemoveComponent<HealthComponent>();
            var gone = entity.GetComponent<HealthComponent>();

            Sharpfy.AssertNull(gone, "OnDetach ran and component removed");
        });

        Sharpfy.Report();
    }
}
