namespace Lucky38.Combat.Domain.Condition
{
    internal sealed class NotCondition : ICombatCondition
    {
        private readonly ICombatCondition _inner;

        public NotCondition(ICombatCondition inner)
        {
            _inner = inner;
        }

        public bool IsMet(World.CombatState state)
        {
            return _inner == null || !_inner.IsMet(state);
        }
    }
}
