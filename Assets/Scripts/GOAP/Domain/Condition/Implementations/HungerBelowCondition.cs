using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class HungerBelowCondition : IWorldCondition
    {
        private readonly float _threshold;

        public HungerBelowCondition(float threshold)
        {
            _threshold = threshold;
        }

        public bool IsMet(WorldState state)
        {
            return state.Hunger < _threshold;
        }
    }
}
