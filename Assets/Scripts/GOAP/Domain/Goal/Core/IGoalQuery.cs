using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Goal
{
    internal interface IGoalQuery
    {
        bool IsSatisfied(WorldState state, GoalDecision decision, SurvivalBalance balance);
        IGoalLogic Find(GoalKind kind);
    }
}
