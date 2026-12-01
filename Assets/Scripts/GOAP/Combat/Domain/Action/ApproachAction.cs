using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Domain.Condition;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Action
{
    internal sealed class ApproachAction : CombatActionBase
    {
        public ApproachAction(Condition.CombatConditionFactory conditions)
        {
            Preconditions = conditions.All(
                conditions.HasEnemy(),
                conditions.Not(conditions.InRange()),
                conditions.Not(conditions.Frozen()));
            BreakWhen = conditions.Frozen();
        }

        public override CombatActionKind Kind => CombatActionKind.Approach;
        public override string Name => "Подойти";

        public override void ApplyEffects(CombatState state)
        {
            state.InRange = true;
        }
    }
}
