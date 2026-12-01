using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class WaterAtLeastCondition : IWorldCondition
    {
        private readonly int _amount;

        public WaterAtLeastCondition(int amount)
        {
            _amount = amount;
        }

        public bool IsMet(WorldState state)
        {
            return state.Water >= _amount;
        }
    }
}
