using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal interface IClockRule
    {
        void Apply(WorldState state, ClockContext context);
    }
}
