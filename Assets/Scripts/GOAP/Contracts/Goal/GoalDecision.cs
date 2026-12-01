namespace Lucky38.Survival.Contracts.Goal
{
    public sealed class GoalDecision
    {
        public bool HasGoal;
        public GoalKind Kind;
        public string Name;
        public float Priority;
        public int BatchTarget;
    }
}
