using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Contracts.Plan;

namespace Lucky38.Survival.Application.Session
{
    public sealed class SurvivalSessionState
    {
        public bool Running;
        public bool Busy;
        public bool ExhaustedNotified;
        public bool MissNotified;
        public float ReplanCooldown;
        public float Elapsed;
        public float Duration;
        public int Index;
        public GoalDecision Goal = new GoalDecision { Name = string.Empty };
        public PlanResult Plan;
        public string ActionName = string.Empty;

        public void ClearRun()
        {
            Running = false;
            Busy = false;
            ExhaustedNotified = false;
            MissNotified = false;
            ReplanCooldown = 0f;
            Elapsed = 0f;
            Duration = 0f;
            Index = 0;
            Goal = new GoalDecision { Name = string.Empty };
            Plan = null;
            ActionName = string.Empty;
        }
    }
}
