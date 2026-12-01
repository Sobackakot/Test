namespace Lucky38.Combat.Domain.Condition
{
    internal sealed class HasEnemyCondition : ICombatCondition
    {
        public bool IsMet(World.CombatState state)
        {
            return state != null && state.HasEnemy;
        }
    }
}
