using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class ThirstBelowCondition : IWorldCondition
    {
        private readonly float _threshold;

        public ThirstBelowCondition(float threshold)
        {
            _threshold = threshold;
        }

        public bool IsMet(WorldState state)
        {
            return state.Thirst < _threshold;
        }
    }
}
