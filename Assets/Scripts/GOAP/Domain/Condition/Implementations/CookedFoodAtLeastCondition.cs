using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class CookedFoodAtLeastCondition : IWorldCondition
    {
        private readonly int _amount;

        public CookedFoodAtLeastCondition(int amount)
        {
            _amount = amount;
        }

        public bool IsMet(WorldState state)
        {
            return state.CookedFood >= _amount;
        }
    }
}
