using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Goal
{
    internal sealed class StockpileGoal : IGoalLogic
    {
        public GoalKind Kind => GoalKind.Stockpile;
        public string Name => "Собрать запас";
        public float BasePriority => 1f;

        public bool IsSatisfied(WorldState state, SurvivalBalance balance)
        {
            return state.FoodReserve >= balance.StockpileTarget;
        }

        public float DynamicBonus(WorldState state, SurvivalBalance balance)
        {
            return 0f;
        }

        public float Estimate(WorldState state, GoalDecision decision, SurvivalBalance balance)
        {
            int remain = decision.BatchTarget - state.FoodReserve;
            if (remain <= 0) return 0f;
            return remain * 0.4f;
        }
    }
}
