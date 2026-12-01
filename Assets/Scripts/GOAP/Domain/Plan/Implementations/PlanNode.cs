using Lucky38.SharedGame.Poolable;
using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Plan
{
    internal sealed class PlanNode : IReleasable
    {
        public PlanNode Parent;
        public float Cost;
        public WorldState State;
        public ActionKind Action;
        public string ActionName;

        public void Release()
        {
            Parent = null;
            State = null;
            Cost = 0f;
            Action = ActionKind.None;
            ActionName = null;
        }
    }
}
