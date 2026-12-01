using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class RawFoodAtLeastCondition : IWorldCondition
    {
        private readonly int _amount;

        public RawFoodAtLeastCondition(int amount)
        {
            _amount = amount;
        }

        public bool IsMet(WorldState state)
        {
            return state.RawFood >= _amount;
        }
    }
}
