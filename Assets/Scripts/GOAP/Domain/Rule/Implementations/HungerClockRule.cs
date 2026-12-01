using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class HungerClockRule : IClockRule
    {
        public void Apply(WorldState state, ClockContext context)
        {
            float rate = context.Idle
                ? context.Balance.HungerDrainPerSecond * context.Balance.HungerIdleMultiplier
                : context.Balance.HungerDrainPerSecond;
            state.Hunger += rate * context.Delta;
            if (state.Hunger > 100f) state.Hunger = 100f;
        }
    }
}
