using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class ReserveAtLeastCondition : IWorldCondition
    {
        private readonly int _amount;

        public ReserveAtLeastCondition(int amount)
        {
            _amount = amount;
        }

        public bool IsMet(WorldState state)
        {
            return state.FoodReserve >= _amount;
        }
    }
}
