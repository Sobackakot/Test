using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class FireOutMessageRule : IClockMessageRule
    {
        public string TryMessage(WorldState state, ClockContext context)
        {
            if (context.FireWasLit && state.FireFuel <= 0f) return "Костёр погас";
            return null;
        }
    }
}
