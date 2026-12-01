using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Goal;

namespace Lucky38.Survival.Contracts.Event
{
    public sealed class SurvivalEvent
    {
        public int SequenceNumber;
        public SurvivalEventKind Kind;
        public string Message;
        public ActionKind Action;
        public GoalKind Goal;
    }
}
