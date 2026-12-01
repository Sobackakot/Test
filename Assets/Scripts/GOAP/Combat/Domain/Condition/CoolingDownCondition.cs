namespace Lucky38.Combat.Domain.Condition
{
    internal sealed class CoolingDownCondition : ICombatCondition
    {
        public bool IsMet(World.CombatState state)
        {
            return state != null && state.CoolingDown;
        }
    }
}
