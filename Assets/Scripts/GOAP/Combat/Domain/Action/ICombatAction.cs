using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Action
{
    internal interface ICombatAction
    {
        CombatActionKind Kind { get; }
        string Name { get; }
        float Cost { get; }
        bool CanExecute(CombatState state);
        bool ShouldBreak(CombatState state);
        void ApplyEffects(CombatState state);
    }
}
