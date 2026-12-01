using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal interface IClockMessageRule
    {
        string TryMessage(WorldState state, ClockContext context);
    }
}
