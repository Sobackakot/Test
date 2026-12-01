using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class FireClockRule : IClockRule
    {
        public void Apply(WorldState state, ClockContext context)
        {
            if (state.FireFuel <= 0f) return;
            state.FireFuel -= context.Balance.FireDrainPerSecond * context.Delta;
            if (state.FireFuel < 0f) state.FireFuel = 0f;
        }
    }
}
