using Lucky38.Combat.Contracts.Action;

namespace Lucky38.Combat.Contracts.Plan
{
    public sealed class CombatPlanResult
    {
        public bool Found;
        public CombatActionKind[] Steps;
        public string[] StepNames;
    }
}
