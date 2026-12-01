using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class EnergyClockRule : IClockRule
    {
        public void Apply(WorldState state, ClockContext context)
        {
            float rate = context.Idle ? context.Balance.IdleEnergyDrainPerSecond : context.Balance.EnergyDrainPerSecond;
            state.Energy -= rate * context.Delta;
            if (state.Energy <= 0f && state.FoodReserve > 0)
            {
                state.FoodReserve -= 1;
                state.Energy = context.Balance.ReserveEnergyRestore;
            }
            if (state.Energy < 0f) state.Energy = 0f;
            if (state.Energy > 100f) state.Energy = 100f;
        }
    }
}
