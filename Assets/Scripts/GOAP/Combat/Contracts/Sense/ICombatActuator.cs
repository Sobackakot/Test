using Lucky38.Combat.Contracts.Action;

namespace Lucky38.Combat.Contracts.Sense
{
    public interface ICombatActuator
    {
        void Perform(CombatActionKind kind);
    }
}
