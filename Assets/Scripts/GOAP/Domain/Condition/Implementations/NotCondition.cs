using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class NotCondition : IWorldCondition
    {
        private readonly IWorldCondition _inner;

        public NotCondition(IWorldCondition inner)
        {
            _inner = inner;
        }

        public bool IsMet(WorldState state)
        {
            return _inner == null || !_inner.IsMet(state);
        }
    }
}
