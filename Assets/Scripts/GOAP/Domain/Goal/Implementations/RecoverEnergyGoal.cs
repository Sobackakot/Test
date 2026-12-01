using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Goal
{
    internal sealed class RecoverEnergyGoal : IGoalLogic
    {
        public GoalKind Kind => GoalKind.RecoverEnergy;
        public string Name => "Восстановить силы";
        public float BasePriority => 6.5f;

        public bool IsSatisfied(WorldState state, SurvivalBalance balance)
        {
            return state.Energy >= balance.RestEnergyThreshold;
        }

        public float DynamicBonus(WorldState state, SurvivalBalance balance)
        {
            return 0f;
        }

        public float Estimate(WorldState state, GoalDecision decision, SurvivalBalance balance)
        {
            return state.Energy >= balance.RestEnergyThreshold ? 0f : 0.5f;
        }
    }
}
