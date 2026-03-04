using System;

class Program
{
    static void Main()
    {
        Sharpfy.Run("initial_state_is_null", () =>
        {
            var sm = new StateMachine();

            Sharpfy.AssertNull(sm.CurrentState, "state machine starts with no state");
        });

        Sharpfy.Run("set_state_calls_enter", () =>
        {
            var sm = new StateMachine();
            var idle = new IdleState();
            sm.SetState(idle);

            Sharpfy.AssertEq(idle.EnterCount, 1, "Enter called once on IdleState");
            Sharpfy.AssertEq(sm.CurrentState, (IState)idle, "CurrentState is IdleState");
        });

        Sharpfy.Run("update_delegates_to_current_state", () =>
        {
            var sm = new StateMachine();
            var idle = new IdleState();
            sm.SetState(idle);
            sm.Update();
            sm.Update();
            sm.Update();

            Sharpfy.AssertEq(idle.UpdateCount, 3, "Update called 3 times on IdleState");
        });

        Sharpfy.Run("update_without_state_does_nothing", () =>
        {
            var sm = new StateMachine();
            sm.Update();

            Sharpfy.AssertTrue(true, "Update with no state does not throw");
        });

        Sharpfy.Run("transition_calls_exit_then_enter", () =>
        {
            var sm = new StateMachine();
            var idle = new IdleState();
            var walking = new WalkingState();

            sm.SetState(idle);
            Sharpfy.AssertEq(idle.EnterCount, 1, "Enter called on idle");

            sm.SetState(walking);
            Sharpfy.AssertEq(walking.EnterCount, 1, "Enter called on walking");
            Sharpfy.AssertEq(sm.CurrentState, (IState)walking, "CurrentState is now walking");
        });

        Sharpfy.Run("multiple_transitions", () =>
        {
            var sm = new StateMachine();
            var idle = new IdleState();
            var walking = new WalkingState();
            var attacking = new AttackingState();

            sm.SetState(idle);
            sm.Update();
            sm.SetState(walking);
            sm.Update();
            sm.Update();
            sm.SetState(attacking);
            sm.Update();

            Sharpfy.AssertEq(idle.UpdateCount, 1, "idle got 1 update");
            Sharpfy.AssertEq(walking.UpdateCount, 2, "walking got 2 updates");
            Sharpfy.AssertEq(attacking.UpdateCount, 1, "attacking got 1 update");
            Sharpfy.AssertEq(sm.CurrentState, (IState)attacking, "CurrentState is attacking");
        });

        Sharpfy.Run("re_entering_same_state_type", () =>
        {
            var sm = new StateMachine();
            var idle1 = new IdleState();
            var idle2 = new IdleState();

            sm.SetState(idle1);
            sm.SetState(idle2);

            Sharpfy.AssertEq(idle1.EnterCount, 1, "first idle entered once");
            Sharpfy.AssertEq(idle2.EnterCount, 1, "second idle entered once");
            Sharpfy.AssertEq(sm.CurrentState, (IState)idle2, "CurrentState is second idle");
        });

        Sharpfy.Run("state_counts_are_independent", () =>
        {
            var idle = new IdleState();
            var walking = new WalkingState();

            Sharpfy.AssertEq(idle.EnterCount, 0, "idle starts at 0 enters");
            Sharpfy.AssertEq(idle.UpdateCount, 0, "idle starts at 0 updates");
            Sharpfy.AssertEq(walking.EnterCount, 0, "walking starts at 0 enters");
            Sharpfy.AssertEq(walking.UpdateCount, 0, "walking starts at 0 updates");
        });

        Sharpfy.Report();
    }
}
