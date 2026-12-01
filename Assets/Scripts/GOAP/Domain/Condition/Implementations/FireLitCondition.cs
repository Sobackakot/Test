using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class FireLitCondition : IWorldCondition
    {
        public bool IsMet(WorldState state)
        {
            return state.FireFuel > 0f;
        }
    }
}
