using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Domain.Condition;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Action
{
    internal sealed class StrikeAction : CombatActionBase
    {
        public StrikeAction(Condition.CombatConditionFactory conditions)
        {
            Preconditions = conditions.All(
                conditions.InRange(),
                conditions.Not(conditions.CoolingDown()),
                conditions.Not(conditions.Frozen()),
                conditions.Not(conditions.EnemyDead()));
            BreakWhen = conditions.Frozen();
        }

        public override CombatActionKind Kind => CombatActionKind.Strike;
        public override string Name => "Атаковать";

        public override void ApplyEffects(CombatState state)
        {
            state.CoolingDown = true;
            state.EnemyDead = true;
        }
    }
}
