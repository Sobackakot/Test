using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Plan
{
    internal sealed class SurvivalHeuristic
    {
        private readonly IGoalQuery _goals;

        public SurvivalHeuristic(IGoalQuery goals)
        {
            _goals = goals;
        }

        public float Estimate(WorldState state, GoalDecision decision, SurvivalBalance balance)
        {
            if (decision == null || !decision.HasGoal) return 0f;
            IGoalLogic goal = _goals.Find(decision.Kind);
            if (goal == null) return 0f;
            return goal.Estimate(state, decision, balance);
        }
    }
}
