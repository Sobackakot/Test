using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class AllCondition : IWorldCondition
    {
        private readonly IWorldCondition[] _parts;

        public AllCondition(params IWorldCondition[] parts)
        {
            _parts = parts ?? new IWorldCondition[0];
        }

        public bool IsMet(WorldState state)
        {
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] == null || !_parts[i].IsMet(state)) return false;
            }
            return true;
        }
    }
}
