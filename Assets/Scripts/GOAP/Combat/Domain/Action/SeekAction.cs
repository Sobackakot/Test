using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Domain.Condition;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Action
{
    internal sealed class SeekAction : CombatActionBase
    {
        public SeekAction(Condition.CombatConditionFactory conditions)
        {
            Preconditions = conditions.Not(conditions.HasEnemy());
        }

        public override CombatActionKind Kind => CombatActionKind.Seek;
        public override string Name => "Найти врага";

        public override void ApplyEffects(CombatState state)
        {
            state.HasEnemy = true;
        }
    }
}
