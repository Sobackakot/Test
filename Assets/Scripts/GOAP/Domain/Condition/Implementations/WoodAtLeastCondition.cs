using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class WoodAtLeastCondition : IWorldCondition
    {
        private readonly int _amount;

        public WoodAtLeastCondition(int amount)
        {
            _amount = amount;
        }

        public bool IsMet(WorldState state)
        {
            return state.Wood >= _amount;
        }
    }
}
