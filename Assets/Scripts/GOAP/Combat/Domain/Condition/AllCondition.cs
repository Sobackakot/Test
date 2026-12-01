namespace Lucky38.Combat.Domain.Condition
{
    internal sealed class AllCondition : ICombatCondition
    {
        private readonly ICombatCondition[] _parts;

        public AllCondition(params ICombatCondition[] parts)
        {
            _parts = parts ?? new ICombatCondition[0];
        }

        public bool IsMet(World.CombatState state)
        {
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] == null || !_parts[i].IsMet(state)) return false;
            }
            return true;
        }
    }
}
