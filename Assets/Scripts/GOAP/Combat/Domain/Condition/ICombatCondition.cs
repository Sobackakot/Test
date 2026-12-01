using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Condition
{
    internal interface ICombatCondition
    {
        bool IsMet(CombatState state);
    }
}
