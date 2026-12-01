using Lucky38.Combat.Contracts.Action;

namespace Lucky38.Combat.Application.Session
{
    public sealed class CombatSessionState
    {
        public bool Running;
        public CombatActionKind[] Steps = new CombatActionKind[0];
        public string[] StepNames = new string[0];
        public int Index;
        public string GoalName = string.Empty;
        public string ActionName = string.Empty;

        public bool HasStep
        {
            get { return Steps != null && Index >= 0 && Index < Steps.Length; }
        }

        public CombatActionKind Current
        {
            get { return HasStep ? Steps[Index] : CombatActionKind.None; }
        }

        public void ClearPlan()
        {
            Steps = new CombatActionKind[0];
            StepNames = new string[0];
            Index = 0;
            ActionName = string.Empty;
        }

        public void Advance()
        {
            Index++;
            if (!HasStep) ActionName = string.Empty;
        }

        public string PlanText()
        {
            if (StepNames == null || StepNames.Length == 0) return string.Empty;
            var builder = new System.Text.StringBuilder();
            for (int i = 0; i < StepNames.Length; i++)
            {
                if (i > 0) builder.Append(" → ");
                if (i == Index) builder.Append('[');
                builder.Append(StepNames[i]);
                if (i == Index) builder.Append(']');
            }
            return builder.ToString();
        }
    }
}
