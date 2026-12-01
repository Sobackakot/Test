using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Contracts.Goal;
using Lucky38.Combat.Contracts.Plan;
using Lucky38.Combat.Contracts.Sense;

namespace Lucky38.Combat.Contracts.Agent
{
    public interface ICombatSimulation
    {
        void ApplySense(CombatSenseSnapshot sense);
        CombatSenseSnapshot Capture();
        CombatGoalDecision Select();
        CombatPlanResult Build(CombatGoalDecision decision);
        bool CanExecute(CombatActionKind kind);
        bool ShouldBreak(CombatActionKind kind);
        string ActionName(CombatActionKind kind);
    }
}
