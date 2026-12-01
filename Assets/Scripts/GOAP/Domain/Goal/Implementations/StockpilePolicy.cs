using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Goal
{
    internal sealed class StockpilePolicy
    {
        public GoalDecision Build(WorldState state, SurvivalBalance balance, float basePriority)
        {
            if (state.FoodReserve >= balance.StockpileTarget) return null;
            int remaining = balance.StockpileTarget - state.FoodReserve;
            int batch = balance.StockpileBatch < remaining ? balance.StockpileBatch : remaining;
            if (batch < 1) batch = 1;
            return new GoalDecision
            {
                HasGoal = true,
                Kind = GoalKind.Stockpile,
                Name = "Запас " + (state.FoodReserve + batch) + "/" + balance.StockpileTarget,
                Priority = basePriority,
                BatchTarget = state.FoodReserve + batch
            };
        }
    }
}
