using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal interface IWorldCondition
    {
        bool IsMet(WorldState state);
    }
}
