using Lucky38.Survival.Contracts.Action;

namespace Lucky38.Survival.Contracts.Plan
{
    public sealed class PlanResult
    {
        public bool Found;
        public ActionKind[] Steps;
        public string[] StepNames;
    }
}
