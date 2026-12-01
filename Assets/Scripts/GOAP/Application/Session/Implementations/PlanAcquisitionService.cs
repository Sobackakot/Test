using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Agent;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Contracts.Plan;

namespace Lucky38.Survival.Application.Session
{
    public sealed class PlanAcquisitionService
    {
        public bool TryAcquire(ISurvivalSimulation simulation, SurvivalSessionState state)
        {
            bool needPlan = state.Plan == null
                || state.Plan.Steps == null
                || state.Index >= state.Plan.Steps.Length
                || simulation.IsSatisfied(state.Goal);
            if (needPlan)
            {
                if (state.ReplanCooldown > 0f) return false;
                GoalDecision goal = simulation.SelectGoal();
                bool changed = state.Goal.Kind != goal.Kind
                    || state.Goal.BatchTarget != goal.BatchTarget
                    || state.Goal.HasGoal != goal.HasGoal;
                state.Goal = goal;
                state.Index = 0;
                if (!goal.HasGoal)
                {
                    state.Plan = null;
                    return false;
                }
                if (changed) simulation.NotifyGoal(goal);
                PlanResult plan = simulation.BuildPlan(goal);
                state.Plan = plan;
                if (!plan.Found || plan.Steps == null || plan.Steps.Length == 0)
                {
                    state.ReplanCooldown = 1f;
                    if (!state.MissNotified)
                    {
                        simulation.NotifyPlan(plan);
                        state.MissNotified = true;
                    }
                    return false;
                }
                state.MissNotified = false;
                simulation.NotifyPlan(plan);
            }

            ActionKind kind = state.Plan.Steps[state.Index];
            ActionStart started = simulation.Begin(kind);
            if (!started.Accepted)
            {
                state.Plan = null;
                state.ReplanCooldown = 0.5f;
                return false;
            }
            state.Busy = true;
            state.Elapsed = 0f;
            state.Duration = started.Duration;
            state.ActionName = started.Reason;
            simulation.NotifyActionStarted(kind, started.Reason);
            return true;
        }
    }
}
