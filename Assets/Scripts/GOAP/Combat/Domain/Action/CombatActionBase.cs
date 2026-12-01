using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Domain.Condition;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Action
{
    internal abstract class CombatActionBase : ICombatAction
    {
        public abstract CombatActionKind Kind { get; }
        public abstract string Name { get; }
        public virtual float Cost => 1f;
        protected ICombatCondition Preconditions { get; set; }
        protected ICombatCondition BreakWhen { get; set; }

        public bool CanExecute(CombatState state)
        {
            return state != null && Preconditions != null && Preconditions.IsMet(state);
        }

        public bool ShouldBreak(CombatState state)
        {
            return state != null && BreakWhen != null && BreakWhen.IsMet(state);
        }

        public abstract void ApplyEffects(CombatState state);
    }
}
