using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Goal
{
    internal sealed class QuenchThirstGoal : IGoalLogic
    {
        public GoalKind Kind => GoalKind.QuenchThirst;
        public string Name => "Утолить жажду";
        public float BasePriority => 4f;

        public bool IsSatisfied(WorldState state, SurvivalBalance balance)
        {
            return state.Thirst <= balance.DrinkThirstThreshold;
        }

        public float DynamicBonus(WorldState state, SurvivalBalance balance)
        {
            float value = (state.Thirst - 40f) / 60f;
            if (value < 0f) value = 0f;
            if (value > 1f) value = 1f;
            return value * 2f;
        }

        public float Estimate(WorldState state, GoalDecision decision, SurvivalBalance balance)
        {
            if (state.Thirst <= balance.DrinkThirstThreshold) return 0f;
            return state.Water > 0 ? 0.5f : 1f;
        }
    }
}
