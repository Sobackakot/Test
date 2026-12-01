using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class ThirstClockRule : IClockRule
    {
        public void Apply(WorldState state, ClockContext context)
        {
            float rate = context.Idle ? context.Balance.ThirstIdlePerSecond : context.Balance.ThirstDrainPerSecond;
            state.Thirst += rate * context.Delta;
            if (state.Thirst > 100f) state.Thirst = 100f;
        }
    }
}
