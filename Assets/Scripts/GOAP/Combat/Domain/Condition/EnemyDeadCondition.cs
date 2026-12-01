namespace Lucky38.Combat.Domain.Condition
{
    internal sealed class EnemyDeadCondition : ICombatCondition
    {
        public bool IsMet(World.CombatState state)
        {
            return state != null && state.EnemyDead;
        }
    }
}
