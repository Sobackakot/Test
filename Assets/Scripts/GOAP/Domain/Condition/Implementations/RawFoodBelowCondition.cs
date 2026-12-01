using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class RawFoodBelowCondition : IWorldCondition
    {
        private readonly int _amount;

        public RawFoodBelowCondition(int amount)
        {
            _amount = amount;
        }

        public bool IsMet(WorldState state)
        {
            return state.RawFood < _amount;
        }
    }
}
