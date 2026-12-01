namespace Lucky38.Survival.Contracts.Event
{
    public enum SurvivalEventKind
    {
        None = 0,
        GoalSelected = 1,
        PlanBuilt = 2,
        ActionStarted = 3,
        ActionCommitted = 4,
        ActionFailed = 5,
        VitalCrossed = 6,
        Exhausted = 7,
        Rejected = 8
    }
}
