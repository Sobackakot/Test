using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Domain.Condition;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Action
{
    internal sealed class EndureAction : CombatActionBase
    {
        public EndureAction(Condition.CombatConditionFactory conditions)
        {
            Preconditions = conditions.Frozen();
        }

        public override CombatActionKind Kind => CombatActionKind.Endure;
        public override string Name => "Переждать";

        public override void ApplyEffects(CombatState state)
        {
            state.Frozen = false;
        }
    }
}
