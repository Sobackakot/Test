using Lucky38.Combat.Contracts.Goal;
using Lucky38.Combat.Contracts.Plan;

namespace Lucky38.Combat.Application.Session
{
    public sealed class CombatAcquireHandler : ICombatTickHandler
    {
        public int Order => 2;

        public bool TryHandle(CombatTickContext context)
        {
            if (context == null || context.State == null || context.Simulation == null) return true;
            if (context.State.HasStep) return false;
            CombatGoalDecision decision = context.Simulation.Select();
            context.State.GoalName = decision != null && decision.HasGoal ? decision.Name : string.Empty;
            context.State.ActionName = string.Empty;
            if (decision == null || !decision.HasGoal)
            {
                context.State.ClearPlan();
                context.State.GoalName = string.Empty;
                return true;
            }
            CombatPlanResult plan = context.Simulation.Build(decision);
            if (plan == null || !plan.Found || plan.Steps == null || plan.Steps.Length == 0)
            {
                context.State.ClearPlan();
                context.State.GoalName = decision.Name;
                return true;
            }
            context.State.Steps = plan.Steps;
            context.State.StepNames = plan.StepNames ?? new string[0];
            context.State.Index = 0;
            context.State.GoalName = decision.Name;
            return true;
        }
    }
}
