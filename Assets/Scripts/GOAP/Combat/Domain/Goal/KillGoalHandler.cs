using Lucky38.Combat.Contracts.Goal;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Goal
{
    internal sealed class KillGoalHandler : ICombatGoalHandler
    {
        public CombatGoalKind Kind => CombatGoalKind.Kill;

        public CombatGoalDecision Evaluate(CombatState state)
        {
            if (state == null || state.EnemyDead) return null;
            return new CombatGoalDecision
            {
                HasGoal = true,
                Kind = CombatGoalKind.Kill,
                Name = "Убить врага",
                Priority = 1f
            };
        }

        public bool IsAchieved(CombatState state)
        {
            return state == null || state.EnemyDead;
        }

        public float Estimate(CombatState state)
        {
            return IsAchieved(state) ? 0f : 1f;
        }
    }
}
