using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Goal
{
    internal interface IGoalLogic
    {
        GoalKind Kind { get; }
        string Name { get; }
        float BasePriority { get; }
        bool IsSatisfied(WorldState state, SurvivalBalance balance);
        float DynamicBonus(WorldState state, SurvivalBalance balance);
        float Estimate(WorldState state, GoalDecision decision, SurvivalBalance balance);
    }
}
