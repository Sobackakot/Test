using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class CookedFoodBelowCondition : IWorldCondition
    {
        private readonly int _amount;

        public CookedFoodBelowCondition(int amount)
        {
            _amount = amount;
        }

        public bool IsMet(WorldState state)
        {
            return state.CookedFood < _amount;
        }
    }
}
