using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class ThirstCrossedMessageRule : IClockMessageRule
    {
        public string TryMessage(WorldState state, ClockContext context)
        {
            if (context.ThirstWasFine && state.Thirst > context.Balance.DrinkThirstThreshold)
                return "Жажда перешла порог";
            return null;
        }
    }
}
