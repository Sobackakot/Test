using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class HungerCrossedMessageRule : IClockMessageRule
    {
        public string TryMessage(WorldState state, ClockContext context)
        {
            if (context.HungerWasFine && state.Hunger > context.Balance.EatHungerThreshold)
                return "Голод перешёл порог";
            return null;
        }
    }
}
