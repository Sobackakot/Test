using Lucky38.Combat.Contracts.Goal;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Goal
{
    internal interface ICombatGoalHandler
    {
        CombatGoalKind Kind { get; }
        CombatGoalDecision Evaluate(CombatState state);
        bool IsAchieved(CombatState state);
        float Estimate(CombatState state);
    }
}
