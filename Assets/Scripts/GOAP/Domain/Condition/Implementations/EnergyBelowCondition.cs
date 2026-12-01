using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class EnergyBelowCondition : IWorldCondition
    {
        private readonly float _threshold;

        public EnergyBelowCondition(float threshold)
        {
            _threshold = threshold;
        }

        public bool IsMet(WorldState state)
        {
            return state.Energy < _threshold;
        }
    }
}
