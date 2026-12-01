using Lucky38.Combat.Contracts.Goal;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Goal
{
    internal sealed class UnfreezeGoalHandler : ICombatGoalHandler
    {
        public CombatGoalKind Kind => CombatGoalKind.Unfreeze;

        public CombatGoalDecision Evaluate(CombatState state)
        {
            if (state == null || !state.Frozen) return null;
            return new CombatGoalDecision
            {
                HasGoal = true,
                Kind = CombatGoalKind.Unfreeze,
                Name = "Переждать заморозку",
                Priority = 100f
            };
        }

        public bool IsAchieved(CombatState state)
        {
            return state == null || !state.Frozen;
        }

        public float Estimate(CombatState state)
        {
            return IsAchieved(state) ? 0f : 1f;
        }
    }
}
