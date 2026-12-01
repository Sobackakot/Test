using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Config;
using Lucky38.Survival.Contracts.Event;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Contracts.Plan;
using Lucky38.Survival.Contracts.World;

namespace Lucky38.Survival.Contracts.Agent
{
    public interface ISurvivalSimulation
    {
        void Reset(SurvivalBalanceSnapshot balance);
        void Subscribe(ISurvivalSessionListener listener);
        void Unsubscribe(ISurvivalSessionListener listener);
        SurvivalSessionSnapshot CaptureWorld();
        void AdvanceClock(float deltaSeconds, ActionKind action, bool idle);
        GoalDecision SelectGoal();
        bool IsSatisfied(GoalDecision goal);
        PlanResult BuildPlan(GoalDecision goal);
        ActionStart Begin(ActionKind action);
        ActionReport Complete(ActionKind action);
        void NotifyGoal(GoalDecision goal);
        void NotifyPlan(PlanResult plan);
        void NotifyActionStarted(ActionKind action, string name);
        void NotifyExhausted();
    }
}
