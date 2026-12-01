namespace Lucky38.Combat.Contracts.Goal
{
    public sealed class CombatGoalDecision
    {
        public bool HasGoal;
        public CombatGoalKind Kind;
        public string Name;
        public float Priority;
    }
}
